import { Link } from 'react-router-dom'
import { useTranslation } from 'react-i18next'
import ApiImage from '../ui/ApiImage'
import { formatPrice } from '../../utils/currency'
import { localizedName, productHref } from '../../utils/localized'
import { paths } from '../../lib/paths'

export default function OrderReviewSummary({
  items,
  subtotal,
  discountCode,
  onDiscountChange,
  agreedToTerms,
  onAgreedToTermsChange,
}) {
  const { t, i18n } = useTranslation()
  const lang = i18n.language === 'en' ? 'en' : 'ar'

  return (
    <section className="rounded-card border border-ink/10 bg-ivory p-6">
      <h2 className="font-display text-lg text-ink">{t('checkout.review.title')}</h2>

      <ul className="mt-5 divide-y divide-ink/10">
        {items.map((item) => {
          const product = item.product
          const name = localizedName(product, lang) || product?.name || item.productId
          const imagePath =
            product?.imageUrls?.[0] || product?.images?.[0]?.filePath || product?.productImage || ''
          return (
            <li key={item.productId} className="flex items-center gap-4 py-4">
              <Link to={productHref(product)} className="h-14 w-14 shrink-0 overflow-hidden rounded-lg">
                {imagePath ? (
                  <ApiImage src={imagePath} alt="" className="h-full w-full" />
                ) : (
                  <span className="grid h-full w-full place-items-center bg-sand/30 text-[10px] text-ink/40">
                    {t('catalog.imageUnavailable')}
                  </span>
                )}
              </Link>
              <div className="min-w-0 flex-1">
                <p className="truncate text-sm text-ink">{name}</p>
                <p dir="ltr" className="mt-0.5 text-xs text-ink/55">
                  {item.quantity} × {formatPrice(item.unitPrice, lang)}
                </p>
              </div>
              <span dir="ltr" className="text-sm font-medium text-ink">
                {formatPrice(item.lineTotal, lang)}
              </span>
            </li>
          )
        })}
      </ul>

      <label className="mt-5 block text-xs text-ink/65">
        {t('checkout.review.discount')}
        <input
          type="text"
          value={discountCode}
          onChange={(event) => onDiscountChange(event.target.value)}
          className="mt-1 w-full rounded-lg border border-ink/15 bg-white/80 px-3 py-2 text-sm text-ink outline-none focus:border-brass-deep"
        />
      </label>

      <dl className="mt-6 space-y-2 border-t border-ink/10 pt-5 text-sm">
        <div className="flex items-center justify-between">
          <dt className="text-ink/65">{t('checkout.summary.subtotal')}</dt>
          <dd dir="ltr" className="font-medium text-ink">
            {formatPrice(subtotal, lang)}
          </dd>
        </div>
        <div className="flex items-center justify-between pt-2">
          <dt className="font-medium text-ink">{t('checkout.summary.total')}</dt>
          <dd dir="ltr" className="font-display text-xl text-ink">
            {formatPrice(subtotal, lang)}
          </dd>
        </div>
      </dl>

      <label className="mt-6 flex items-start gap-2 text-xs leading-relaxed text-ink/65">
        <input
          type="checkbox"
          checked={agreedToTerms}
          onChange={(event) => onAgreedToTermsChange(event.target.checked)}
          className="mt-0.5 accent-brass-deep"
        />
        <span>
          {t('checkout.review.termsPrefix')}{' '}
          <Link to={paths.terms} target="_blank" className="text-brass-deep underline">
            {t('checkout.review.termsLink')}
          </Link>{' '}
          {t('common.and')}{' '}
          <Link to={paths.privacy} target="_blank" className="text-brass-deep underline">
            {t('checkout.review.privacyLink')}
          </Link>
        </span>
      </label>
    </section>
  )
}
