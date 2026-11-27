/**
 * Pure utility converting product or category names to URL-safe cosmetic strings.
 * Preserves alphanumeric Arabic and Latin characters while replacing whitespace and special characters with hyphens.
 */
export function slugify(text) {
  if (!text || typeof text !== 'string') return ''

  return text
    .toString()
    .trim()
    .toLowerCase()
    // Replace spaces, underscores and punctuation with hyphens, but preserve Arabic and Latin letters and digits
    .replace(/[^\p{L}\p{N}]+/gu, '-')
    // Strip leading and trailing hyphens
    .replace(/^-+|-+$/g, '')
}
