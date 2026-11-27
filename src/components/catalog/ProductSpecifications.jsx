import { useTranslation } from 'react-i18next'

export default function ProductSpecifications({ specifications = [] }) {
  const { t, i18n } = useTranslation()
  const lang = i18n.language === 'en' ? 'en' : 'ar'

  if (!specifications || specifications.length === 0) return null

  return (
    <div className="mt-8 border-t border-ink/10 pt-6">
      <h3 className="font-serif text-base font-medium text-ink">
        {t('catalog.product.specificationsTitle')}
      </h3>

      <div className="mt-4 overflow-hidden rounded-xl border border-ink/10 bg-ivory/60">
        <dl className="divide-y divide-ink/5">
          {specifications.map((spec, index) => {
            const localize = (field) =>
              lang === 'en'
                ? spec[`${field}En`] || spec[field] || ''
                : spec[`${field}Ar`] || spec[field] || ''
            const value = localize('value')
            const unit = localize('unit')
            const showUnit = unit && !value.trimEnd().toLowerCase().endsWith(unit.toLowerCase())
            return (
              <div
                key={index}
                className="grid grid-cols-3 px-4 py-3 text-xs sm:grid-cols-4 sm:px-6"
              >
                <dt className="font-medium text-ink/70">{localize('name')}</dt>
                <dd className="col-span-2 text-ink/90 sm:col-span-3">
                  {value}{' '}
                  {showUnit ? <span className="text-ink/60">{unit}</span> : ''}
                </dd>
              </div>
            )
          })}
        </dl>
      </div>
    </div>
  )
}
