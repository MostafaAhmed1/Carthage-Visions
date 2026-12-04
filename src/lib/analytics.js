/**
 * Analytics wrapper — GA4 + Meta Pixel ready.
 * No id configured? Events are logged to the console in development only,
 * so nothing breaks and no cookies are written.
 *
 * Runtime identifiers come from /api/Analytics/public (merged over the
 * shop.js fallback in App after cookie consent). Secrets never reach this
 * module: the CAPI token lives only on the server.
 */

import { getAttribution } from './attribution'

const state = { ready: false }

const getGtag = () => (typeof window !== 'undefined' ? window.gtag : undefined)
const getFbq = () => (typeof window !== 'undefined' ? window.fbq : undefined)

/** Inject gtag.js when an id exists. Called once from App. */
export function initAnalytics({ ga4Id, metaPixelId, googleAdsId } = {}) {
  if (typeof window === 'undefined' || state.ready) return
  state.ready = true

  const primaryId = ga4Id || googleAdsId
  if (primaryId) {
    const s = document.createElement('script')
    s.async = true
    s.src = `https://www.googletagmanager.com/gtag/js?id=${primaryId}`
    document.head.appendChild(s)
    window.dataLayer = window.dataLayer || []
    window.gtag = function gtag() {
      window.dataLayer.push(arguments)
    }
    window.gtag('js', new Date())
    if (ga4Id) window.gtag('config', ga4Id, { anonymize_ip: true })
    // Google Ads conversion ID shares the same tag; GA4 import covers
    // conversions in the linked Ads account — no extra snippet needed.
    if (googleAdsId && googleAdsId !== ga4Id) window.gtag('config', googleAdsId)
  }

  if (metaPixelId) {
    ;(function (f, b, e, v, n, t, s) {
      if (f.fbq) return
      n = f.fbq = function () {
        n.callMethod ? n.callMethod.apply(n, arguments) : n.queue.push(arguments)
      }
      if (!f._fbq) f._fbq = n
      n.push = n
      n.loaded = !0
      n.version = '2.0'
      n.queue = []
      t = b.createElement(e)
      t.async = !0
      t.src = v
      s = b.getElementsByTagName(e)[0]
      s.parentNode.insertBefore(t, s)
    })(window, document, 'script', 'https://connect.facebook.net/en_US/fbevents.js')
    window.fbq('init', metaPixelId)
    window.fbq('track', 'PageView')
  }
}

/** Reset the once-guard (tests only). */
export function resetAnalyticsForTests() {
  state.ready = false
}

/**
 * Track a conversion event.
 * Lead/contact events keep their historical names for GA4; the Meta map below
 * translates them to standard events. E-commerce events (view_item,
 * add_to_cart, begin_checkout, purchase) pass through to GA4 untouched and map
 * to Meta standard events. `eventID` is forwarded as Meta eventID so the
 * server-side CAPI Purchase (same order id) deduplicates with the Pixel one.
 *
 * @param {'call_click'|'whatsapp_click'|'quote_builder_open'|'quote_builder_submit'|'view_item'|'add_to_cart'|'begin_checkout'|'purchase'} name
 * @param {object} params  e.g. { page, source, context, value, currency, eventID }
 */
export function track(name, params = {}) {
  const { eventID, ...rest } = params
  // First-touch attribution (UTMs, click ids, fbp/fbc) rides on every event
  // so Meta and Google can match the journey. Callers always win conflicts.
  const payload = { ...getAttribution(), ...rest, timestamp: Date.now() }

  if (getGtag()) {
    getGtag()('event', name, eventID ? { ...payload, event_id: eventID } : payload)
  }
  if (getFbq()) {
    const map = {
      call_click: 'Contact',
      whatsapp_click: 'Contact',
      quote_builder_open: 'Lead',
      quote_builder_submit: 'Lead',
      view_item: 'ViewContent',
      add_to_cart: 'AddToCart',
      begin_checkout: 'InitiateCheckout',
      purchase: 'Purchase',
    }
    if (map[name]) {
      const metaParams = { content_name: name, ...rest }
      if (eventID) getFbq()('track', map[name], metaParams, { eventID })
      else getFbq()('track', map[name], metaParams)
    }
  }

  if (import.meta.env.DEV) {
    console.debug(`%c[analytics] ${name}`, 'color:#b08d57', params)
  }
}

/** Page views (called on route change). */
export function pageview(path, title, lang) {
  if (getGtag()) getGtag()('event', 'page_view', { page_path: path, page_title: title, language: lang })
  if (getFbq()) getFbq()('track', 'PageView')
}
