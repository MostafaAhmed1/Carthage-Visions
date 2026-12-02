import axios from 'axios'
import i18n from '../i18n'
import { toast } from '../stores/toastStore'

const BASE_URL = import.meta.env.VITE_API_BASE_URL || '/api'
const SESSION_ROUTE = '/Auth/session'
const SESSION_CACHE_KEY = 'cv_auth_session'
const CURRENT_REQUEST_ID_KEY = '__cvRequestId'

const client = axios.create({
  baseURL: BASE_URL,
  timeout: 15000,
  withCredentials: true,
  headers: {
    Accept: 'application/json',
    'Content-Type': 'application/json',
  },
})

/** Error object that keeps the HTTP status so callers can react to 401/429/409. */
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

/** One id per logical request, propagated to /api/auth/events in phase B. */
export function newRequestId() {
  if (globalThis.crypto?.randomUUID) return globalThis.crypto.randomUUID()
  return `${Date.now()}-${Math.random().toString(36).slice(2)}`
}

let isRefreshing = false
let failedQueue = []
let sessionSnapshot = null
let sessionInflight = null
let lastSessionRequestId = ''

const processQueue = (error, token = null) => {
  failedQueue.forEach((prom) => {
    if (error) prom.reject(error)
    else prom.resolve(token)
  })
  failedQueue = []
}

/** Secondary cache. Tokens live here for API calls; identity does not. */
const readSession = () => {
  try {
    const raw = localStorage.getItem(SESSION_CACHE_KEY)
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
    localStorage.setItem(SESSION_CACHE_KEY, JSON.stringify(session))
  } catch {
    // Storage may be unavailable in private mode; in-memory state still works.
  }
}

const removeSession = () => {
  try {
    localStorage.removeItem(SESSION_CACHE_KEY)
  } catch {
    // ignore
  }
}

const localized = (key, fallback) => {
  try {
    return i18n.t(key) || fallback
  } catch {
    return fallback
  }
}

/** Last server-signed snapshot; null until /api/auth/session answers. */
export const getSessionSnapshot = () => sessionSnapshot

/** Raw axios read: never enters the refresh interceptor, never sends a bearer. */
const requestSession = async ({ skipIfMatch = false } = {}) => {
  const requestId = newRequestId()
  lastSessionRequestId = requestId
  const headers = { 'X-Request-Id': requestId }
  if (!skipIfMatch) {
    const cached = readSession()
    if (cached?.revision) headers['If-Match'] = `"${cached.revision}"`
  }

  const options = { headers, withCredentials: true }
  let response
  try {
    response = await axios.get(`${BASE_URL}${SESSION_ROUTE}`, options)
  } catch (error) {
    const status = error.response?.status
    if (status === 401 || status === 404) {
      // The anonymous payload still carries the lang chosen from the request.
      const snapshot = error.response?.data?.data ?? error.response?.data ?? {}
      return {
        snapshot,
        revision: '',
        requestId: responseHeaderId(error.response, requestId),
        anonymous: true,
      }
    }
    throw error
  }

  const snapshot = response.data?.data ?? response.data
  const etag = String(response.headers?.etag ?? '').replace(/^W\//, '').replace(/"/g, '')
  return {
    snapshot,
    revision: etag || snapshot?.revision || '',
    requestId: responseHeaderId(response, requestId),
    anonymous: Boolean(snapshot?.anonymous),
  }
}

const responseHeaderId = (response, fallback) =>
  String(response?.headers?.['x-request-id'] ?? response?.headers?.['X-Request-Id'] ?? fallback)

/**
 * The only way identity enters the client. A stale If-Match produces 409;
 * the stale cache is dropped and the authoritative row is read again.
 */
export async function fetchSession({ force = false } = {}) {
  if (!force && sessionSnapshot) return sessionSnapshot
  if (sessionInflight) return sessionInflight

  sessionInflight = (async () => {
    try {
      let result
      try {
        result = await requestSession()
      } catch (error) {
        if (error.response?.status !== 409) throw error
        removeSession()
        result = await requestSession({ skipIfMatch: true })
      }

      if (!result.snapshot) {
        throw new ApiError(localized('auth.sessionExpired', 'Session unavailable'), 401, null, null)
      }

      const previous = sessionSnapshot
      const revisionChanged =
        Boolean(previous?.revision) &&
        previous.revision !== result.revision

      if (revisionChanged) {
        // Drop the stale frame's trust before any new UI is painted.
        clearSession({ emit: false })
        if (typeof window !== 'undefined') {
          window.dispatchEvent(
            new window.CustomEvent('cv_session_untrusted', {
              detail: { previous, nextRevision: result.revision },
            })
          )
        }
      }

      const trusted = Boolean(!result.anonymous && result.revision && result.snapshot.userId)
      const snapshot = {
        ...result.snapshot,
        revision: result.revision || '',
        requestId: result.requestId || lastSessionRequestId,
        trusted,
        anonymous: !trusted,
      }
      sessionSnapshot = snapshot
      if (trusted) writeSession({ ...(readSession() || {}), ...snapshot })
      else removeSession()

      if (typeof window !== 'undefined') {
        window.dispatchEvent(new window.CustomEvent('cv_session_verified', { detail: snapshot }))
      }
      return snapshot
    } finally {
      sessionInflight = null
    }
  })()

  return sessionInflight
}

/** Drop every local claim; no cache value is ever shown as live identity. */
export function clearSession({ emit = true } = {}) {
  sessionSnapshot = null
  removeSession()
  if (emit && typeof window !== 'undefined') {
    window.dispatchEvent(new window.CustomEvent('cv_auth_logout'))
  }
}

/** Language is a signed session property, never a local UI decision. */
export async function setSessionLanguage(lang) {
  const postLanguage = (revision) => {
    const requestId = newRequestId()
    const headers = {
      'Content-Type': 'application/json',
      'X-Request-Id': requestId,
    }
    if (revision) headers['If-Match'] = `"${revision}"`
    return axios
      .post(`${BASE_URL}${SESSION_ROUTE}/lang`, { lang }, { headers, withCredentials: true })
      .then((response) => ({ response, requestId }))
  }

  const current = getSessionSnapshot()
  const revision = current?.revision || readSession()?.revision || ''

  let result
  try {
    result = await postLanguage(revision)
  } catch (error) {
    if (error.response?.status !== 409) throw error
    // Stale revision: re-read the authoritative row, then retry once with the
    // revision the server just signed instead of dropping the click.
    const refreshed = await fetchSession({ force: true })
    if (!refreshed?.revision) throw error
    result = await postLanguage(refreshed.revision)
  }

  const { response, requestId } = result

  const snapshot = response.data?.data ?? response.data
  const etag = String(response.headers?.etag ?? '').replace(/^W\//, '').replace(/"/g, '')
  const verified = {
    ...snapshot,
    revision: etag || snapshot?.revision || '',
    requestId: responseHeaderId(response, requestId),
    trusted: Boolean(snapshot?.userId),
    anonymous: !snapshot?.userId,
  }
  sessionSnapshot = verified
  if (verified.trusted) writeSession({ ...(readSession() || {}), ...verified })
  if (typeof window !== 'undefined') {
    window.dispatchEvent(new window.CustomEvent('cv_session_verified', { detail: verified }))
  }
  return verified
}

/** Diagnostic read correlated to the X-Request-Id sent on the session call. */
export async function fetchTrustEvent(requestId) {
  if (!requestId) return null
  try {
    const response = await axios.get(`${BASE_URL}/Auth/events`, {
      params: { requestId },
      withCredentials: true,
    })
    return response.data?.data ?? response.data
  } catch {
    return null
  }
}

// Attach a request id and the cached bearer (never an identity decision).
client.interceptors.request.use(
  (config) => {
    if (!config.headers['X-Request-Id']) {
      config.headers['X-Request-Id'] = newRequestId()
    }
    config[CURRENT_REQUEST_ID_KEY] = config.headers['X-Request-Id']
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
          headers: { 'Content-Type': 'application/json', 'X-Request-Id': newRequestId() },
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
        clearSession()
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
