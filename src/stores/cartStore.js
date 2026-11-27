import { create } from 'zustand'

const CART_STORAGE_KEY = 'cv_guest_cart'

const getStoredCart = () => {
  try {
    const raw = localStorage.getItem(CART_STORAGE_KEY)
    if (!raw) return []
    return JSON.parse(raw)
  } catch {
    return []
  }
}

export const useCartStore = create((set, get) => ({
  items: getStoredCart(),
  isDrawerOpen: false,
  isLoading: false,

  openDrawer: () => set({ isDrawerOpen: true }),
  closeDrawer: () => set({ isDrawerOpen: false }),
  toggleDrawer: () => set((state) => ({ isDrawerOpen: !state.isDrawerOpen })),

  setItems: (items) => {
    try {
      localStorage.setItem(CART_STORAGE_KEY, JSON.stringify(items))
    } catch {
      // Storage access fail safe
    }
    set({ items })
  },

  addItem: (product, quantity = 1) => {
    const items = [...get().items]
    const existingIndex = items.findIndex((i) => i.productId === product.id)

    if (existingIndex > -1) {
      items[existingIndex].quantity += quantity
    } else {
      items.push({
        productId: product.id,
        product,
        quantity,
        unitPrice: product.price ?? product.priceFrom ?? 0,
      })
    }

    get().setItems(items)
  },

  updateQuantity: (productId, quantity) => {
    if (quantity <= 0) {
      get().removeItem(productId)
      return
    }

    const items = get().items.map((i) =>
      i.productId === productId ? { ...i, quantity } : i
    )
    get().setItems(items)
  },

  removeItem: (productId) => {
    const items = get().items.filter((i) => i.productId !== productId)
    get().setItems(items)
  },

  clearCart: () => {
    try {
      localStorage.removeItem(CART_STORAGE_KEY)
    } catch {
      // Storage access fail safe
    }
    set({ items: [] })
  },

  // Used after a server merge: keep the merged items but stop persisting them as guest data.
  clearGuestStorage: () => {
    try {
      localStorage.removeItem(CART_STORAGE_KEY)
    } catch {
      // Storage access fail safe
    }
  },

  setLoading: (isLoading) => set({ isLoading }),

  // Computed helpers (called as functions to always read fresh state)
  totalItemsCount: () => get().items.reduce((sum, i) => sum + i.quantity, 0),
  subtotalAmount: () =>
    get().items.reduce((sum, i) => sum + (i.unitPrice ?? 0) * i.quantity, 0),
  total: () =>
    get().items.reduce((sum, i) => sum + (i.unitPrice ?? 0) * i.quantity, 0),
}))
