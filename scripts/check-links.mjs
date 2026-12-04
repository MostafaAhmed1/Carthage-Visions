/**
 * Validates the one thing the whole site depends on: WhatsApp and tel links.
 * Builds a link for every page label in both languages and asserts that the
 * prefilled message carries the brand, the context and the page reference.
 *
 *   node scripts/check-links.mjs
 */
import { build } from 'esbuild'
import { mkdtemp } from 'node:fs/promises'
import { readFileSync } from 'node:fs'
import { tmpdir } from 'node:os'
import path from 'node:path'

const dir = await mkdtemp(path.join(tmpdir(), 'cv-links-'))
let counter = 0

async function load(entry) {
  const outfile = path.join(dir, `m${counter++}.mjs`)
  await build({
    entryPoints: [entry],
    bundle: true,
    format: 'esm',
    platform: 'node',
    outfile,
    define: { 'import.meta.env.DEV': 'false' },
    logLevel: 'silent',
  })
  return import(`file://${outfile}`)
}

const { buildWhatsAppLink, buildTelLink, plainPhone } = await load('src/lib/whatsapp.js')
const { paths } = await load('src/lib/paths.js')
const { NUMBERING_SYSTEM } = await load('src/lib/format.js')
const en = (await load('src/i18n/locales/en.js')).default
const ar = (await load('src/i18n/locales/ar.js')).default
const appSource = readFileSync('src/App.jsx', 'utf8')

let failures = 0
const check = (label, condition) => {
  if (!condition) failures += 1
  console.log(`${condition ? '✓' : '✗'} ${label}`)
}

const pages = [
  'home',
  'solutions',
  'services',
  'survey',
  'support',
  'projects',
  'about',
  'blog',
  'post',
  'faq',
  'contact',
]

for (const lang of ['ar', 'en']) {
  const dict = lang === 'ar' ? ar : en
  const brand = lang === 'ar' ? 'قرطاج فيجن' : 'Carthage Visions'
  const hello = lang === 'ar' ? 'السلام عليكم' : 'Hello'
  let allOk = true

  for (const key of pages) {
    const page = dict.wa.pages[key]
    const context = dict.wa.contexts.general
    const href = buildWhatsAppLink({ context, lang, page })
    const decoded = decodeURIComponent(href.split('?text=')[1] ?? '')
    const ok =
      href.startsWith('https://wa.me/') &&
      !href.includes('+') &&
      decoded.includes(brand) &&
      decoded.includes(hello) &&
      decoded.includes(context) &&
      decoded.includes(page)
    if (!ok) {
      allOk = false
      check(`[${lang}] ${key} message`, false)
      console.log('    ', decoded.replace(/\n/g, ' | '))
    }
  }

  check(`[${lang}] all ${pages.length} page messages carry brand + context + page`, allOk)
}

check('tel: link is E.164', buildTelLink().startsWith('tel:+'))
check('tel: link has no spaces', !buildTelLink().includes(' '))
check('number is digits only', /^\d+$/.test(plainPhone().replace('+', '')))

// Internal routes: every path produced by the shared helper must be registered
// in App.jsx. Legacy singular/id URLs are expected only as redirects.
const staticRoutes = [
  paths.home,
  paths.products,
  paths.solutions,
  paths.services,
  paths.survey,
  paths.support,
  paths.projects,
  paths.packages,
  paths.brands,
  paths.about,
  paths.blog,
  paths.faq,
  paths.offer,
  paths.contact,
  paths.privacy,
  paths.terms,
  paths.cart,
  paths.checkout,
  paths.paymentResult,
  paths.account,
  '/auth/login',
  '/auth/register',
  '/auth/forgot-password',
  '/auth/reset-password',
]
const dynamicRoutes = [
  '/solutions/:slug',
  '/products/:legacyParam',
  '/products/:categorySlug/:productSlug',
  '/product/:slug',
  '/projects/:slug',
  '/blog/:slug',
  '/checkout/direct-transfer/:orderId',
]
const nestedRoutes = ['profile', 'addresses', 'orders', 'orders/:orderId', 'wishlist']

const missingRoutes = [...staticRoutes, ...dynamicRoutes].filter(
  (route) => !appSource.includes(`path="${route}"`) && !appSource.includes(`path='${route}'`),
)
check(`App registers every internal route (${staticRoutes.length + dynamicRoutes.length})`, missingRoutes.length === 0)
if (missingRoutes.length) console.log('    missing:', missingRoutes.join(', '))

const missingNested = nestedRoutes.filter((route) => !appSource.includes(`path="${route}"`))
check('App registers every nested account route', missingNested.length === 0)
if (missingNested.length) console.log('    missing:', missingNested.join(', '))

const canonical = paths.product('cctv', 'dome-indoor-4mp')
check('Canonical product path is category/slug without an id suffix', canonical === '/products/cctv/dome-indoor-4mp' && !canonical.includes('--'))
check('Canonical category path uses the slug, not a GUID', paths.category('cctv') === '/products/cctv')

// Structured WhatsApp payloads must carry the live-looking values verbatim.
const decoded = (href) => decodeURIComponent(href.split('?text=')[1] ?? '')
const productPrice = 42.5
const cartTotal = 220
for (const lang of ['ar', 'en']) {
  const productText = decoded(
    buildWhatsAppLink({
      lang,
      page: 'link-check',
      product: {
        name: lang === 'ar' ? 'كاميرا قبّة 4 ميجابكسل' : '4MP dome camera',
        price: productPrice,
        category: lang === 'ar' ? 'الكاميرات' : 'Cameras',
        url: `https://carthage-visions.ithbat.cloud${canonical}`,
      },
    }),
  )
  const productLabels = lang === 'ar'
    ? ['• الطراز:', '• السعر:', '• التصنيف:', '• الرابط:']
    : ['• Model:', '• Price:', '• Category:', '• Link:']
  check(
    `[${lang}] structured product payload carries model, price, category and canonical URL`,
    productLabels.every((label) => productText.includes(label)) &&
      productText.includes(canonical) &&
      productText.includes(new Intl.NumberFormat(lang === 'ar' ? 'ar-OM' : 'en-OM', { numberingSystem: NUMBERING_SYSTEM, maximumFractionDigits: 3 }).format(productPrice)),
  )

  const cartText = decoded(
    buildWhatsAppLink({
      lang,
      page: 'link-check',
      cart: {
        items: [
          { name: 'Dome', quantity: 4, price: 20 },
          { name: 'Recorder', quantity: 1, price: 200 },
        ],
        total: cartTotal,
      },
    }),
  )
  check(
    `[${lang}] structured cart payload carries exact quantities and total`,
    cartText.includes(lang === 'ar' ? '• Dome (عدد 4)' : '• Dome (x4)') &&
      cartText.includes(lang === 'ar' ? '• Recorder (عدد 1)' : '• Recorder (x1)') &&
      cartText.includes(new Intl.NumberFormat(lang === 'ar' ? 'ar-OM' : 'en-OM', { numberingSystem: NUMBERING_SYSTEM, maximumFractionDigits: 3 }).format(cartTotal)),
  )

  const rawOverride = decoded(
    buildWhatsAppLink({
      lang,
      page: 'link-check',
      rawText: 'رسالة مخصصة',
      product: { name: 'Ignored', price: 10 },
    }),
  )
  check(`[${lang}] rawText keeps priority over structured payloads`, rawOverride.includes('رسالة مخصصة') && !rawOverride.includes('Ignored'))
}

console.log(failures ? `\n${failures} check(s) failed.` : '\nWhatsApp, tel and internal links look correct.')
process.exitCode = failures ? 1 : 0
