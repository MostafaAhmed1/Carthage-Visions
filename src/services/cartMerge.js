import cartApi from '../api/cart'
import i18n from '../i18n'
import { useAuthStore } from '../stores/authStore'
import { useCartStore } from '../stores/cartStore'
import { toast } from '../stores/toastStore'

/**
 * Merge the guest cart into the server cart after login/register.
 * The server takes the larger quantity and clamps it to live stock; prices are
 * always recomputed there, so the client never shows a stale price as live.
 */
export async function mergeGuestCart() {
  const auth = useAuthStore.getState()
  const guestItems = useCartStore.getState().items
  if (!auth.isAuthenticated || !auth.user?.id || guestItems.length === 0) return null

  try {
    const cart = await cartApi.mergeGuestCart(
      guestItems.map((item) => ({ productId: item.productId, quantity: item.quantity }))
    )

    const items = (cart.items || []).map((item) => ({
      productId: item.productId,
      quantity: item.quantity,
      unitPrice: item.unitPrice,
      product: {
        id: item.productId,
        name: item.productName,
        nameAr: item.productName,
        nameEn: item.productName,
        imageUrls: item.productImage ? [item.productImage] : [],
        basePrice: item.unitPrice,
        discountedPrice: item.unitPrice,
        stockQuantity: item.stockQuantity,
      },
    }))

    useCartStore.getState().setItems(items)
    useCartStore.getState().clearGuestStorage()
    toast.success(i18n.t('catalog.mergedGuestCart'))
    return cart
  } catch (error) {
    toast.error(i18n.t('catalog.cartSyncFailed'))
    return null
  }
}
