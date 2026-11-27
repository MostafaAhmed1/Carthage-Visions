import { useQuery } from '@tanstack/react-query'
import categoriesApi from '../api/categories'

/**
 * Live categories only. Static catalog data is never presented as backend data
 * (N7): when the API fails the UI shows an explicit degraded state instead.
 */
export function useCategoriesQuery() {
  return useQuery({
    queryKey: ['categories', 'tree'],
    queryFn: async () => {
      const data = await categoriesApi.getAll()
      return Array.isArray(data) ? data : []
    },
    staleTime: 10 * 60 * 1000,
    gcTime: 30 * 60 * 1000,
    retry: 1,
  })
}
