/** Server-provided effective price: discountedPrice wins only when it is a real reduction. */
export function effectivePrice(product) {
  if (!product) return null
  const base = Number(product.basePrice ?? product.price ?? 0)
  const discounted = product.discountedPrice === null || product.discountedPrice === undefined
    ? null
    : Number(product.discountedPrice)

  if (discounted !== null && discounted < base) return discounted
  return base || null
}
