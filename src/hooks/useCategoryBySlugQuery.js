import { useQuery } from '@tanstack/react-query'
import categoriesApi from '../api/categories'

/** Live category lookup by canonical slug. Never falls back to static catalog data. */
export function useCategoryBySlugQuery(slug, enabled = true) {
  return useQuery({
    queryKey: ['categories', 'detail', slug],
    queryFn: async () => {
      if (!slug) return null
      const category = await categoriesApi.getBySlug(slug)
      if (!category?.id) throw new Error('Category not found')
      return category
    },
    enabled: Boolean(slug) && enabled,
    staleTime: 10 * 60 * 1000,
    retry: 1,
  })
}
