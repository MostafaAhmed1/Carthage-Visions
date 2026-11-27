import { useTranslation } from 'react-i18next'

// Exact backend PaymentMethod enum values (non-sequential by design).
export const PAYMENT_METHODS = {
  DIRECT_TRANSFER: 1,
  CASH_ON_DELIVERY: 4,
  AMWALPAY: 5,
}

const methods = [
  {
    id: PAYMENT_METHODS.DIRECT_TRANSFER,
    labelKey: 'checkout.payment.direct',
    noteKey: 'checkout.payment.directNote',
  },
  {
    id: PAYMENT_METHODS.CASH_ON_DELIVERY,
    labelKey: 'checkout.payment.cod',
    noteKey: 'checkout.payment.codNote',
  },
  {
    id: PAYMENT_METHODS.AMWALPAY,
    labelKey: 'checkout.payment.card',
    noteKey: 'checkout.payment.cardNote',
  },
]

export default function PaymentMethodSelector({ selected, onSelect }) {
  const { t } = useTranslation()

  return (
    <section className="rounded-card border border-ink/10 bg-ivory p-6">
      <h2 className="font-display text-lg text-ink">{t('checkout.payment.title')}</h2>
      <div className="mt-5 grid gap-3">
        {methods.map((method) => (
          <label
            key={method.id}
            className={`cursor-pointer rounded-xl border p-4 transition ${
              selected === method.id
                ? 'border-brass-deep bg-brass/10'
                : 'border-ink/10 hover:border-ink/30'
            }`}
          >
            <span className="flex items-start gap-3">
              <input
                type="radio"
                name="paymentMethod"
                value={method.id}
                checked={selected === method.id}
                onChange={() => onSelect(method.id)}
                className="mt-1 accent-brass-deep"
              />
              <span>
                <span className="block text-sm font-medium text-ink">{t(method.labelKey)}</span>
                <span className="mt-1 block text-xs leading-relaxed text-ink/60">
                  {t(method.noteKey)}
                </span>
              </span>
            </span>
          </label>
        ))}
      </div>
    </section>
  )
}
