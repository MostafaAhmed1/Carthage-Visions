import { fetchSession } from './client'

let started = false

/**
 * Every return path is resolved by re-querying the signed session row.
 * Navigation history, tab restore and inbound links are never treated as
 * evidence of identity.
 */
export function startSessionLifecycle() {
  if (started || typeof window === 'undefined') return
  started = true

  const verify = () => {
    fetchSession({ force: true }).catch(() => null)
  }

  window.addEventListener('pageshow', (event) => {
    if (event.persisted) verify()
  })
  document.addEventListener('visibilitychange', () => {
    if (!document.hidden) verify()
  })
  window.addEventListener('focus', verify)
  window.addEventListener('popstate', verify)
}
