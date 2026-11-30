import fs from 'node:fs'
import path from 'node:path'

// crude ESM import of locale files via esbuild transform
import { build } from 'esbuild'

const load = async (entry) => {
  const out = await build({
    entryPoints: [entry],
    bundle: true,
    format: 'esm',
    write: false,
    platform: 'node',
  })
  const text = out.outputFiles[0].text
  return (await import('data:text/javascript;base64,' + Buffer.from(text).toString('base64'))).default
}
const en = await load('src/i18n/locales/en.js')
const ar = await load('src/i18n/locales/ar.js')

const flat = (o, p = '') =>
  Object.entries(o).flatMap(([k, v]) =>
    v && typeof v === 'object' ? flat(v, p ? `${p}.${k}` : k) : [[p ? `${p}.${k}` : k, v]],
  )

const enKeys = new Map(flat(en))
const arKeys = new Map(flat(ar))

const missingAr = [...enKeys.keys()].filter((k) => !arKeys.has(k))
const missingEn = [...arKeys.keys()].filter((k) => !enKeys.has(k))
console.log('keys:', enKeys.size, '| missing in ar:', missingAr, '| missing in en:', missingEn)

// empty values in either locale break the "no untranslated leftovers" rule
const emptyAr = [...arKeys].filter(([, v]) => typeof v === 'string' && !v.trim()).map(([k]) => k)
const emptyEn = [...enKeys].filter(([, v]) => typeof v === 'string' && !v.trim()).map(([k]) => k)
console.log('empty ar values:', emptyAr)
console.log('empty en values:', emptyEn)
if (emptyAr.length || emptyEn.length) process.exitCode = 1

// Every e-commerce flow named in the implementation plan must exist in both
// dictionaries, not just happen to have matching (possibly absent) keys.
const requiredFlows = [
  'auth',
  'cart',
  'checkout',
  'orders',
  'payments',
  'paymentResult',
  'directTransfer',
  'account',
  'errors',
]
const missingFlows = requiredFlows.filter(
  (flow) => ![...enKeys.keys()].some((k) => k === flow || k.startsWith(`${flow}.`)),
)
console.log('missing e-commerce flows:', missingFlows)
if (missingFlows.length) process.exitCode = 1

// find used keys
function walk(dir) {
  return fs.readdirSync(dir, { withFileTypes: true }).flatMap((e) => {
    const p = path.join(dir, e.name)
    return e.isDirectory() ? walk(p) : p.endsWith('.jsx') || p.endsWith('.js') ? [p] : []
  })
}
const used = new Set()
for (const f of walk('src')) {
  const s = fs.readFileSync(f, 'utf8')
  for (const m of s.matchAll(/\bt\(\s*'([^']+)'/g)) used.add(m[1])
}
// keys that resolve to arrays/lists and are read with { returnObjects: true }
const listKeys = new Set([
  'survey.steps',
  'survey.includes',
  'survey.reassurance',
  'support.covered',
  'support.notCovered',
])
const isList = (k) => listKeys.has(k) || [...enKeys.keys()].some((x) => x.startsWith(k + '.'))
const literalMissing = [...used].filter((k) => !enKeys.has(k) && !isList(k))
console.log('literal t() keys missing:', literalMissing)
if (missingAr.length || missingEn.length || literalMissing.length) process.exitCode = 1

// enumerate dynamic prefixes
const dynamic = [
  'solutions.items',
  'products.items',
  'projects.items',
  'steps.items',
  'testimonials.items',
  'faq.items',
  'quote.property',
  'quote.cameras',
  'quote.city',
  'quote.groups',
]
for (const d of dynamic) {
  const kids = [...enKeys.keys()].filter((k) => k.startsWith(d + '.') && !enKeys.get(k)?.includes?.('.'))
  if (!kids.length) console.log('!! no children for', d)
}

// E.1 — the dashboard Razor copy and both static shells use the same dictionary.
const dashboardReceipt = fs.readFileSync(
  'backend/ECommerceApp.WebSite/Components/Shared/ActionReceipt.razor',
  'utf8',
)
const adminStrip = fs.readFileSync(
  'backend/ECommerceApp.WebSite/Components/Admin/AdminActionStrip.razor',
  'utf8',
)
const mirroredKeys = [
  'receipt.whatHappened',
  'receipt.order',
  'receipt.reference',
  'receipt.time',
  'receipt.nextStep',
  'nav.store',
  'nav.dashboard',
]
const hasArabic = (value) => /[\u0600-\u06FF]/.test(value ?? '')
const mirrorProblems = []
for (const key of mirroredKeys) {
  const arabicValue = arKeys.get(key)
  const englishValue = enKeys.get(key)
  const target = key.startsWith('receipt.') ? dashboardReceipt : adminStrip
  if (!arabicValue || !englishValue) {
    mirrorProblems.push(`${key}: missing in a locale`)
    continue
  }
  if (!hasArabic(arabicValue)) mirrorProblems.push(`${key}: Arabic value is not Arabic`)
  if (hasArabic(englishValue)) mirrorProblems.push(`${key}: English value still contains Arabic`)
  if (!target.includes(arabicValue)) mirrorProblems.push(`${key}: dashboard copy is outside the dictionary`)
}
console.log('dashboard razor/dictionary mirror:', mirrorProblems.length ? mirrorProblems : 'ok')
if (mirrorProblems.length) process.exitCode = 1

const shellProblems = []
for (const shell of ['index.html', 'backend/ECommerceApp.WebSite/wwwroot/index.html']) {
  const source = fs.readFileSync(shell, 'utf8')
  if (!source.includes('data-trust="unverified"')) shellProblems.push(`${shell}: neutral marker missing`)
  if (/<html[^>]*\s(?:lang|dir)\s*=/.test(source)) shellProblems.push(`${shell}: shell declares lang or dir`)
  if (/bg-green|تم/.test(source)) shellProblems.push(`${shell}: shell shows trust or WhatsApp green`)
  const title = source.match(/<title>([\s\S]*?)<\/title>/)?.[1] ?? ''
  if (!hasArabic(title) || !/[A-Za-z]/.test(title)) {
    shellProblems.push(`${shell}: title must carry both Arabic and English`)
  }
}
console.log('static shells neutral and bilingual:', shellProblems.length ? shellProblems : 'ok')
if (shellProblems.length) process.exitCode = 1

// F.1 — the admin control panel has its own complete ar/en dictionary. Every
// Razor Lang.T key must resolve in both languages, and English may never carry
// Arabic copy back into the English UI.
const adminAr = JSON.parse(fs.readFileSync('backend/ECommerceApp.WebSite/wwwroot/i18n/admin-ar.json', 'utf8'))
const adminEn = JSON.parse(fs.readFileSync('backend/ECommerceApp.WebSite/wwwroot/i18n/admin-en.json', 'utf8'))
const adminKeys = Object.keys(adminAr)
const adminProblems = []
for (const key of Object.keys(adminEn)) {
  if (!adminKeys.includes(key)) adminProblems.push(`admin key ${key}: missing in ar`)
}
for (const key of adminKeys) {
  if (!(key in adminEn)) adminProblems.push(`admin key ${key}: missing in en`)
  if (!String(adminAr[key] ?? '').trim() || !String(adminEn[key] ?? '').trim()) {
    adminProblems.push(`admin key ${key}: empty value`)
  }
  if (!hasArabic(adminAr[key])) adminProblems.push(`admin key ${key}: ar value is not Arabic`)
  if (hasArabic(adminEn[key])) adminProblems.push(`admin key ${key}: en value still contains Arabic`)
}
for (const key of mirroredKeys) {
  if (adminAr[key] !== arKeys.get(key) || adminEn[key] !== enKeys.get(key)) {
    adminProblems.push(`admin key ${key}: does not mirror the store dictionary`)
  }
}

const walkAdmin = (dir) =>
  fs.readdirSync(dir, { withFileTypes: true }).flatMap((e) => {
    const p = path.join(dir, e.name)
    if (e.isDirectory()) return ['bin', 'obj', 'dist', 'node_modules'].includes(e.name) ? [] : walkAdmin(p)
    return p.endsWith('.razor') || p.endsWith('.cs') || p.endsWith('.js') ? [p] : []
  })
const adminSources = walkAdmin('backend/ECommerceApp.WebSite')
const usedAdminKeys = new Set()
const localDirWriters = []
const dirWriter = /(?:root|documentElement|document\.body)\.dir\s*=|setAttribute\(\s*['"]dir['"]|<html\b[^>]*\sdir\s*=/
for (const file of adminSources) {
  const source = fs.readFileSync(file, 'utf8')
  for (const match of source.matchAll(/\bLang\.T\(\s*["']([^"']+)["']\s*\)/g)) {
    usedAdminKeys.add(match[1])
  }
  const rel = path.relative(process.cwd(), file).replace(/\\/g, '/')
  if (rel !== 'backend/ECommerceApp.WebSite/wwwroot/index.html' && dirWriter.test(source)) {
    localDirWriters.push(rel)
  }
}
for (const key of usedAdminKeys) {
  if (!(key in adminAr) || !(key in adminEn)) adminProblems.push(`Razor Lang.T key ${key}: missing in admin dictionaries`)
}
if (localDirWriters.length) adminProblems.push(`local dir writer outside the shell: ${localDirWriters.join(', ')}`)

console.log('admin ar/en dictionaries:', adminProblems.length ? adminProblems : 'ok')
if (adminProblems.length) process.exitCode = 1
