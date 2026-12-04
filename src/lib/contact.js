import { useSyncExternalStore } from 'react'
import shop from '../config/shop'

/**
 * Contact runtime: owner-editable channels from /api/Contact/public merged
 * over the shop.js fallback.
 *
 * - No saved row yet (hasRow === false, or fetch failed) → shop.js values.
 * - Saved row → values apply literally; empty strings hide their links.
 *
 * Node-safe (SSR smoke): the fallback snapshot works without window.
 */

let runtime = null
const listeners = new Set()

function notify() {
  listeners.forEach((fn) => {
    try {
      fn()
    } catch {
      /* a dead listener must never break contact rendering */
    }
  })
}

function subscribe(fn) {
  listeners.add(fn)
  return () => listeners.delete(fn)
}

/** Owner dashboard saved values (both .NET casings). */
export function setRuntimeContact(pub) {
  runtime = pub && typeof pub === 'object' ? pub : null
  cached = null
  notify()
}

const read = (camel, pascal) => {
  if (!runtime) return ''
  const value = runtime[camel] ?? runtime[pascal]
  return typeof value === 'string' ? value.trim() : ''
}

const hasRow = () => {
  if (!runtime) return false
  const flag = runtime.hasRow ?? runtime.HasRow
  return flag === true
}

/**
 * Cached snapshot: useSyncExternalStore requires a STABLE reference —
 * returning a fresh object every call causes an infinite re-render loop
 * that freezes the page. Invalidated only by setRuntimeContact.
 */
let cached = null
function snapshot() {
  if (!cached) cached = computeSnapshot()
  return cached
}

function computeSnapshot() {
  const fb = shop.contact
  const fbSocial = shop.social || {}
  if (!hasRow()) {
    return {
      whatsappDigits: fb.whatsapp.digits,
      whatsappDisplay: fb.whatsapp.display,
      phoneE164: fb.phones[0]?.e164 ?? '',
      phoneDisplay: fb.phones[0]?.display ?? '',
      email: fb.email,
      instagram: fbSocial.instagram || '',
      facebook: fbSocial.facebook || '',
      tiktok: fbSocial.tiktok || '',
      x: fbSocial.x || '',
      isFallback: true,
    }
  }
  return {
    whatsappDigits: read('whatsappDigits', 'WhatsappDigits'),
    whatsappDisplay: read('whatsappDisplay', 'WhatsappDisplay'),
    phoneE164: read('phoneE164', 'PhoneE164'),
    phoneDisplay: read('phoneDisplay', 'PhoneDisplay'),
    email: read('email', 'Email'),
    instagram: read('instagramUrl', 'InstagramUrl'),
    facebook: read('facebookUrl', 'FacebookUrl'),
    tiktok: read('tiktokUrl', 'TiktokUrl'),
    x: read('xUrl', 'XUrl'),
    isFallback: false,
  }
}

/** Plain snapshot for non-React modules (whatsapp.js, footer helpers). */
export function getContact() {
  return snapshot()
}

const serverSnapshot = () => snapshot()

/** Reactive contact for components that must hide when a field is emptied. */
export function useContact() {
  return useSyncExternalStore(subscribe, snapshot, serverSnapshot)
}

/** Social pages for the footer: only non-empty links, with icons resolved by key. */
export function socialLinks(contact) {
  const c = contact || snapshot()
  return [
    { key: 'instagram', href: c.instagram, label: 'Instagram' },
    { key: 'facebook', href: c.facebook, label: 'Facebook' },
    { key: 'tiktok', href: c.tiktok, label: 'TikTok' },
    { key: 'x', href: c.x, label: 'X' },
  ].filter((s) => s.href)
}
