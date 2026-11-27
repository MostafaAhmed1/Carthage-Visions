import { useQuery } from '@tanstack/react-query'
import categoriesApi from '../api/categories'

/** Live popular categories with their current products from /api/Category/mainWithProducts/{count}. */
export function useMainCategoriesWithProducts(count = 4) {
  return useQuery({
    queryKey: ['categories', 'main-with-products', count],
    queryFn: async () => {
      const data = await categoriesApi.getMainWithProducts(count)
      return Array.isArray(data) ? data : []
    },
    staleTime: 5 * 60 * 1000,
    retry: 1,
  })
}

export default useMainCategoriesWithProducts
