import shop from '../config/shop'
import { absolute, paths } from './paths'
import { resolveImageUrl } from '../utils/media'

/** Structured data builders shared by every live catalogue route. */
const siteUrl = () => shop.siteUrl.replace(/\/$/, '')
const pageUrl = (path) => absolute(path, siteUrl())
const assetUrl = (path) => {
  const resolved = resolveImageUrl(path)
  if (!resolved) return ''
  if (/^(https?:)?\/\//i.test(resolved) || resolved.startsWith('data:')) return resolved
  return pageUrl(resolved)
}
const seller = (lang) => ({ '@type': 'Organization', name: shop.brand.name[lang] ?? shop.brand.name.ar })

/**
 * Product rich-result data. Values are supplied by the live product DTO; an
 * absent image or price is never replaced with placeholder catalogue data.
 */
export function productSchema({ id, name, description, url, images = [], price, available = false, lang = 'ar' }) {
  const productUrl = url || pageUrl(paths.products)
  const numericPrice = Number(price)
  const hasLivePrice = price !== null && price !== undefined && price !== '' && Number.isFinite(numericPrice)
  return {
    '@context': 'https://schema.org',
    '@type': 'Product',
    '@id': productUrl,
    name,
    description,
    ...(id ? { sku: String(id) } : null),
    image: images.map(assetUrl).filter(Boolean),
    url: productUrl,
    offers: {
      '@type': 'Offer',
      // A missing price is omitted rather than advertised as a fake zero.
      ...(hasLivePrice ? { price: numericPrice } : null),
      priceCurrency: 'OMR',
      availability: available ? 'https://schema.org/InStock' : 'https://schema.org/OutOfStock',
      url: productUrl,
      seller: seller(lang),
    },
  }
}

/** Root → category → product crumbs for a canonical product URL. */
export function productBreadcrumbSchema({
  categoryName,
  productName,
  categorySlug,
  productSlug,
  productsLabel,
  homeLabel,
  lang = 'ar',
}) {
  const items = [
    { name: homeLabel || (lang === 'ar' ? 'الرئيسية' : 'Home'), url: siteUrl() || '/' },
    {
      name: productsLabel || (lang === 'ar' ? 'الأجهزة' : 'Equipment'),
      url: pageUrl(paths.products),
    },
  ]
  if (categorySlug && categoryName) {
    items.push({ name: categoryName, url: pageUrl(paths.category(categorySlug)) })
  }
  if (productSlug && productName) {
    items.push({ name: productName, url: pageUrl(paths.product(categorySlug, productSlug)) })
  }

  return {
    '@context': 'https://schema.org',
    '@type': 'BreadcrumbList',
    itemListElement: items.map((item, index) => ({
      '@type': 'ListItem',
      position: index + 1,
      name: item.name,
      item: item.url,
    })),
  }
}

/**
 * CollectionPage / ItemList for category and filtered listing views. Items
 * without a canonical category + product slug are skipped rather than guessed.
 */
export function collectionSchema({ name, description, url, items = [], lang = 'ar' }) {
  const links = items
    .map((item) => {
      if (!item?.categorySlug || !item?.slug) return null
      const itemName = item.localizedName || item.name
      if (!itemName) return null
      return {
        '@type': 'ListItem',
        position: 0,
        name: itemName,
        url: pageUrl(paths.product(item.categorySlug, item.slug)),
      }
    })
    .filter(Boolean)
    .map((item, index) => ({ ...item, position: index + 1 }))

  return {
    '@context': 'https://schema.org',
    '@type': 'CollectionPage',
    name,
    description,
    url: url || pageUrl(paths.products),
    inLanguage: lang,
    mainEntity: {
      '@type': 'ItemList',
      numberOfItems: links.length,
      itemListElement: links,
    },
  }
}
