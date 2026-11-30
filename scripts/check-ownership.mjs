import { existsSync, readFileSync, readdirSync, statSync } from 'node:fs'
import { extname, join, relative, resolve } from 'node:path'

const root = process.cwd()
const manifestPath = resolve(root, 'deploy/ownership-manifest.json')
const problems = []
const allowedValues = ['static-owned', 'dashboard-owned', 'none']
const forbiddenKeys = new Set(['seed', 'seed-manifest', 'append', '$ref', 'extends', 'include', 'merge', 'defaults'])
const sourceExtensions = new Set(['.js', '.jsx', '.mjs', '.razor', '.cs', '.html'])
const skippedDirectories = new Set(['node_modules', 'dist', 'obj', 'bin', '.git', 'css', 'lib'])

const manifest = JSON.parse(readFileSync(manifestPath, 'utf8'))

const assertClosedObject = (value, expectedKeys, label) => {
  const keys = Object.keys(value)
  for (const key of keys) {
    if (forbiddenKeys.has(key)) problems.push(`${label}: forbidden key '${key}'`)
    if (!expectedKeys.includes(key)) problems.push(`${label}: unexpected key '${key}'`)
  }
  for (const key of expectedKeys) {
    if (!keys.includes(key)) problems.push(`${label}: missing key '${key}'`)
  }
}

assertClosedObject(manifest, ['version', 'values', 'dirWriters', 'assets'], 'manifest')
if (manifest.version !== 1) problems.push('manifest.version must be 1')
if (JSON.stringify(manifest.values) !== JSON.stringify(allowedValues)) {
  problems.push('manifest.values must be exactly static-owned/dashboard-owned/none')
}
if (!Array.isArray(manifest.assets) || manifest.assets.length === 0) {
  problems.push('manifest.assets must be a non-empty list')
}
if (!Array.isArray(manifest.dirWriters) || manifest.dirWriters.length === 0) {
  problems.push('manifest.dirWriters must be a non-empty list')
}

const ids = new Set()
const human = /^[\p{L}\s.-]{3,}$/u
for (const asset of manifest.assets ?? []) {
  assertClosedObject(asset, ['id', 'control', 'owner', 'paths', 'markers'], `asset ${asset.id ?? '?'}`)
  if (ids.has(asset.id)) problems.push(`asset ${asset.id}: duplicate id`)
  ids.add(asset.id)
  if (!allowedValues.includes(asset.control)) {
    problems.push(`asset ${asset.id}: control '${asset.control}' is not registered`)
  }
  if (!human.test(asset.owner ?? '') || allowedValues.includes(asset.owner)) {
    problems.push(`asset ${asset.id}: owner must be a named human, not a control value or placeholder`)
  }
  if (!Array.isArray(asset.paths) || !Array.isArray(asset.markers)) {
    problems.push(`asset ${asset.id}: paths and markers must be lists`)
    continue
  }
  if (asset.control === 'none' && asset.paths.length) {
    problems.push(`asset ${asset.id}: control 'none' cannot claim paths`)
  }
  for (const path of asset.paths) {
    if (!path || path.startsWith('/') || path.includes('..')) {
      problems.push(`asset ${asset.id}: unsafe path '${path}'`)
    } else if (!existsSync(resolve(root, path))) {
      problems.push(`asset ${asset.id}: path '${path}' does not exist`)
    }
  }
}

if (existsSync(resolve(root, 'deploy/seed-manifest.json'))) {
  problems.push('deploy/seed-manifest.json is forbidden')
}

const sources = []
const walk = (dir) => {
  if (!existsSync(dir)) return
  for (const entry of readdirSync(dir)) {
    const full = join(dir, entry)
    if (statSync(full).isDirectory()) {
      if (!skippedDirectories.has(entry)) walk(full)
      continue
    }
    if (!sourceExtensions.has(extname(entry))) continue
    const rel = relative(root, full).replace(/\\/g, '/')
    sources.push({ rel, text: readFileSync(full, 'utf8') })
  }
}
walk(resolve(root, 'src'))
walk(resolve(root, 'backend'))
sources.push({ rel: 'index.html', text: readFileSync(resolve(root, 'index.html'), 'utf8') })

const matchesMarker = (marker, text) => {
  if (marker === 'right-0') return /(?:^|[\s"'])right-0(?:$|[\s"'])/.test(text)
  return text.includes(marker)
}

const registeredPaths = new Set(manifest.assets.flatMap((asset) => asset.paths ?? []))
for (const asset of manifest.assets) {
  for (const marker of asset.markers ?? []) {
    const found = sources.filter((source) => matchesMarker(marker, source.text)).map((source) => source.rel)
    if (asset.control === 'none') {
      if (found.length) problems.push(`forbidden marker '${marker}' found in: ${found.join(', ')}`)
      continue
    }
    const stray = found.filter((path) => !registeredPaths.has(path))
    if (stray.length) problems.push(`marker '${marker}' outside its registered owner: ${stray.join(', ')}`)
    if (!found.length) problems.push(`marker '${marker}' no longer exists; ownership list is stale`)
  }
}

const writerPatterns = [
  /root\.dir\s*=(?!=)/,
  /documentElement\.dir\s*=(?!=)/,
  /document\.body\.dir\s*=(?!=)/,
  /setAttribute\(\s*['"]dir['"]/,
  /<html\b[^>]*\sdir\s*=/,
  /dir=\{lang\b/,
]
const writers = sources
  .filter((source) => writerPatterns.some((pattern) => pattern.test(source.text)))
  .map((source) => source.rel)
  .sort()
const expectedWriters = [...manifest.dirWriters].sort()
if (JSON.stringify(writers) !== JSON.stringify(expectedWriters)) {
  problems.push(`dir writers are ${writers.join(', ') || 'none'}; expected ${expectedWriters.join(', ')}`)
}
for (const writer of expectedWriters) {
  const owners = manifest.assets.filter((asset) => asset.paths.includes(writer) && asset.control !== 'none')
  if (!owners.length) problems.push(`dir writer '${writer}' has no registered human owner`)
}

for (const source of manifest.assets.flatMap((asset) => asset.paths ?? [])) {
  if (!sources.some((entry) => entry.rel === source)) {
    problems.push(`registered path '${source}' is not a scanned source file`)
  }
}

const strip = sources.find(
  (source) => source.rel === 'backend/ECommerceApp.WebSite/Components/Admin/AdminActionStrip.razor',
)
if (!strip?.text.includes('المتجر') || !strip.text.includes('لوحة التحكم')) {
  problems.push('admin strip must show both explicit names: المتجر and لوحة التحكم')
}
if (strip && /@onclick/.test(strip.text)) {
  problems.push('admin strip cannot use a dual-purpose button')
}

if (problems.length) {
  console.error('Ownership guard failed:')
  problems.forEach((problem) => console.error(`- ${problem}`))
  process.exit(1)
}

console.log('Ownership guard passed: every contested asset has one registered human owner; one dir writer per document.')
