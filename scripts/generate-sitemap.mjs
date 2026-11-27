/**
 * Regenerate public/sitemap.xml from the authoritative backend catalogue.
 * Never writes a partial or empty sitemap: a failed/unreachable API leaves the
 * committed file untouched so stale URLs are not advertised.
 *
 *   npm run sitemap:generate
 *   SITEMAP_API_URL=https://api.example.test SITEMAP_SITE_URL=https://example.test npm run sitemap:generate
 */
const api = (process.env.SITEMAP_API_URL || process.env.VITE_API_PROXY_TARGET || 'http://localhost:5080').replace(/\/$/, '')
const site = (process.env.SITEMAP_SITE_URL || 'https://carthage-visions.ithbat.cloud').replace(/\/$/, '')
const outFile = new URL('../public/sitemap.xml', import.meta.url)

const get = async (path) => {
  const response = await fetch(`${api}/api${path}`, { headers: { Accept: 'application/json' } })
  if (!response.ok) throw new Error(`Backend ${path} responded ${response.status}`)
  const payload = await response.json()
  return payload?.data ?? payload
}

const escapeXml = (value) =>
  String(value)
    .replace(/&/g, '&amp;')
    .replace(/</g, '&lt;')
    .replace(/>/g, '&gt;')
    .replace(/"/g, '&quot;')
    .replace(/'/g, '&apos;')

const staticRoutes = [
  ['/', 'monthly', '1.0'],
  ['/products', 'weekly', '0.9'],
  ['/packages', 'monthly', '0.9'],
  ['/solutions', 'monthly', '0.9'],
  ['/solutions/homes-villas', 'monthly', '0.8'],
  ['/solutions/shops-retail', 'monthly', '0.8'],
  ['/solutions/offices', 'monthly', '0.8'],
  ['/solutions/farms-rural', 'monthly', '0.8'],
  ['/solutions/warehouses-sites', 'monthly', '0.8'],
  ['/services', 'monthly', '0.9'],
  ['/site-survey', 'monthly', '1.0'],
  ['/support', 'monthly', '0.8'],
  ['/projects', 'monthly', '0.7'],
  ['/brands', 'yearly', '0.6'],
  ['/about', 'monthly', '0.7'],
  ['/blog', 'weekly', '0.8'],
  ['/blog/choosing-cameras-for-a-villa', 'yearly', '0.6'],
  ['/blog/night-vision-explained', 'yearly', '0.6'],
  ['/blog/how-many-cameras-do-you-need', 'yearly', '0.6'],
  ['/blog/protecting-your-shop', 'yearly', '0.6'],
  ['/blog/remote-viewing-safely', 'yearly', '0.6'],
  ['/faq', 'monthly', '0.8'],
  ['/contact', 'monthly', '0.9'],
]

const urlEntry = (path, changefreq, priority, lastmod) => {
  const loc = `${site}${path}`
  const en = path === '/' ? `${site}/?lang=en` : `${site}${path}?lang=en`
  return [
    '  <url>',
    `    <loc>${escapeXml(loc)}</loc>`,
    `    <xhtml:link rel="alternate" hreflang="ar" href="${escapeXml(loc)}"/>`,
    `    <xhtml:link rel="alternate" hreflang="en" href="${escapeXml(en)}"/>`,
    '    <xhtml:link rel="alternate" hreflang="x-default" href="' + escapeXml(loc) + '"/>',
    lastmod ? `    <lastmod>${lastmod}</lastmod>` : '',
    `    <changefreq>${changefreq}</changefreq>`,
    `    <priority>${priority}</priority>`,
    '  </url>',
  ]
    .filter(Boolean)
    .join('\n')
}

try {
  const categories = await get('/Category')
  if (!Array.isArray(categories)) throw new Error('Backend /Category did not return a list')

  const products = []
  let pageIndex = 1
  let totalPages = 1
  do {
    const result = await get(`/Product/filter?pageIndex=${pageIndex}&pageSize=500`)
    products.push(...(Array.isArray(result?.items) ? result.items : []))
    totalPages = Number(result?.totalPages) || 1
    pageIndex += 1
  } while (pageIndex <= totalPages)

  if (!products.length) throw new Error('Backend returned no products; refusing to write an empty sitemap')

  const today = new Date().toISOString().slice(0, 10)
  const entries = staticRoutes.map(([path, changefreq, priority]) => urlEntry(path, changefreq, priority, today))

  categories
    .filter((category) => category?.slug)
    .forEach((category) => entries.push(urlEntry(`/products/${category.slug}`, 'weekly', '0.8', today)))

  products
    .filter((product) => product?.slug && product?.categorySlug)
    .forEach((product) => entries.push(urlEntry(`/products/${product.categorySlug}/${product.slug}`, 'weekly', '0.7', today)))

  const xml = `<?xml version="1.0" encoding="UTF-8"?>
<!-- Generated from ${escapeXml(api)} by npm run sitemap:generate. Do not hand-edit. -->
<urlset xmlns="http://www.sitemaps.org/schemas/sitemap/0.9"
        xmlns:xhtml="http://www.w3.org/1999/xhtml">
${entries.join('\n')}
</urlset>
`
  const { writeFile } = await import('node:fs/promises')
  await writeFile(outFile, xml, 'utf8')
  console.log(`Generated sitemap with ${entries.length} URLs from the backend catalogue.`)
} catch (error) {
  console.error(`Sitemap generation failed: ${error.message}`)
  process.exit(1)
}
