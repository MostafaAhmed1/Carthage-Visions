import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { ApiError } from '../api/client'
import wishlistApi from '../api/wishlist'
import { useAuthStore } from '../stores/authStore'
import { useWishlistStore } from '../stores/wishlistStore'
import useLiveProductsByIds from './useLiveProductsByIds'

/**
 * Authenticated wishlists live in /api/Wishlists; guests keep IDs locally.
 * Product rows are always fetched live so no cached name or price is presented
 * as current server data (N7).
 */
export function useWishlistController() {
  const queryClient = useQueryClient()
  const isAuthenticated = useAuthStore((state) => state.isAuthenticated)
  const userId = useAuthStore((state) => state.user?.id)
  const localIds = useWishlistStore((state) => state.itemIds)

  const serverWishlist = useQuery({
    queryKey: ['wishlist', 'user', userId],
    queryFn: async () => {
      try {
        const wishlist = await wishlistApi.getUserWishlist(userId)
        return wishlist || { items: [] }
      } catch (error) {
        if (error instanceof ApiError && error.status === 404) return { items: [] }
        throw error
      }
    },
    enabled: isAuthenticated && Boolean(userId),
    staleTime: 0,
    retry: 1,
  })

  const ids = isAuthenticated
    ? (serverWishlist.data?.items || []).map((item) => item.productId)
    : localIds

  const liveProducts = useLiveProductsByIds(ids, ids.length > 0)

  const invalidateWishlist = () =>
    queryClient.invalidateQueries({ queryKey: ['wishlist', 'user', userId] })

  const add = useMutation({
    mutationFn: (productId) => wishlistApi.addProduct(userId, productId),
    onSuccess: invalidateWishlist,
  })

  const remove = useMutation({
    mutationFn: (productId) => wishlistApi.removeProduct(userId, productId),
    onSuccess: invalidateWishlist,
  })

  const clear = useMutation({
    mutationFn: () => wishlistApi.clearWishlist(userId),
    onSuccess: invalidateWishlist,
  })

  const isInWishlist = (productId) => ids.includes(productId)

  const toggleWishlist = async (productId) => {
    const exists = isInWishlist(productId)
    if (isAuthenticated && userId) {
      if (exists) await remove.mutateAsync(productId)
      else await add.mutateAsync(productId)
    } else {
      useWishlistStore.getState().toggleWishlist(productId)
    }
    return !exists
  }

  const clearWishlist = async () => {
    if (isAuthenticated && userId) await clear.mutateAsync()
    else useWishlistStore.getState().clearWishlist()
  }

  return {
    ids,
    items: liveProducts.data || [],
    isLoading: isAuthenticated ? serverWishlist.isLoading || liveProducts.isLoading : liveProducts.isLoading,
    isError: isAuthenticated ? serverWishlist.isError || liveProducts.isError : liveProducts.isError,
    isGuest: !isAuthenticated,
    isInWishlist,
    toggleWishlist,
    clearWishlist,
    refetch: () => {
      if (isAuthenticated) serverWishlist.refetch()
      if (ids.length > 0) liveProducts.refetch()
    },
    isMutating: add.isPending || remove.isPending || clear.isPending,
  }
}

export default useWishlistController
