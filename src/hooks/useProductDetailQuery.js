import { useQuery } from '@tanstack/react-query'
import productsApi from '../api/products'

const GUID = /^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/i

/** Live product detail by canonical slug (or GUID for legacy direct links). */
export function useProductDetailQuery(identifier) {
  return useQuery({
    queryKey: ['products', 'detail', identifier],
    queryFn: async () => {
      if (!identifier) return null
      const product = GUID.test(identifier)
        ? await productsApi.getById(identifier)
        : await productsApi.getBySlug(identifier)
      if (!product?.id) throw new Error('Product not found')
      return product
    },
    enabled: Boolean(identifier),
    staleTime: 5 * 60 * 1000,
    retry: 1,
  })
}
