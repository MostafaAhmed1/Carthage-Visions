/**
 * Shared validation helpers matching backend contracts.
 */

// RFC 5322 compliant regex approximation for general email validation
const EMAIL_REGEX = /^[a-zA-Z0-9.!#$%&'*+/=?^_`{|}~-]+@[a-zA-Z0-9-]+(?:\.[a-zA-Z0-9-]+)*$/

// Backend password pattern: at least 6 chars, 1 uppercase, 1 lowercase, 1 digit, 1 non-alphanumeric
// Matches ^(?=.*[a-z])(?=.*[A-Z])(?=.*[^\w\d\s])(?=.*[\d]).{6,}$
const PASSWORD_REGEX = /^(?=.*[a-z])(?=.*[A-Z])(?=.*[^\w\d\s])(?=.*[\d]).{6,}$/

// General international/local phone number: allows optional +, digits, spaces, hyphens, min 7 digits
const PHONE_REGEX = /^\+?[0-9\s-]{7,20}$/

export function isValidEmail(email) {
  if (!email || typeof email !== 'string') return false
  return EMAIL_REGEX.test(email.trim())
}

export function isValidPassword(password) {
  if (!password || typeof password !== 'string') return false
  return PASSWORD_REGEX.test(password)
}

export function isValidPhone(phone) {
  if (!phone || typeof phone !== 'string') return false
  return PHONE_REGEX.test(phone.trim())
}

export function isRequired(value) {
  if (value === null || value === undefined) return false
  if (typeof value === 'string') return value.trim().length > 0
  if (Array.isArray(value)) return value.length > 0
  return true
}
