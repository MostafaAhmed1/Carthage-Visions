import { create } from 'zustand'

const WISHLIST_STORAGE_KEY = 'cv_wishlist'

const getStoredWishlist = () => {
  try {
    const raw = localStorage.getItem(WISHLIST_STORAGE_KEY)
    if (!raw) return []
    return JSON.parse(raw)
  } catch {
    return []
  }
}

export const useWishlistStore = create((set, get) => ({
  itemIds: getStoredWishlist(),
  isLoading: false,

  setWishlist: (ids) => {
    const itemIds = Array.isArray(ids) ? ids : []
    try {
      localStorage.setItem(WISHLIST_STORAGE_KEY, JSON.stringify(itemIds))
    } catch {
      // Storage access fail safe
    }
    set({ itemIds })
  },

  toggleWishlist: (productId) => {
    const current = [...get().itemIds]
    const exists = current.includes(productId)
    const next = exists ? current.filter((id) => id !== productId) : [...current, productId]
    get().setWishlist(next)
    return !exists
  },

  isInWishlist: (productId) => get().itemIds.includes(productId),

  clearWishlist: () => {
    try {
      localStorage.removeItem(WISHLIST_STORAGE_KEY)
    } catch {
      // Storage access fail safe
    }
    set({ itemIds: [] })
  },

  setLoading: (isLoading) => set({ isLoading }),
}))
