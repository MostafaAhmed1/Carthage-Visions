import { useTranslation } from 'react-i18next'
import { getSessionSnapshot } from '../../api/client'

/**
 * Receipt for a completed action. Nothing is shown unless the signed session
 * value in <html data-cv-session> still matches the in-memory snapshot.
 * Every identifier is wrapped in <bdi dir="ltr"> inside the RTL document.
 */
export default function ActionReceipt({
  orderId,
  happened,
  nextStep,
  reference,
  time,
  amount,
}) {
  const { t } = useTranslation()

  if (typeof document === 'undefined') return null
  const snapshot = getSessionSnapshot()
  const signed = document.documentElement.dataset.cvSession || ''
  if (!snapshot?.trusted || !signed || signed !== snapshot.revision) return null

  const rows = [
    orderId ? { label: t('receipt.order'), value: orderId } : null,
    amount ? { label: t('paymentResult.amount'), value: amount } : null,
    reference ? { label: t('receipt.reference'), value: reference } : null,
    time ? { label: t('receipt.time'), value: time } : null,
  ].filter(Boolean)

  return (
    <section data-cv-signed="receipt" className="mt-8 rounded-card border border-ink/10 bg-ivory p-5 text-start">
      <dl className="space-y-3 text-sm">
        <div>
          <dt className="text-ink/60">{t('receipt.whatHappened')}</dt>
          <dd className="mt-1 text-ink">{happened}</dd>
        </div>
        {rows.map((row) => (
          <div key={row.label} className="flex items-start justify-between gap-4">
            <dt className="text-ink/60">{row.label}</dt>
            <dd className="break-all text-end font-medium text-ink">
              <bdi dir="ltr">{row.value}</bdi>
            </dd>
          </div>
        ))}
        {nextStep ? (
          <div>
            <dt className="text-ink/60">{t('receipt.nextStep')}</dt>
            <dd className="mt-1 text-ink">{nextStep}</dd>
          </div>
        ) : null}
      </dl>
    </section>
  )
}
