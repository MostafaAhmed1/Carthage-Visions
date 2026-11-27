import { useQuery } from '@tanstack/react-query'
import productsApi from '../api/products'

/**
 * Fetch current products by GUID for cart and wishlist rows.
 * Never seeded with cached or static catalog data (N7): while loading the UI
 * shows a skeleton, and on failure it shows an explicit error state.
 */
export function useLiveProductsByIds(ids = [], enabled = true) {
  const normalizedIds = [...new Set(ids.filter(Boolean))].sort()

  return useQuery({
    queryKey: ['products', 'by-ids', normalizedIds],
    queryFn: async () => {
      const products = await Promise.all(
        normalizedIds.map((productId) => productsApi.getById(productId))
      )
      return products.filter((product) => Boolean(product?.id))
    },
    enabled: enabled && normalizedIds.length > 0,
    staleTime: 5 * 60 * 1000,
    retry: 1,
  })
}

export default useLiveProductsByIds
