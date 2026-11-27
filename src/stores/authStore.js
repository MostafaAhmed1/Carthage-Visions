import { create } from 'zustand'
import authApi from '../api/auth'

const AUTH_STORAGE_KEY = 'cv_auth_session'

const getStoredSession = () => {
  try {
    const raw = localStorage.getItem(AUTH_STORAGE_KEY)
    if (!raw) return null
    return JSON.parse(raw)
  } catch {
    return null
  }
}

const initialSession = getStoredSession()

export const useAuthStore = create((set) => ({
  user: initialSession?.user ?? null,
  token: initialSession?.token ?? null,
  refreshToken: initialSession?.refreshToken ?? null,
  isAuthenticated: Boolean(initialSession?.token),
  isLoading: false,

  setAuth: ({ token, refreshToken, user }) => {
    const session = { token, refreshToken, user }
    try {
      localStorage.setItem(AUTH_STORAGE_KEY, JSON.stringify(session))
    } catch {
      // Ignore storage write errors in restricted contexts
    }
    set({
      token,
      refreshToken,
      user,
      isAuthenticated: Boolean(token),
      isLoading: false,
    })
  },

  updateUser: (partialUser) => {
    set((state) => {
      const updatedUser = state.user ? { ...state.user, ...partialUser } : partialUser
      const updatedSession = {
        token: state.token,
        refreshToken: state.refreshToken,
        user: updatedUser,
      }
      try {
        localStorage.setItem(AUTH_STORAGE_KEY, JSON.stringify(updatedSession))
      } catch {
        // Storage write fail safe
      }
      return { user: updatedUser }
    })
  },

  logout: async () => {
    const { refreshToken } = useAuthStore.getState()
    if (refreshToken) {
      try {
        await authApi.revokeToken(refreshToken)
      } catch {
        // Continue clearing credentials even if backend revocation call fails
      }
    }

    try {
      localStorage.removeItem(AUTH_STORAGE_KEY)
    } catch {
      // Storage access fail safe
    }
    set({
      user: null,
      token: null,
      refreshToken: null,
      isAuthenticated: false,
      isLoading: false,
    })
  },

  setLoading: (isLoading) => set({ isLoading }),
}))

// Listen to custom logout event emitted by API refresh expiration
if (typeof window !== 'undefined') {
  window.addEventListener('cv_auth_logout', () => {
    useAuthStore.getState().logout()
  })

  // The API client keeps a single refresh queue; mirror its result into the store.
  window.addEventListener('cv_auth_refreshed', (event) => {
    const session = event.detail
    if (!session?.token) return
    useAuthStore.setState({
      token: session.token,
      refreshToken: session.refreshToken ?? null,
      user: session.user ?? useAuthStore.getState().user,
      isAuthenticated: true,
    })
  })
}
