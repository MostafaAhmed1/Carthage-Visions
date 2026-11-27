import { useQuery } from '@tanstack/react-query'
import productsApi from '../api/products'

/** Server-driven product listing. No static fallback is mixed into live results. */
export function useProductsQuery(filters = {}) {
  const {
    pageIndex = 1,
    pageSize = 12,
    searchTerm = '',
    minPrice,
    maxPrice,
    inStock,
    hasDiscount,
    categoryIds = [],
    sortBy,
    ascending,
    enabled = true,
  } = filters

  const normalizedCategoryIds = Array.isArray(categoryIds)
    ? categoryIds
    : categoryIds
      ? [categoryIds]
      : []

  return useQuery({
    queryKey: [
      'products',
      'list',
      {
        pageIndex,
        pageSize,
        searchTerm,
        minPrice,
        maxPrice,
        inStock,
        hasDiscount,
        categoryIds: normalizedCategoryIds,
        sortBy,
        ascending,
      },
    ],
    queryFn: async () => {
      // Search endpoint only accepts searchTerm and paging; keep other filters out.
      if (searchTerm?.trim()) {
        const data = await productsApi.search(searchTerm.trim(), { pageIndex, pageSize })
        return normalizePage(data, pageIndex)
      }

      const data = await productsApi.filter({
        pageIndex,
        pageSize,
        minPrice,
        maxPrice,
        inStock,
        hasDiscount,
        categoryIds: normalizedCategoryIds,
        sortBy,
        ascending,
      })
      return normalizePage(data, pageIndex)
    },
    enabled,
    staleTime: 5 * 60 * 1000,
    retry: 1,
  })
}

function normalizePage(data, fallbackPageIndex) {
  const items = Array.isArray(data?.items) ? data.items : []
  return {
    items,
    pageIndex: data?.pageIndex ?? fallbackPageIndex,
    totalPages: data?.totalPages ?? 1,
    totalCount: data?.totalCount ?? items.length,
    hasPreviousPage: Boolean(data?.hasPreviousPage),
    hasNextPage: Boolean(data?.hasNextPage),
  }
}
