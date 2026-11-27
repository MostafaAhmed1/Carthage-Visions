const IMAGE_BASE_URL = import.meta.env.VITE_IMAGE_BASE_URL || ''

/**
 * Resolves an image path from backend into an absolute URL.
 * Handles both relative paths ('/uploads/...') and already-absolute ('http://' or 'https://') URLs.
 */
export function resolveImageUrl(path, fallback = '') {
  if (!path) return fallback

  if (typeof path !== 'string') return fallback

  if (path.startsWith('http://') || path.startsWith('https://') || path.startsWith('data:')) {
    return path
  }

  const cleanPath = path.startsWith('/') ? path : `/${path}`
  return `${IMAGE_BASE_URL}${cleanPath}`
}
