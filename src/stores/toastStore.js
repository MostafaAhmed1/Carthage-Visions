import { create } from 'zustand'

export const useToastStore = create((set, get) => ({
  toasts: [],

  addToast: ({ type = 'info', title = '', message = '', duration = 4000 }) => {
    const id = Date.now().toString(36) + Math.random().toString(36).substring(2, 6)
    const newToast = { id, type, title, message, duration }

    set((state) => ({
      toasts: [...state.toasts, newToast],
    }))

    if (duration > 0) {
      setTimeout(() => {
        get().removeToast(id)
      }, duration)
    }

    return id
  },

  removeToast: (id) => {
    set((state) => ({
      toasts: state.toasts.filter((t) => t.id !== id),
    }))
  },

  clearToasts: () => set({ toasts: [] }),
}))

// Convenient global helper object for emitting toasts without hooks
export const toast = {
  success: (message, title = '') =>
    useToastStore.getState().addToast({ type: 'success', title, message }),
  error: (message, title = '') =>
    useToastStore.getState().addToast({ type: 'error', title, message }),
  info: (message, title = '') =>
    useToastStore.getState().addToast({ type: 'info', title, message }),
  warning: (message, title = '') =>
    useToastStore.getState().addToast({ type: 'warning', title, message }),
}
