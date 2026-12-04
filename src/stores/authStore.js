import { create } from 'zustand'
import authApi, { fetchSession, clearSession } from '../api/client'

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

const putStoredSession = (session) => {
  try {
    localStorage.setItem(AUTH_STORAGE_KEY, JSON.stringify(session))
  } catch {
    // Ignore storage write errors in restricted contexts
  }
}

const initialSession = getStoredSession()

const snapshotPatch = (snapshot) => ({
  session: snapshot,
  userId: snapshot.userId ?? null,
  role: snapshot.role ?? null,
  lang: snapshot.lang ?? null,
  revision: snapshot.revision ?? null,
  isAuthenticated: Boolean(snapshot.trusted),
  isHydrating: false,
  isLoading: false,
})

export const useAuthStore = create((set, get) => {
  return {
  // Tokens are a cache. Only GET /api/auth/session may set isAuthenticated.
  user: initialSession?.user ?? null,
  token: initialSession?.token ?? null,
  refreshToken: initialSession?.refreshToken ?? null,
  session: null,
  userId: null,
  role: null,
  lang: null,
  revision: null,
  isAuthenticated: false,
  isHydrating: true,
  isLoading: false,

  setAuth: async ({ token, refreshToken, user }) => {
    putStoredSession({ token, refreshToken, user })
    set({ token, refreshToken, user, isHydrating: false })

    const snapshot = await fetchSession({ force: true }).catch(() => null)
    if (!snapshot?.trusted) {
      clearSession({ emit: false })
      set({
        user: null,
        token: null,
        refreshToken: null,
        session: null,
        userId: null,
        role: null,
        lang: null,
        revision: null,
        isAuthenticated: false,
        isHydrating: false,
        isLoading: false,
      })
      return false
    }

    const nextUser = user
      ? { ...user, id: snapshot.userId ?? user.id, role: snapshot.role ?? user.role }
      : user

    // A login can replace a session row that belonged to another role on the
    // shared `.ithbat.cloud` carrier. fetchSession drops every cached claim when
    // the revision changes, so put the credentials issued by this login back
    // into the same cache; otherwise the next API call would have no bearer and
    // a refresh fallback that cannot succeed.
    putStoredSession({ ...(getStoredSession() || {}), token, refreshToken, user: nextUser })
    set({ user: nextUser })
    set(snapshotPatch(snapshot))
    return true
  },

  hydrateSession: async () => {
    const snapshot = await fetchSession().catch(() => null)
    if (!snapshot) {
      set({ isAuthenticated: false, isHydrating: false, session: null, revision: null })
      return null
    }
    set(snapshotPatch(snapshot))
    return snapshot
  },

  updateUser: (partialUser) => {
    set((state) => {
      const updatedUser = state.user ? { ...state.user, ...partialUser } : partialUser
      putStoredSession({
        ...(getStoredSession() || {}),
        token: state.token,
        refreshToken: state.refreshToken,
        user: updatedUser,
      })
      return { user: updatedUser }
    })
  },

  logout: async () => {
    const { refreshToken } = get()
    if (refreshToken) {
      try {
        await authApi.revokeToken(refreshToken)
      } catch {
        // Continue clearing credentials even if backend revocation call fails
      }
    }

    // The HttpOnly cv_sid row is the identity truth; revoke it even when the
    // refresh token is already gone so the next session read is anonymous.
    try {
      await authApi.revokeSession()
    } catch {
      // Continue clearing local claims even if the network call fails
    }

    clearSession({ emit: false })
    set({
      user: null,
      token: null,
      refreshToken: null,
      session: null,
      userId: null,
      role: null,
      lang: null,
      revision: null,
      isAuthenticated: false,
      isHydrating: false,
      isLoading: false,
    })
  },

  setLoading: (isLoading) => set({ isLoading }),
  }
})

// One authoritative event feeds the store; bootstrap and every re-query
// converge on the same server-signed snapshot.
if (typeof window !== 'undefined') {
  window.addEventListener('cv_session_verified', (event) => {
    if (event.detail) useAuthStore.setState(snapshotPatch(event.detail))
  })

  window.addEventListener('cv_session_untrusted', () => {
    useAuthStore.setState({
      isAuthenticated: false,
      isHydrating: true,
      session: null,
      userId: null,
      role: null,
      revision: null,
    })
  })

  window.addEventListener('cv_auth_logout', () => {
    useAuthStore.getState().logout()
  })

  window.addEventListener('cv_auth_refreshed', (event) => {
    const session = event.detail
    if (!session?.token) return
    putStoredSession(session)
    useAuthStore.setState({
      token: session.token,
      refreshToken: session.refreshToken ?? null,
      user: session.user ?? useAuthStore.getState().user,
    })
  })
}
