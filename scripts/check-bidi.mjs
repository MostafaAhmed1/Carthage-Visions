import { existsSync, readFileSync } from 'node:fs'
import { resolve } from 'node:path'

const root = process.cwd()
const receiptFiles = [
  'src/components/cta/ActionReceipt.jsx',
  'backend/ECommerceApp.WebSite/Components/Shared/ActionReceipt.razor',
]

const problems = []

for (const relative of receiptFiles) {
  const file = resolve(root, relative)
  if (!existsSync(file)) {
    problems.push(`${relative}: missing receipt component`)
    continue
  }

  const source = readFileSync(file, 'utf8')
  if (!/<bdi\s+dir="ltr">/.test(source)) {
    problems.push(`${relative}: identifiers must be wrapped in <bdi dir="ltr">`)
  }

  // A dir="ltr" that is not on a <bdi> leaks the identifier into the RTL flow.
  const ltrTags = source.match(/<[a-z][\w.-]*\b[^>]*\bdir="ltr"[^>]*>/gi) ?? []
  const nonBdi = ltrTags.filter((tag) => !/^<bdi\b/i.test(tag))
  if (nonBdi.length) {
    problems.push(`${relative}: ${nonBdi.length} dir="ltr" writer(s) outside <bdi>`)
  }
}

if (problems.length) {
  console.error('Bidi guard failed:')
  problems.forEach((problem) => console.error(`- ${problem}`))
  process.exit(1)
}

console.log('Bidi guard passed: every receipt identifier is LTR inside <bdi>.')
