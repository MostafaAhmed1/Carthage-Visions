import { Link } from 'react-router-dom'
import { useTranslation } from 'react-i18next'
import ApiImage from '../ui/ApiImage'
import { formatPrice } from '../../utils/currency'
import { localizedName, productHref } from '../../utils/localized'

export default function InvoiceBreakdown({ order }) {
  const { t, i18n } = useTranslation()
  const lang = i18n.language === 'en' ? 'en' : 'ar'
  const items = order.orderItems || []
  const itemsTotal = items.reduce((sum, item) => sum + Number(item.unitPrice || 0) * item.quantity, 0)

  return (
    <section className="rounded-card border border-ink/10 bg-ivory p-6" data-invoice>
      <h2 className="font-display text-lg text-ink">{t('orders.invoice.title')}</h2>

      <div className="mt-5 overflow-x-auto">
        <table className="w-full min-w-[32rem] border-collapse text-sm">
          <thead>
            <tr className="border-b border-ink/15 text-start text-xs text-ink/55">
              <th className="pb-3 text-start font-medium">{t('orders.invoice.product')}</th>
              <th className="pb-3 text-end font-medium">{t('orders.invoice.unitPrice')}</th>
              <th className="pb-3 text-end font-medium">{t('orders.invoice.quantity')}</th>
              <th className="pb-3 text-end font-medium">{t('orders.invoice.lineTotal')}</th>
            </tr>
          </thead>
          <tbody className="divide-y divide-ink/10">
            {items.map((item) => {
              const product = item.product
              const name = localizedName(product, lang) || product?.name || item.productId
              const imagePath = product?.imageUrls?.[0] || product?.images?.[0]?.filePath || ''
              return (
                <tr key={item.id || item.productId}>
                  <td className="py-4">
                    <div className="flex items-center gap-3">
                      <Link to={productHref(product)} className="h-11 w-11 shrink-0 overflow-hidden rounded-lg">
                        {imagePath ? (
                          <ApiImage src={imagePath} alt="" className="h-full w-full" />
                        ) : (
                          <span className="grid h-full w-full place-items-center bg-sand/30 text-[10px] text-ink/40">
                            {t('catalog.imageUnavailable')}
                          </span>
                        )}
                      </Link>
                      <span className="line-clamp-2 text-ink">{name}</span>
                    </div>
                  </td>
                  <td dir="ltr" className="py-4 text-end text-ink/70">{formatPrice(item.unitPrice, lang)}</td>
                  <td dir="ltr" className="py-4 text-end text-ink/70">{item.quantity}</td>
                  <td dir="ltr" className="py-4 text-end font-medium text-ink">
                    {formatPrice(Number(item.unitPrice || 0) * item.quantity, lang)}
                  </td>
                </tr>
              )
            })}
          </tbody>
        </table>
      </div>

      <dl className="mt-6 space-y-2 border-t border-ink/15 pt-5 text-sm">
        <div className="flex items-center justify-between gap-4">
          <dt className="text-ink/65">{t('orders.invoice.itemsTotal')}</dt>
          <dd dir="ltr" className="font-medium text-ink">{formatPrice(itemsTotal, lang)}</dd>
        </div>
        <div className="flex items-center justify-between gap-4 pt-2">
          <dt className="font-medium text-ink">{t('orders.invoice.orderTotal')}</dt>
          <dd dir="ltr" className="font-display text-xl text-ink">{formatPrice(order.totalAmount, lang)}</dd>
        </div>
      </dl>
      <p className="mt-4 text-[0.6875rem] leading-relaxed text-ink/50">{t('orders.invoice.note')}</p>
    </section>
  )
}
