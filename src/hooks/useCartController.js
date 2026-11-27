import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import cartApi from '../api/cart'
import { useAuthStore } from '../stores/authStore'
import { useCartStore } from '../stores/cartStore'
import { effectivePrice } from '../utils/pricing'
import useLiveProductsByIds from './useLiveProductsByIds'

/**
 * One cart controller for both modes:
 * - authenticated users read/write the server cart (/api/Cart);
 * - guests keep quantities locally but every price and stock value comes from
 *   a live product query, never from the value stored at add-to-cart time (N1/N7).
 */
export function useCartController() {
  const queryClient = useQueryClient()
  const isAuthenticated = useAuthStore((state) => state.isAuthenticated)
  const userId = useAuthStore((state) => state.user?.id)
  const guestItems = useCartStore((state) => state.items)

  const serverCart = useQuery({
    queryKey: ['cart', 'user', userId],
    queryFn: () => cartApi.getCart(),
    enabled: isAuthenticated && Boolean(userId),
    staleTime: 0,
    retry: 1,
  })

  const sourceItems = isAuthenticated
    ? (serverCart.data?.items || []).map((item) => ({
        productId: item.productId,
        cartItemId: item.id,
        quantity: item.quantity,
        serverUnitPrice: item.unitPrice,
        serverSubtotal: item.subtotal,
        stockQuantity: item.stockQuantity,
      }))
    : guestItems.map((item) => ({
        productId: item.productId,
        cartItemId: null,
        quantity: item.quantity,
        stockQuantity: item.product?.stockQuantity,
      }))

  const liveProducts = useLiveProductsByIds(
    sourceItems.map((item) => item.productId),
    sourceItems.length > 0
  )
  const productsById = new Map((liveProducts.data || []).map((product) => [product.id, product]))

  const rows = sourceItems.map((item) => {
    const product = productsById.get(item.productId)
    const livePrice = effectivePrice(product)
    const unitPrice =
      item.serverUnitPrice !== undefined && item.serverUnitPrice !== null
        ? Number(item.serverUnitPrice)
        : livePrice
    const lineTotal =
      item.serverSubtotal !== undefined && item.serverSubtotal !== null
        ? Number(item.serverSubtotal)
        : (unitPrice ?? 0) * item.quantity

    return {
      ...item,
      product,
      unitPrice,
      lineTotal,
      stockQuantity: item.stockQuantity ?? product?.stockQuantity ?? 0,
      isPriceLive: unitPrice !== null && unitPrice !== undefined,
    }
  })

  const invalidateCart = () => queryClient.invalidateQueries({ queryKey: ['cart', 'user', userId] })

  const add = useMutation({
    mutationFn: async ({ product, productId, quantity }) => {
      if (isAuthenticated) {
        return cartApi.addItem({ productId, quantity })
      }
      const stock = Number(product?.stockQuantity ?? quantity)
      useCartStore.getState().addItem(product, Math.max(1, Math.min(quantity, stock || quantity)))
      return null
    },
    onSuccess: invalidateCart,
  })

  const update = useMutation({
    mutationFn: async ({ productId, cartItemId, quantity, stockQuantity }) => {
      const safeQuantity = Math.max(1, Math.min(quantity, stockQuantity || quantity))
      if (isAuthenticated && cartItemId) {
        return cartApi.updateItem(cartItemId, { cartItemId, quantity: safeQuantity })
      }
      useCartStore.getState().updateQuantity(productId, safeQuantity)
      return null
    },
    onSuccess: invalidateCart,
  })

  const remove = useMutation({
    mutationFn: async ({ productId, cartItemId }) => {
      if (isAuthenticated && cartItemId) {
        return cartApi.removeItem(cartItemId)
      }
      useCartStore.getState().removeItem(productId)
      return null
    },
    onSuccess: invalidateCart,
  })

  const clear = useMutation({
    mutationFn: async () => {
      if (isAuthenticated) return cartApi.clearCart()
      useCartStore.getState().clearCart()
      return null
    },
    onSuccess: invalidateCart,
  })

  const serverTotal = serverCart.data?.totalAmount
  const subtotal =
    isAuthenticated && serverTotal !== undefined && serverTotal !== null
      ? Number(serverTotal)
      : rows.reduce((sum, row) => sum + (row.lineTotal || 0), 0)

  return {
    items: rows,
    isLoading: isAuthenticated ? serverCart.isLoading || liveProducts.isLoading : liveProducts.isLoading,
    isError: isAuthenticated ? serverCart.isError || liveProducts.isError : liveProducts.isError,
    isGuest: !isAuthenticated,
    subtotal,
    totalCount: rows.reduce((sum, row) => sum + row.quantity, 0),
    refetch: () => {
      if (isAuthenticated) serverCart.refetch()
      if (sourceItems.length > 0) liveProducts.refetch()
    },
    addItem: (product, quantity = 1) =>
      add.mutateAsync({ product, productId: product?.id, quantity }),
    updateQuantity: (row, quantity) =>
      update.mutateAsync({
        productId: row.productId,
        cartItemId: row.cartItemId,
        quantity,
        stockQuantity: row.stockQuantity,
      }),
    removeItem: (row) => remove.mutateAsync({ productId: row.productId, cartItemId: row.cartItemId }),
    clearCart: () => clear.mutateAsync(),
    isMutating: add.isPending || update.isPending || remove.isPending || clear.isPending,
  }
}

export default useCartController
