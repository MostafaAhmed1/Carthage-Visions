/**
 * Offline structured-data / social-card guard. Validates the exact JSON-LD
 * builders used by live product, category and listing routes, then renders the
 * Seo component through react-helmet-async and inspects the emitted head tags.
 *
 *   node scripts/check-seo.mjs
 */
import { createServer } from 'vite'
import React from 'react'
import { renderToString } from 'react-dom/server'
import helmetAsync from 'react-helmet-async'
import { I18nextProvider } from 'react-i18next'

const { HelmetProvider } = helmetAsync

React.useLayoutEffect = React.useEffect

let failures = 0
const check = (label, condition) => {
  if (!condition) failures += 1
  console.log(`${condition ? '✓' : '✗'} ${label}`)
}

const vite = await createServer({
  server: { middlewareMode: true },
  appType: 'custom',
  logLevel: 'error',
})
const load = (entry) => vite.ssrLoadModule(entry)

try {
  const { productSchema, productBreadcrumbSchema, collectionSchema } = await load('/src/lib/seoSchema.js')
  const Seo = (await load('/src/components/layout/Seo.jsx')).default
  const i18n = (await load('/src/i18n/index.js')).default
  const shop = (await load('/src/config/shop.js')).default
  const site = shop.siteUrl.replace(/\/$/, '')
  await i18n.changeLanguage('ar')

  const id = '11111111-1111-1111-1111-111111111111'
  const productUrl = `${site}/products/cctv/dome-indoor-4mp`
  const product = productSchema({
    id,
    name: 'كاميرا قبّة 4 ميجابكسل',
    description: 'كاميرا داخلية بدقة 4 ميجابكسل',
    url: productUrl,
    images: ['/uploads/dome-1.jpg', 'https://cdn.example.test/dome-2.jpg'],
    price: 42.5,
    available: true,
    lang: 'ar',
  })

  check('Product schema has the required rich-result fields', product['@type'] === 'Product' && Boolean(product.name))
  check('Product sku comes from the live GUID, never invented', product.sku === id)
  check(
    'Product offer carries price, OMR currency, availability and seller',
    product.offers?.price === 42.5 &&
      product.offers?.priceCurrency === 'OMR' &&
      product.offers?.availability === 'https://schema.org/InStock' &&
      product.offers?.seller?.name === 'قرطاج فيجن',
  )
  check(
    'Product images are absolute without double-prefixing the site URL',
    product.image[0] === `${site}/uploads/dome-1.jpg` &&
      product.image[1] === 'https://cdn.example.test/dome-2.jpg',
  )

  const unpriced = productSchema({ id, name: 'No price', url: productUrl, price: null })
  check('A missing live price is omitted, never advertised as a fake zero', !('price' in unpriced.offers))

  const breadcrumb = productBreadcrumbSchema({
    categoryName: 'الكاميرات',
    productName: 'كاميرا قبّة 4 ميجابكسل',
    categorySlug: 'cctv',
    productSlug: 'dome-indoor-4mp',
    productsLabel: 'الأجهزة',
    homeLabel: 'الرئيسية',
    lang: 'ar',
  })
  check(
    'BreadcrumbList runs root → products → category → product',
    breadcrumb['@type'] === 'BreadcrumbList' &&
      breadcrumb.itemListElement.length === 4 &&
      breadcrumb.itemListElement[3].item === productUrl &&
      breadcrumb.itemListElement.every((item, index) => item.position === index + 1),
  )

  const collection = collectionSchema({
    name: 'الكاميرات',
    description: 'كاميرات مراقبة أصلية',
    url: `${site}/products/cctv`,
    items: [
      { name: 'Dome', slug: 'dome-indoor-4mp', categorySlug: 'cctv', localizedName: 'كاميرا قبّة' },
      { name: 'Missing category', slug: 'orphan' },
    ],
    lang: 'ar',
  })
  check(
    'CollectionPage lists only canonical live product URLs',
    collection['@type'] === 'CollectionPage' &&
      collection.mainEntity.numberOfItems === 1 &&
      collection.mainEntity.itemListElement[0].url === productUrl,
  )

  const helmetContext = {}
  renderToString(
    React.createElement(
      HelmetProvider,
      { context: helmetContext },
      React.createElement(
        I18nextProvider,
        { i18n },
        React.createElement(Seo, {
          title: 'كاميرا قبّة | قرطاج فيجن',
          description: 'وصف الكاميرا',
          path: '/products/cctv/dome-indoor-4mp',
          image: 'https://cdn.example.test/dome-2.jpg',
          jsonLd: [product, breadcrumb, collection],
          type: 'product',
        }),
      ),
    ),
  )

  const head = helmetContext.helmet
  const meta = head?.meta?.toString() ?? ''
  const links = head?.link?.toString() ?? ''
  const scripts = head?.script?.toString() ?? ''
  check('Open Graph title, description and canonical URL are emitted', meta.includes('og:title') && meta.includes('og:description') && links.includes('rel="canonical"'))
  check(
    'Open Graph image uses the real asset URL, not a duplicated site prefix',
    meta.includes('https://cdn.example.test/dome-2.jpg') && !meta.includes(`${site}https`),
  )
  check('JSON-LD scripts contain Product, BreadcrumbList and CollectionPage', ['Product', 'BreadcrumbList', 'CollectionPage'].every((type) => scripts.includes(type)))
  const hasHreflang = /hreflang="?ar"?/i.test(links) && /hreflang="?en"?/i.test(links)
  if (!hasHreflang) console.log('    ', links)
  check('hreflang alternates are present for both locales', hasHreflang)
} finally {
  await vite.close()
}

console.log(failures ? `\n${failures} check(s) failed.` : '\nSEO structured data and social cards look correct.')
process.exit(failures ? 1 : 0)
