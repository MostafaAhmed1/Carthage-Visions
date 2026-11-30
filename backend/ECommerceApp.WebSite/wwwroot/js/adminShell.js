// Read-only mirror of the signed shell state written in wwwroot/index.html.
// It never changes lang, dir or any signed value; the document writer owns them.
export function read() {
  const root = document.documentElement
  return {
    lang: root.lang === 'en' ? 'en' : 'ar',
    revision: root.dataset.cvSession || '',
  }
}
