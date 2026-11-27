/** Bilingual fields come from the backend; never translate them in the browser. */
export function localizedName(item, lang = 'ar') {
  if (!item) return ''
  if (lang === 'en') return item.nameEn || item.nameAr || item.name || ''
  return item.nameAr || item.nameEn || item.name || ''
}

export function localizedDescription(item, lang = 'ar') {
  if (!item) return ''
  if (lang === 'en') return item.descriptionEn || item.descriptionAr || item.description || ''
  return item.descriptionAr || item.descriptionEn || item.description || ''
}

/** ProductDto.Slug / CategoryDto.Slug are authoritative for canonical URLs. */
export function productHref(product, categorySlug) {
  const cat = product?.categorySlug || categorySlug
  if (!cat || !product?.slug) return '/products'
  return `/products/${encodeURIComponent(cat)}/${encodeURIComponent(product.slug)}`
}
