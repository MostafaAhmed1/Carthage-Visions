import shop from '../config/shop'
import { getContact } from './contact'
import { NUMBERING_SYSTEM } from './format'

const digitsOf = (value) => String(value || '').replace(/[^\d]/g, '')

/** Owner-editable channels; shop.js applies until the first dashboard save. */
export const hasWhatsApp = () => digitsOf(getContact().whatsappDigits).length >= 7
export const hasPhone = () => String(getContact().phoneE164 || '').replace(/\s+/g, '').length >= 8

/** Money in a WhatsApp message is display-only; all real totals stay server-side. */
const money = (value, lang) => {
  if (value === null || value === undefined || value === '' || Number.isNaN(Number(value))) return ''
  const formatted = new Intl.NumberFormat(lang === 'ar' ? 'ar-OM' : 'en-OM', {
    numberingSystem: NUMBERING_SYSTEM,
    maximumFractionDigits: 3,
  }).format(Number(value))
  return lang === 'ar' ? `${formatted} ر.ع.` : `${formatted} OMR`
}

/** Product inquiry: model, live price, category and canonical URL. */
export function productInquiryText({ name, price, url, category } = {}, lang = 'ar') {
  const parts = []
  if (lang === 'ar') {
    if (name) parts.push(`• الطراز: ${name}`)
    if (price) parts.push(`• السعر: ${money(price, lang)}`)
    if (category) parts.push(`• التصنيف: ${category}`)
    if (url) parts.push(`• الرابط: ${url}`)
    return parts.length ? `أرغب باستشارة مهندس حول هذا المنتج:\n${parts.join('\n')}` : ''
  }

  if (name) parts.push(`• Model: ${name}`)
  if (price) parts.push(`• Price: ${money(price, lang)}`)
  if (category) parts.push(`• Category: ${category}`)
  if (url) parts.push(`• Link: ${url}`)
  return parts.length ? `I'd like an engineer's advice on this product:\n${parts.join('\n')}` : ''
}

const cartTotalAr = (total) => {
  const value = money(total, 'ar')
  return value ? `الإجمالي التقريبي: ${value}` : ''
}

const cartTotalEn = (total) => {
  const value = money(total, 'en')
  return value ? `Approximate total: ${value}` : ''
}

/** Cart review: exact live-priced items with quantities, never stored placeholders. */
export function cartInquiryText({ items = [], total } = {}, lang = 'ar') {
  const lines = (items || []).map((item) => {
    const name = item?.name || ''
    const quantity = Number(item?.quantity) || 0
    const price = money(item?.price, lang)
    if (lang === 'ar') {
      const line = `• ${name} (عدد ${quantity})`
      return price ? `${line} — ${price}` : line
    }
    const line = `• ${name} (x${quantity})`
    return price ? `${line} — ${price}` : line
  })

  const totalLine = lang === 'ar' ? cartTotalAr(total) : cartTotalEn(total)
  const question = lang === 'ar' ? 'هل هذه التشكيلة مناسبة؟' : 'Is this setup suitable?'
  const intro = lang === 'ar'
    ? 'أرغب باستشارة فنية حول محتويات سلتي:'
    : "I'd like technical advice about my cart:"

  return [intro, ...lines, totalLine, question].filter(Boolean).join('\n')
}

/**
 * The single WhatsApp entry point for the whole site.
 * Produces https://wa.me/<digits>?text=<encoded, localised message>
 *
 * @param {object}  options
 * @param {string}  [options.context] Localised context (product, service, page…).
 * @param {'ar'|'en'} [options.lang]  Visitor's language.
 * @param {string}  [options.page]    Localised page/placement reference.
 * @param {string}  [options.rawText] Full message body (quote builder / product page).
 * @param {object}  [options.product] { name, price, url, category } for a product inquiry.
 * @param {object}  [options.cart]    { items: [{ name, quantity, price }], total } for a cart inquiry.
 * @returns {string} URL
 */
export function buildWhatsAppLink({ context, lang = 'ar', page, rawText, product, cart } = {}) {
  const number = digitsOf(getContact().whatsappDigits)
  const brand = shop.brand.name[lang] ?? shop.brand.name.ar

  // rawText wins for hand-built messages; otherwise structured payloads win;
  // the plain context fallback keeps every older call site working.
  const body =
    rawText ||
    (product && productInquiryText(product, lang)) ||
    (cart && cartInquiryText(cart, lang)) ||
    (context
      ? lang === 'ar'
        ? `أرغب بمعرفة المزيد عن: ${context}`
        : `I'd like to know more about: ${context}`
      : lang === 'ar'
        ? 'أرغب بمعرفة المزيد عن أنظمة الكاميرات.'
        : "I'd like to know more about your camera systems.")

  const lines =
    lang === 'ar'
      ? [`السلام عليكم ${brand} 🌿`, body, page ? `— وصلت إليكم من ${page}` : null, 'شكراً لكم.']
      : [`Hello ${brand} 🌿`, body, page ? `— I came from ${page}` : null, 'Thank you.']

  const text = lines.filter(Boolean).join('\n')
  return `https://wa.me/${number}?text=${encodeURIComponent(text)}`
}

/** tel: href for a given or default phone entry. */
export function buildTelLink(phone) {
  const fallback = getContact().phoneE164 || shop.contact.phones[0]?.e164 || ''
  const raw = phone ?? fallback
  return `tel:${String(raw).replace(/\s+/g, '')}`
}

/** Human-friendly number for the currently visible phone. */
export function displayPhone(phone) {
  if (phone) return phone
  const runtime = getContact().phoneDisplay
  return runtime || shop.contact.phones[0]?.display || ''
}

/** Digits-only number for copying to the clipboard. */
export function plainPhone(phone) {
  const raw = phone ?? getContact().phoneE164 ?? shop.contact.phones[0]?.e164 ?? ''
  return String(raw).replace(/\s+/g, '')
}

/**
 * Open a WhatsApp link safely. Uses a new tab on desktop; same tab on mobile is
 * friendlier because the OS hands off to the app.
 */
export function openWhatsApp(url) {
  const isMobile = /android|iphone|ipad|ipod|mobile/i.test(navigator.userAgent)
  if (isMobile) window.location.href = url
  else window.open(url, '_blank', 'noopener,noreferrer')
}
