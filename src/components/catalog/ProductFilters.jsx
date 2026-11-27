import { useTranslation } from 'react-i18next'
import { useCategoriesQuery } from '../../hooks/useCategoriesQuery'
import { localizedName } from '../../utils/localized'

export default function ProductFilters({
  filters,
  onChange,
  onReset,
  totalResults = 0,
  isMobileDrawer = false,
  onClose,
}) {
  const { t, i18n } = useTranslation()
  const lang = i18n.language === 'en' ? 'en' : 'ar'
  const { data: categories = [] } = useCategoriesQuery()

  const selectedCats = filters.categoryIds
    ? Array.isArray(filters.categoryIds)
      ? filters.categoryIds
      : filters.categoryIds.split(',')
    : []

  const handleCategoryToggle = (id) => {
    const updated = selectedCats.includes(id)
      ? selectedCats.filter((c) => c !== id)
      : [...selectedCats, id]
    onChange({ ...filters, categoryIds: updated, pageIndex: 1 })
  }

  const handlePriceChange = (field, val) => {
    onChange({
      ...filters,
      [field]: val ? Number(val) : undefined,
      pageIndex: 1,
    })
  }

  const handleToggle = (field) => {
    onChange({
      ...filters,
      [field]: !filters[field],
      pageIndex: 1,
    })
  }

  const content = (
    <div className="space-y-6">
      {/* Categories Multi-Select */}
      <div>
        <h4 className="text-xs font-semibold uppercase tracking-wider text-ink/80">
          {t('catalog.filterCategory')}
        </h4>
        <div className="mt-3 max-h-56 space-y-2 overflow-y-auto pe-1">
          {categories
            .filter((cat) => Boolean(cat.id))
            .map((cat) => {
            const catId = cat.id
            const catName = localizedName(cat, lang)
            const isChecked = selectedCats.includes(catId)

            return (
              <label
                key={catId}
                className="flex cursor-pointer items-center justify-between text-xs text-ink/75 hover:text-ink"
              >
                <span className="flex items-center gap-2">
                  <input
                    type="checkbox"
                    checked={isChecked}
                    onChange={() => handleCategoryToggle(catId)}
                    className="h-3.5 w-3.5 rounded border-ink/20 text-brass focus:ring-brass"
                  />
                  <span>{catName}</span>
                </span>
                {cat.productCount !== undefined && (
                  <span className="text-[10px] text-ink/40">({cat.productCount})</span>
                )}
              </label>
            )
          })}
        </div>
      </div>

      {/* Price Range */}
      <div className="border-t border-ink/10 pt-5">
        <h4 className="text-xs font-semibold uppercase tracking-wider text-ink/80">
          {t('catalog.filterPrice')}
        </h4>
        <div className="mt-3 grid grid-cols-2 gap-2">
          <div>
            <label className="text-[10px] text-ink/60">{t('catalog.minPrice')}</label>
            <input
              type="number"
              min="0"
              placeholder="0"
              value={filters.minPrice ?? ''}
              onChange={(e) => handlePriceChange('minPrice', e.target.value)}
              className="mt-1 w-full rounded-lg border border-ink/15 bg-white/70 px-2.5 py-1.5 text-xs text-ink outline-none focus:border-brass"
            />
          </div>
          <div>
            <label className="text-[10px] text-ink/60">{t('catalog.maxPrice')}</label>
            <input
              type="number"
              min="0"
              placeholder="500"
              value={filters.maxPrice ?? ''}
              onChange={(e) => handlePriceChange('maxPrice', e.target.value)}
              className="mt-1 w-full rounded-lg border border-ink/15 bg-white/70 px-2.5 py-1.5 text-xs text-ink outline-none focus:border-brass"
            />
          </div>
        </div>
      </div>

      {/* Stock & Discount Toggles */}
      <div className="space-y-3 border-t border-ink/10 pt-5">
        <label className="flex cursor-pointer items-center justify-between text-xs text-ink/80">
          <span>{t('catalog.inStockOnly')}</span>
          <input
            type="checkbox"
            checked={Boolean(filters.inStock)}
            onChange={() => handleToggle('inStock')}
            className="h-4 w-4 rounded border-ink/20 text-brass focus:ring-brass"
          />
        </label>

        <label className="flex cursor-pointer items-center justify-between text-xs text-ink/80">
          <span>{t('catalog.onSaleOnly')}</span>
          <input
            type="checkbox"
            checked={Boolean(filters.hasDiscount)}
            onChange={() => handleToggle('hasDiscount')}
            className="h-4 w-4 rounded border-ink/20 text-brass focus:ring-brass"
          />
        </label>
      </div>

      {/* Clear Filters */}
      <div className="border-t border-ink/10 pt-4">
        <button
          type="button"
          onClick={onReset}
          className="w-full text-center text-xs font-medium text-terracotta transition hover:underline"
        >
          {t('catalog.clearFilters')}
        </button>
      </div>
    </div>
  )

  if (isMobileDrawer) {
    return (
      <div className="fixed inset-0 z-50 flex flex-col justify-end bg-black/40 backdrop-blur-sm">
        <div className="max-h-[85vh] w-full overflow-y-auto rounded-t-2xl border-t border-ink/10 bg-ivory p-6 shadow-2xl">
          <div className="flex items-center justify-between border-b border-ink/10 pb-4">
            <h3 className="font-serif text-lg font-medium text-ink">
              {t('catalog.filterTitle')}
            </h3>
            <button
              type="button"
              onClick={onClose}
              className="p-1 text-ink/40 hover:text-ink focus:outline-none"
            >
              <svg className="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M6 18L18 6M6 6l12 12" />
              </svg>
            </button>
          </div>

          <div className="py-4">{content}</div>

          <div className="sticky bottom-0 border-t border-ink/10 bg-ivory pt-3">
            <button
              type="button"
              onClick={onClose}
              className="w-full rounded-lg bg-ink py-3 text-center text-xs font-medium text-ivory"
            >
              {t('catalog.showResults', { count: totalResults })}
            </button>
          </div>
        </div>
      </div>
    )
  }

  return (
    <aside className="w-64 shrink-0 rounded-2xl border border-ink/10 bg-ivory/80 p-5 shadow-sm backdrop-blur-md">
      <div className="flex items-center justify-between border-b border-ink/10 pb-3">
        <h3 className="font-serif text-sm font-medium text-ink">{t('catalog.filterTitle')}</h3>
        <span className="text-[11px] text-ink/50">{totalResults} {t('nav.products')}</span>
      </div>
      <div className="pt-4">{content}</div>
    </aside>
  )
}
