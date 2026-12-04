import { Link } from 'react-router-dom'
import { useTranslation } from 'react-i18next'
import ApiImage from '../ui/ApiImage'
import Button from '../ui/Button'
import { formatPrice } from '../../utils/currency'
import { localizedName, productHref } from '../../utils/localized'
import {
  isDirectTransfer,
  isAmwalPay,
  orderStatusName,
  paymentMethodName,
  paymentStatusName,
} from '../../utils/orderEnums'
import { paths } from '../../lib/paths'
import { NUMBERING_SYSTEM } from '../../lib/format'

const BADGE_CLASSES = {
  Pending: 'border-brass/40 bg-brass/10 text-brass-deep',
  Processing: 'border-blue-500/30 bg-blue-500/10 text-blue-700',
  Shipped: 'border-indigo-500/30 bg-indigo-500/10 text-indigo-700',
  Delivered: 'border-brass-deep/30 bg-brass-deep/10 text-brass-deep',
  Cancelled: 'border-terracotta/30 bg-terracotta/10 text-terracotta',
  PaymentFailed: 'border-rose-500/30 bg-rose-500/10 text-rose-700',
}

export default function OrderCard({ order, onCancel }) {
  const { t, i18n } = useTranslation()
  const lang = i18n.language === 'en' ? 'en' : 'ar'

  const status = orderStatusName(order.status)
  const paymentStatus = paymentStatusName(order.paymentStatus)
  const method = paymentMethodName(order.paymentMethod)
  const methodLabel = t(`orders.statuses.${method}`, { defaultValue: method || '—' })
  const badgeClass = BADGE_CLASSES[status] || 'border-ink/15 bg-ink/5 text-ink/65'
  const items = order.orderItems || []
  const placedAt = order.createdAt
    ? new Intl.DateTimeFormat(lang === 'ar' ? 'ar-OM' : 'en-OM', {
        dateStyle: 'medium',
        numberingSystem: NUMBERING_SYSTEM,
      }).format(
        new Date(order.createdAt)
      )
    : ''

  const detailHref = `${paths.order(order.id)}${order.isPaymentPending ? '?pay=1' : ''}`

  return (
    <article className="rounded-card border border-ink/10 bg-ivory p-6">
      <header className="flex flex-wrap items-start justify-between gap-4 border-b border-ink/10 pb-5">
        <div>
          <Link to={paths.order(order.id)} dir="ltr" className="font-display text-lg text-ink hover:text-brass-deep">
            #{order.orderNumber || order.id}
          </Link>
          {placedAt && (
            <p dir="ltr" className="mt-1 text-xs text-ink/55">
              {t('orders.placedOn', { date: placedAt })}
            </p>
          )}
        </div>
        <span className={`rounded-full border px-3 py-1 text-xs font-medium ${badgeClass}`}>
          {t(`orders.statuses.${status}`, { defaultValue: status || '—' })}
        </span>
      </header>

      {items.length > 0 && (
        <ul className="mt-5 flex flex-wrap gap-3">
          {items.slice(0, 6).map((item) => {
            const product = item.product
            const name = localizedName(product, lang) || product?.name || item.productId
            const imagePath = product?.imageUrls?.[0] || product?.images?.[0]?.filePath || ''
            return (
              <li key={item.id || item.productId} className="relative">
                <Link to={productHref(product)} className="block h-16 w-16 overflow-hidden rounded-lg">
                  {imagePath ? (
                    <ApiImage src={imagePath} alt={name} className="h-full w-full" />
                  ) : (
                    <span className="grid h-full w-full place-items-center bg-sand/30 text-[10px] text-ink/40">
                      {t('catalog.imageUnavailable')}
                    </span>
                  )}
                </Link>
                <span dir="ltr" className="absolute -end-2 -top-2 rounded-full bg-ink px-1.5 py-0.5 text-[10px] text-ivory">
                  ×{item.quantity}
                </span>
              </li>
            )
          })}
          {items.length > 6 && (
            <li className="grid h-16 w-16 place-items-center rounded-lg border border-ink/10 text-xs text-ink/55">
              +{items.length - 6}
            </li>
          )}
        </ul>
      )}

      <dl className="mt-5 flex flex-wrap items-center gap-x-6 gap-y-2 text-xs text-ink/60">
        <div className="flex items-center gap-2">
          <dt>{t('orders.paymentInfo.method')}:</dt>
          <dd className="font-medium text-ink">{methodLabel}</dd>
        </div>
        <div className="flex items-center gap-2">
          <dt>{t('orders.paymentInfo.status')}:</dt>
          <dd className="font-medium text-ink">
            {t(`orders.statuses.${paymentStatus}`, { defaultValue: paymentStatus || '—' })}
          </dd>
        </div>
        <div className="flex items-center gap-2">
          <dt>{t('checkout.summary.total')}:</dt>
          <dd dir="ltr" className="font-medium text-ink">{formatPrice(order.totalAmount, lang)}</dd>
        </div>
      </dl>

      <div className="mt-6 flex flex-wrap gap-2">
        <Button as={Link} to={detailHref} variant="ink" size="sm">
          {t('orders.viewDetails')}
        </Button>
        {order.isPaymentPending && (
          <Button as={Link} to={detailHref} variant="brass" size="sm">
            {isAmwalPay(order.paymentMethod) ? t('orders.payNow') : t('orderDetail.submitProof')}
          </Button>
        )}
        {isDirectTransfer(order.paymentMethod) && order.isPaymentPending && (
          <Button as={Link} to={paths.directTransfer(order.id)} variant="outline" size="sm">
            {t('orders.uploadReceipt')}
          </Button>
        )}
        {status === 'Pending' && (
          <Button type="button" variant="ghost" size="sm" onClick={() => onCancel(order)}>
            {t('orders.cancel')}
          </Button>
        )}
      </div>
    </article>
  )
}
