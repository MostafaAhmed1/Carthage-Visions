import { useEffect, useState } from 'react'
import { useTranslation } from 'react-i18next'

export default function ProductSearch({ value = '', onChange }) {
  const { t } = useTranslation()
  const [searchTerm, setSearchTerm] = useState(value)

  useEffect(() => {
    setSearchTerm(value)
  }, [value])

  useEffect(() => {
    const handler = setTimeout(() => {
      if (searchTerm !== value) {
        onChange(searchTerm)
      }
    }, 400)

    return () => clearTimeout(handler)
  }, [searchTerm, value, onChange])

  return (
    <div className="relative w-full max-w-md">
      <div className="pointer-events-none absolute inset-y-0 start-0 flex items-center ps-3.5 text-ink/40">
        <svg className="h-4 w-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
          <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z" />
        </svg>
      </div>

      <input
        type="search"
        value={searchTerm}
        onChange={(e) => setSearchTerm(e.target.value)}
        placeholder={t('catalog.searchPlaceholder')}
        className="w-full rounded-full border border-ink/15 bg-white/70 py-2 pe-10 ps-10 text-xs text-ink outline-none transition focus:border-brass focus:bg-white focus:ring-1 focus:ring-brass"
      />

      {searchTerm && (
        <button
          type="button"
          onClick={() => {
            setSearchTerm('')
            onChange('')
          }}
          className="absolute inset-y-0 end-0 flex items-center pe-3 text-ink/40 hover:text-ink focus:outline-none"
          aria-label={t('a11y.clearSearch')}
        >
          <svg className="h-4 w-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M6 18L18 6M6 6l12 12" />
          </svg>
        </button>
      )}
    </div>
  )
}
