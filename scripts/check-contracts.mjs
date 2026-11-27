import fs from 'node:fs'
import path from 'node:path'

const root = process.cwd()
const mapPath = path.join(root, 'backend', 'contract-map.json')

if (!fs.existsSync(mapPath)) {
  console.error('backend/contract-map.json missing. Run `npm run contracts:generate` first.')
  process.exit(1)
}

const map = JSON.parse(fs.readFileSync(mapPath, 'utf8'))

function normalize(value) {
  return value
    .replace(/^\/?api\//i, '/')
    .replace(/\$\{[^}]+\}/g, '{}')
    .replace(/:[A-Za-z_]\w*/g, '{}')
    .replace(/\{[^}]+\}/g, '{}')
    .replace(/\/+/g, '/')
    .replace(/\/$/, '')
    .toLowerCase()
}

const known = new Set(map.routes.map((route) => normalize(route.route)))
const apiDir = path.join(root, 'src', 'api')
const drift = []

if (fs.existsSync(apiDir)) {
  for (const file of fs.readdirSync(apiDir).filter((name) => name.endsWith('.js'))) {
    const source = fs.readFileSync(path.join(apiDir, file), 'utf8')
    const strings = [...source.matchAll(/[`'"]([^`'"]+)[`'"]/g)].map((m) => m[1])
    for (const value of strings) {
      if (!value.startsWith('/') || value.startsWith('//') || value.length < 2 || value === '/api') continue
      if (/^https?:/i.test(value)) continue
      const candidate = normalize(value)
      if (known.has(candidate)) continue
      drift.push({ file, endpoint: value, normalized: candidate })
    }
  }
}

if (drift.length) {
  console.error('Contract drift detected — frontend endpoints not present in backend/contract-map.json:')
  for (const item of drift) console.error(`  ${item.file}: ${item.endpoint}  ->  ${item.normalized}`)
  process.exit(1)
}

console.log(`Contracts aligned: ${map.routes.length} backend routes, no frontend drift.`)
