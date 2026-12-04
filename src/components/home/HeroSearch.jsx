import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { useTranslation } from 'react-i18next'
import { ArrowIcon } from '../ui/Icons'
import { paths } from '../../lib/paths'

/** One-field storefront search: sends the visitor straight to the live catalogue. */
export default function HeroSearch() {
  const { t } = useTranslation()
  const navigate = useNavigate()
  const [term, setTerm] = useState('')

  const handleSubmit = (event) => {
    event.preventDefault()
    const query = term.trim()
    navigate(query ? `${paths.products}?q=${encodeURIComponent(query)}` : paths.products)
  }

  return (
    <form onSubmit={handleSubmit} role="search" className="flex w-full items-stretch gap-2">
      <label htmlFor="hero-store-search" className="sr-only">
        {t('storefront.search.label')}
      </label>
      <input
        id="hero-store-search"
        type="search"
        value={term}
        onChange={(event) => setTerm(event.target.value)}
        placeholder={t('storefront.search.placeholder')}
        autoComplete="off"
        className="min-w-0 flex-1 rounded-full border border-ivory/15 bg-ivory/[0.06] px-5 py-3 text-[0.875rem] text-ivory placeholder:text-ivory/40 outline-none transition focus:border-brass/60 focus:bg-ivory/[0.09] focus:ring-1 focus:ring-brass/40"
      />
      <button
        type="submit"
        className="inline-flex shrink-0 items-center justify-center gap-2 rounded-full bg-brass px-5 py-3 text-[0.8125rem] font-medium text-ink transition hover:bg-brass-soft focus:outline-none focus-visible:ring-2 focus-visible:ring-brass/60"
      >
        <span className="hidden sm:inline">{t('storefront.search.submit')}</span>
        <ArrowIcon className="h-4 w-4 rtl:-scale-x-100" />
      </button>
    </form>
  )
}
