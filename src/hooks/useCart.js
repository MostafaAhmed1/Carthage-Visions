// src/hooks/useCart.js
/**
 * useCart – thin abstraction over useCartStore.
 * Provides computed values and a unified API so components
 * don't need to know whether the cart is in guest or authenticated mode.
 */
import { useCartStore } from '../stores/cartStore';

export function useCart() {
  const store = useCartStore();

  const subtotalAmount = store.items.reduce(
    (sum, i) => sum + (i.unitPrice ?? 0) * i.quantity,
    0,
  );
  const totalItemsCount = store.items.reduce((sum, i) => sum + i.quantity, 0);

  return {
    // State
    items: store.items,
    isDrawerOpen: store.isDrawerOpen,
    isLoading: store.isLoading,

    // Computed
    subtotalAmount,
    totalItemsCount,
    total: subtotalAmount, // alias

    // Actions
    addItem: store.addItem,
    removeItem: store.removeItem,
    updateQuantity: store.updateQuantity,
    clearCart: store.clearCart,
    openDrawer: store.openDrawer,
    closeDrawer: store.closeDrawer,
    toggleDrawer: store.toggleDrawer,
  };
}
