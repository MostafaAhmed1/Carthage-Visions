import { useTranslation } from 'react-i18next'
import WhatsAppButton from '../cta/WhatsAppButton'
import { localizedName } from '../../utils/localized'
import { formatPrice } from '../../utils/currency'

/**
 * Consultation CTA beside the checkout action. Every name, quantity and price
 * in the prefilled message comes from the live cart rows, never static data.
 */
export default function CartConsultationBanner({ items = [], subtotal, compact = false }) {
  const { t, i18n } = useTranslation()
  const lang = i18n.language === 'en' ? 'en' : 'ar'

  const inquiry = {
    items: items.map((row) => ({
      name: localizedName(row.product, lang) || row.product?.name || row.productId,
      quantity: row.quantity,
      price: row.unitPrice,
    })),
    total: formatPrice(subtotal, lang),
  }

  return (
    <section className={`rounded-card border border-brass/30 bg-brass/[0.07] ${compact ? 'px-4 py-3' : 'px-5 py-5'}`}>
      <h2 className={`font-display text-ink ${compact ? 'text-sm' : 'text-base'}`}>{t('cart.consult.title')}</h2>
      {!compact && (
        <p className="mt-2 text-[0.8125rem] leading-relaxed text-ink/65">{t('cart.consult.body')}</p>
      )}
      <div className={compact ? 'mt-2' : 'mt-4'}>
        <WhatsAppButton
          source="cart_consultation"
          context={t('wa.contexts.consultation')}
          page={t('wa.pages.cart')}
          cart={inquiry}
          label={t('cart.consult.cta')}
          variant="outline"
          size="sm"
        />
      </div>
    </section>
  )
}
