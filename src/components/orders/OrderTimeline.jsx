import { useTranslation } from 'react-i18next'
import { orderStatusName } from '../../utils/orderEnums'
import { NUMBERING_SYSTEM } from '../../lib/format'

const STEP_KEYS = ['placed', 'confirmed', 'shipped', 'completed']

const CURRENT_STEP = {
  Pending: 0,
  PaymentFailed: 0,
  Processing: 1,
  Shipped: 2,
  Delivered: 3,
  Cancelled: 0,
}

export default function OrderTimeline({ order }) {
  const { t, i18n } = useTranslation()
  const lang = i18n.language === 'en' ? 'en' : 'ar'
  const status = orderStatusName(order.status)
  const current = CURRENT_STEP[status] ?? 0

  const format = (value) =>
    value
      ? new Intl.DateTimeFormat(lang === 'ar' ? 'ar-OM' : 'en-OM', {
          dateStyle: 'medium',
          timeStyle: 'short',
          numberingSystem: NUMBERING_SYSTEM,
        }).format(new Date(value))
      : ''

  const placedAt = format(order.createdAt)
  const updatedAt = order.updatedAt ? format(order.updatedAt) : ''

  return (
    <section className="rounded-card border border-ink/10 bg-ivory p-6">
      <h2 className="font-display text-lg text-ink">{t('orders.timeline.title')}</h2>
      <ol className="mt-6 space-y-0">
        {STEP_KEYS.map((key, index) => {
          const done = index <= current
          const isCurrent = index === current
          const stamp = index === 0 ? placedAt : isCurrent && status !== 'Pending' ? updatedAt : ''
          return (
            <li key={key} className="flex gap-4">
              <div className="flex flex-col items-center">
                <span
                  className={`grid h-7 w-7 shrink-0 place-items-center rounded-full border text-[0.6875rem] ${
                    done
                      ? 'border-brass-deep bg-brass-deep text-ivory'
                      : 'border-ink/20 bg-ivory text-ink/40'
                  }`}
                  aria-hidden="true"
                >
                  {done ? '✓' : index + 1}
                </span>
                {index < STEP_KEYS.length - 1 && (
                  <span className={`w-px flex-1 ${index < current ? 'bg-brass-deep' : 'bg-ink/15'}`} />
                )}
              </div>
              <div className={`min-h-[3.5rem] pb-4 ${index === STEP_KEYS.length - 1 ? 'pb-0' : ''}`}>
                <p className={`text-sm ${done ? 'font-medium text-ink' : 'text-ink/45'}`}>
                  {t(`orders.timeline.${key}`)}
                </p>
                {stamp && (
                  <p dir="ltr" className="mt-0.5 text-[0.6875rem] text-ink/50">
                    {stamp}
                  </p>
                )}
              </div>
            </li>
          )
        })}
      </ol>
      {status === 'Cancelled' && (
        <p className="mt-5 rounded-lg border border-terracotta/25 bg-terracotta/5 px-4 py-2 text-xs text-terracotta">
          {t('orders.statuses.Cancelled')}
        </p>
      )}
    </section>
  )
}
