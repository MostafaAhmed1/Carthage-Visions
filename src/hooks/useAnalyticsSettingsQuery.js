import { useQuery } from '@tanstack/react-query'
import analyticsApi from '../api/analytics'

/**
 * Public analytics identifiers for the storefront runtime. Enabled only after
 * the visitor accepts cookies; cached for 30 minutes so route changes never
 * refetch. Falls back to shop.js values when the backend is unreachable.
 */
export function useAnalyticsSettingsQuery(enabled = false) {
  return useQuery({
    queryKey: ['analytics', 'public'],
    queryFn: async () => {
      const data = await analyticsApi.getPublic()
      return data && typeof data === 'object' ? data : {}
    },
    enabled,
    staleTime: 30 * 60 * 1000,
    gcTime: 60 * 60 * 1000,
    retry: 1,
    refetchOnWindowFocus: false,
  })
}

export default useAnalyticsSettingsQuery
