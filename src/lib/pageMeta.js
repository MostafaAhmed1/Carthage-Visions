/**
 * Lets a page announce the title it is about to render. The route tracker
 * listens for this instead of reading document.title, because
 * AnimatePresence mounts the new page only after the old one has exited.
 */
export const PAGE_META_EVENT = 'cv_page_meta'

export function announcePageMeta(detail) {
  if (typeof window === 'undefined' || !detail?.title) return
  window.dispatchEvent(new window.CustomEvent(PAGE_META_EVENT, { detail }))
}
