/**
 * First-touch attribution for Meta & Google tracking.
 * Captures once per session (utm_*, fbclid, gclid, ttclid, msclid), keeps the
 * Meta browser identifiers (_fbp cookie, _fbc built from fbclid when absent),
 * and merges everything into every track() payload + the server CAPI call.
 * No cookies are written by us — we only read what Meta/Google already set.
 */

const STORAGE_KEY = 'cv.attribution'
const PARAM_KEYS = ['utm_source', 'utm_medium', 'utm_campaign', 'utm_content', 'utm_term', 'fbclid', 'gclid', 'ttclid', 'msclkid']

function readCookie(name) {
  try {
    if (typeof document === 'undefined') return ''
    const hit = document.cookie.split('; ').find((row) => row.startsWith(`${name}=`))
    return hit ? decodeURIComponent(hit.split('=').slice(1).join('=')) : ''
  } catch {
    return ''
  }
}

function readStored() {
  try {
    if (typeof window === 'undefined' || !window.sessionStorage) return {}
    const raw = window.sessionStorage.getItem(STORAGE_KEY)
    return raw ? JSON.parse(raw) : {}
  } catch {
    return {}
  }
}

function writeStored(value) {
  try {
    if (typeof window !== 'undefined' && window.sessionStorage) {
      window.sessionStorage.setItem(STORAGE_KEY, JSON.stringify(value))
    }
  } catch {
    /* private mode — attribution simply stays first-touch in memory */
  }
}

let memory = null

/** Call once on app start. Keeps the FIRST touch; later visits don't overwrite. */
export function captureAttribution(search = '') {
  if (memory) return memory
  const stored = readStored()
  if (stored && stored.captured) {
    memory = stored
    return memory
  }
  const params = new URLSearchParams(search || (typeof window !== 'undefined' ? window.location.search : ''))
  const next = { captured: true }
  for (const key of PARAM_KEYS) {
    const value = (params.get(key) || '').trim()
    if (value) next[key] = value.slice(0, 256)
  }
  memory = next
  writeStored(next)
  return memory
}

/** fbp/fbc for Meta matching (browser cookie or fbclid-derived). */
function browserIds() {
  const fbp = readCookie('_fbp')
  let fbc = readCookie('_fbc')
  const touch = memory || readStored()
  if (!fbc && touch.fbclid) {
    fbc = `fb.1.${Date.now()}.${touch.fbclid}`
  }
  return { fbp: fbp || undefined, fbc: fbc || undefined }
}

/** Merged attribution for analytics payloads and order creation. */
export function getAttribution() {
  const touch = memory || readStored()
  const ids = browserIds()
  const out = {}
  for (const key of PARAM_KEYS) {
    if (touch[key]) out[key] = touch[key]
  }
  if (ids.fbp) out.fbp = ids.fbp
  if (ids.fbc) out.fbc = ids.fbc
  return out
}
