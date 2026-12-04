import { localizeDigits, NUMBERING_SYSTEM } from '../lib/format.js'

const DEFAULT_CURRENCY = import.meta.env.VITE_CURRENCY || 'OMR'

/**
 * Format monetary amount according to currency and language.
 * E.g., formatPrice(250, 'ar') -> "250 ر.ع." or formatted with localizeDigits if arabic-indic is set.
 */
export function formatPrice(amount, lang = 'ar', currency = DEFAULT_CURRENCY) {
  if (amount === null || amount === undefined || isNaN(amount)) {
    return lang === 'ar' ? 'السعر عند الطلب' : 'Price on request'
  }

  const numeric = Number(amount)
  const formattedNumber = new Intl.NumberFormat(lang === 'ar' ? 'ar-OM' : 'en-OM', {
    numberingSystem: NUMBERING_SYSTEM,
    minimumFractionDigits: 0,
    maximumFractionDigits: 3,
  }).format(numeric)

  const localizedNum = localizeDigits(formattedNumber, lang)

  if (currency === 'OMR') {
    return lang === 'ar' ? `${localizedNum} ر.ع.` : `${localizedNum} OMR`
  }

  if (currency === 'EGP') {
    return lang === 'ar' ? `${localizedNum} ج.م.` : `${localizedNum} EGP`
  }

  return `${localizedNum} ${currency}`
}
