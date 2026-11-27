import axios from 'axios'
import i18n from '../i18n'
import { toast } from '../stores/toastStore'

const BASE_URL = import.meta.env.VITE_API_BASE_URL || '/api'

const client = axios.create({
  baseURL: BASE_URL,
  timeout: 15000,
  headers: {
    Accept: 'application/json',
    'Content-Type': 'application/json',
  },
})

/** Error object that keeps the HTTP status so callers can react to 401/429. */
export class ApiError extends Error {
  constructor(message, status, data, response) {
    super(message)
    this.name = 'ApiError'
    this.status = status
    this.data = data
    this.response = response
  }
}

/** Fresh key for each money-moving attempt; prevents double orders/payments. */
export function newIdempotencyKey() {
  if (globalThis.crypto?.randomUUID) return globalThis.crypto.randomUUID()
  return `${Date.now()}-${Math.random().toString(36).slice(2)}`
}

let isRefreshing = false
let failedQueue = []

const processQueue = (error, token = null) => {
  failedQueue.forEach((prom) => {
    if (error) prom.reject(error)
    else prom.resolve(token)
  })
  failedQueue = []
}

const readSession = () => {
  try {
    const raw = localStorage.getItem('cv_auth_session')
    if (!raw) return null
    const session = JSON.parse(raw)
    if (session?.state) return { ...session.state, ...session }
    return session
  } catch {
    return null
  }
}

const writeSession = (session) => {
  try {
    localStorage.setItem('cv_auth_session', JSON.stringify(session))
  } catch {
    // Storage may be unavailable in private mode; in-memory state still works.
  }
}

const localized = (key, fallback) => {
  try {
    return i18n.t(key) || fallback
  } catch {
    return fallback
  }
}

// Attach JWT access token
client.interceptors.request.use(
  (config) => {
    const session = readSession()
    if (session?.token && !config.headers.Authorization) {
      config.headers.Authorization = `Bearer ${session.token}`
    }
    if (config.idempotencyKey) {
      config.headers['Idempotency-Key'] = config.idempotencyKey
      delete config.idempotencyKey
    }
    return config
  },
  (error) => Promise.reject(error)
)

// Unwrap standard backend Result<T> payloads while preserving HTTP errors.
client.interceptors.response.use(
  (response) => {
    const data = response.data
    if (data && typeof data === 'object' && 'success' in data) {
      if (data.success === true) return data.data !== undefined ? data.data : data
      return Promise.reject(
        new ApiError(data.message || localized('auth.requestFailed', 'Request failed'), 200, data, response)
      )
    }
    return data
  },
  async (error) => {
    const originalRequest = error.config

    if (!error.response) {
      const message = localized('auth.networkError', 'Network connection error')
      toast.error(message)
      return Promise.reject(new ApiError(message, 0, null, error.response))
    }

    const { status, data } = error.response
    const backendMessage = data?.message || data?.title
    const message = status === 429 ? localized('auth.rateLimitWarning', backendMessage) : backendMessage

    // Refresh token endpoint takes a raw JSON string body, not an object.
    if (
      status === 401 &&
      !originalRequest._retry &&
      !String(originalRequest.url || '').toLowerCase().includes('auth/')
    ) {
      if (isRefreshing) {
        return new Promise((resolve, reject) => failedQueue.push({ resolve, reject }))
          .then((token) => {
            originalRequest.headers.Authorization = `Bearer ${token}`
            return client(originalRequest)
          })
          .catch((err) => Promise.reject(err))
      }

      originalRequest._retry = true
      isRefreshing = true

      try {
        const session = readSession()
        const refreshToken = session?.refreshToken
        if (!refreshToken) throw new Error('No refresh token')

        const refreshResponse = await axios.post(`${BASE_URL}/Auth/refresh-token`, refreshToken, {
          headers: { 'Content-Type': 'application/json' },
        })
        const refreshed = refreshResponse.data?.data ?? refreshResponse.data
        const newToken = refreshed?.token
        if (!newToken) throw new Error('Invalid refresh response')

        const nextSession = {
          ...session,
          token: newToken,
          refreshToken: refreshed.refreshToken || refreshToken,
          user: refreshed.user || session?.user,
        }
        writeSession(nextSession)
        if (typeof window !== 'undefined') {
          window.dispatchEvent(new window.CustomEvent('cv_auth_refreshed', { detail: nextSession }))
        }
        processQueue(null, newToken)
        originalRequest.headers.Authorization = `Bearer ${newToken}`
        return client(originalRequest)
      } catch (refreshError) {
        processQueue(refreshError, null)
        try {
          localStorage.removeItem('cv_auth_session')
        } catch {
          // ignore
        }
        if (typeof window !== 'undefined') {
          window.dispatchEvent(new window.CustomEvent('cv_auth_logout'))
        }
        const expired = localized('auth.sessionExpired', backendMessage || message)
        return Promise.reject(new ApiError(expired, 401, data, error.response))
      } finally {
        isRefreshing = false
      }
    }

    const finalMessage =
      message ||
      localized(
        status === 403 ? 'auth.forbidden' : status >= 500 ? 'auth.serverError' : 'auth.requestFailed',
        error.message
      )

    if (!originalRequest?.silentError) toast.error(finalMessage)
    return Promise.reject(new ApiError(finalMessage, status, data, error.response))
  }
)

export default client
