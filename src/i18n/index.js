import i18n from 'i18next'
import { initReactI18next } from 'react-i18next'
import en from './locales/en'
import ar from './locales/ar'
import shop from '../config/shop'

export const SUPPORTED = ['ar', 'en']
export const DEFAULT_LANG = 'ar'

i18n
  .use(initReactI18next)
  .init({
    resources: {
      en: { translation: en },
      ar: { translation: ar },
    },
    fallbackLng: DEFAULT_LANG,
    supportedLngs: SUPPORTED,
    // Arabic is the brand's first language. The server-signed session row is
    // the only input that may change direction after the first paint.
    lng: DEFAULT_LANG,
    interpolation: { escapeValue: false },
    returnNull: false,
  })

/**
 * The single writer of <html lang/dir> in the storefront. It is called only
 * after GET /api/auth/session answers (or its anonymous 401 answer arrives).
 */
export function applySessionLanguage(snapshot) {
  const requested = snapshot?.lang
  const next = SUPPORTED.includes(requested) ? requested : DEFAULT_LANG
  const dir = next === 'ar' ? 'rtl' : 'ltr'
  const root = document.documentElement

  root.lang = next
  root.dir = dir
  root.dataset.lang = next
  root.dataset.trust = snapshot?.trusted === false ? 'unverified' : 'verified'
  // Signed values live in the same frame that writes dir. Receipts derive
  // from them; a DOM edit that removes them drops every derived state.
  root.dataset.cvSession = snapshot?.revision || ''
  root.dataset.cvUser = snapshot?.userId || ''
  root.dataset.cvRole = snapshot?.role || ''
  document.body?.setAttribute('dir', dir)

  if (i18n.language !== next) i18n.changeLanguage(next)
  return next
}

export function brandName(lang) {
  return shop.brand.name[lang] ?? shop.brand.name.ar
}

export default i18n
