import { existsSync, readdirSync, readFileSync, statSync } from 'node:fs'
import { extname, join, relative, resolve } from 'node:path'

const root = process.cwd()
const srcRoot = resolve(root, 'src')

// Green is the WhatsApp accent only. Each allowlisted file must also contain
// an explicit WhatsApp signal so a stray green utility cannot hide here.
const whatsappFiles = new Set([
  'src/components/ui/Button.jsx',
  'src/components/cta/StickyMobileBar.jsx',
  'src/components/cta/FloatingWhatsApp.jsx',
  'src/components/layout/Header.jsx',
  'src/components/catalog/ProductStickyBar.jsx',
  'src/components/catalog/PackageCard.jsx',
  'src/components/catalog/CategoryCard.jsx',
  'src/components/services/SupportPlanCard.jsx',
  'src/components/projects/ProjectLightbox.jsx',
  'src/pages/BlogPost.jsx',
  'src/pages/Contact.jsx',
])

const greenPattern = /(?:bg|text|border|from|to)-green(?:-[\d/]+)?\b/
const problems = []

const walk = (dir) => {
  for (const entry of readdirSync(dir)) {
    const full = join(dir, entry)
    if (statSync(full).isDirectory()) {
      walk(full)
      continue
    }
    if (!['.js', '.jsx', '.css'].includes(extname(entry))) continue

    const rel = relative(root, full).replace(/\\/g, '/')
    const source = readFileSync(full, 'utf8')
    if (!greenPattern.test(source)) continue

    if (!whatsappFiles.has(rel)) {
      problems.push(`${rel}: green outside WhatsApp`)
      continue
    }
    if (!/whatsapp|WhatsApp/i.test(source)) {
      problems.push(`${rel}: green without a WhatsApp signal`)
    }
  }
}

walk(srcRoot)

const adminStrip = resolve(root, 'backend/ECommerceApp.WebSite/Components/Admin/AdminActionStrip.razor')
if (!existsSync(adminStrip)) {
  problems.push('AdminActionStrip.razor: missing')
} else {
  const source = readFileSync(adminStrip, 'utf8')
  if (greenPattern.test(source)) problems.push('AdminActionStrip.razor: green outside WhatsApp')
  for (const token of ['bg-ink', 'text-brass-deep', 'border-brass-deep']) {
    if (!source.includes(token)) problems.push(`AdminActionStrip.razor: missing ${token}`)
  }
}

if (problems.length) {
  console.error('Green guard failed:')
  problems.forEach((problem) => console.error(`- ${problem}`))
  process.exit(1)
}

console.log('Green guard passed: green is used only by WhatsApp; admin actions use ink/brass.')
