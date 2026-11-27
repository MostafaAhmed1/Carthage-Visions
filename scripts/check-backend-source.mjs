import fs from 'node:fs'
import path from 'node:path'

const root = process.cwd()
const forbidden = [
  /d:\\development\\e-commerce/i,
  /e-commerce[\\/]ecommerceapp/i,
  /https?:\/\/localhost:7174/i,
  /https?:\/\/localhost:5041/i,
  /https?:\/\/localhost:5154/i,
  /hunterelomda/i,
  /hunter\s+el[-\s]?omda/i,
  /\bhunter\b/i,
  /هانتر/iu,
  /العمدة/iu,
  /معدات\s+الصيد/iu,
  /أدوات\s+الصيد/iu,
  /بندقية\s+صيد/iu,
  /لوازم\s+الصيد/iu,
  /hunting\s+equipment/i,
  /fishing\s+equipment/i,
  /hunter[_-]?db/i,
]
const extensions = new Set(['.js', '.jsx', '.mjs', '.json', '.md', '.html', '.css', '.cs', '.razor', '.example'])
const skipDirs = new Set(['node_modules', '.git', 'dist', 'build', 'coverage'])
const hits = []

function walk(dir) {
  for (const entry of fs.readdirSync(dir, { withFileTypes: true })) {
    if (skipDirs.has(entry.name)) continue
    const full = path.join(dir, entry.name)
    if (path.relative(root, full).replace(/\\/g, '/') === 'scripts/check-backend-source.mjs') continue
    if (entry.isDirectory()) {
      walk(full)
      continue
    }
    if (!extensions.has(path.extname(entry.name)) && !entry.name.startsWith('.env')) continue
    const source = fs.readFileSync(full, 'utf8')
    forbidden.forEach((pattern, index) => {
      if (pattern.test(source)) hits.push({ file: path.relative(root, full).replace(/\\/g, '/'), pattern: index + 1 })
    })
  }
}

walk(root)

if (hits.length) {
  console.error('Forbidden external-backend references found:')
  for (const hit of hits) console.error(`  ${hit.file} (pattern ${hit.pattern})`)
  process.exit(1)
}

console.log('Backend source guard passed: this repository is the only backend source.')
