import { useEffect, useState } from 'react'
import { Link, useNavigate, useSearchParams } from 'react-router-dom'
import { useTranslation } from 'react-i18next'
import Seo from '../components/layout/Seo'
import ErrorBoundary from '../components/layout/ErrorBoundary'
import Container from '../components/ui/Container'
import Button from '../components/ui/Button'
import ActionReceipt from '../components/cta/ActionReceipt'
import { verifyPayment } from '../api/payments'
import { formatPrice } from '../utils/currency'
import { NUMBERING_SYSTEM } from '../lib/format'
import { paths } from '../lib/paths'
import shop from '../config/shop'

const MAX_ATTEMPTS = 4
const RETRY_DELAY = 1000

export default function PaymentResult() {
  const { t, i18n } = useTranslation()
  const lang = i18n.language === 'en' ? 'en' : 'ar'
  const navigate = useNavigate()
  const [searchParams] = useSearchParams()
  const tranRef = searchParams.get('tranRef')

  const [status, setStatus] = useState('verifying')
  const [payment, setPayment] = useState(null)
  const [message, setMessage] = useState('')
  const [verificationRound, setVerificationRound] = useState(0)

  useEffect(() => {
    if (!tranRef) {
      setStatus('failed')
      setMessage(t('paymentResult.missing'))
      return undefined
    }

    let cancelled = false
    let timerId = null
    let attempts = 0

    setStatus('verifying')
    setMessage('')

    const verify = async () => {
      try {
        const result = await verifyPayment(tranRef)
        if (cancelled) return

        if (result?.status === 'Completed') {
          setPayment(result)
          setStatus('success')
          return
        }
        if (result?.status === 'Failed') {
          setPayment(result)
          setStatus('failed')
          setMessage(result.errorMessage || t('paymentResult.failedTitle'))
          return
        }

        setMessage(t('paymentResult.pending'))
      } catch (error) {
        if (cancelled) return
        setMessage(error?.message || t('paymentResult.pending'))
      }

      attempts += 1
      if (attempts < MAX_ATTEMPTS && !cancelled) {
        timerId = setTimeout(verify, RETRY_DELAY)
      } else if (!cancelled) {
        setStatus('failed')
        setMessage((current) => current || t('paymentResult.timeout'))
      }
    }

    verify()
    return () => {
      cancelled = true
      if (timerId) clearTimeout(timerId)
    }
  }, [tranRef, verificationRound, t])

  const title =
    status === 'success'
      ? t('paymentResult.successTitle')
      : status === 'failed'
        ? t('paymentResult.failedTitle')
        : t('paymentResult.verifying')

  const paidAt = payment?.processedAt
    ? new Intl.DateTimeFormat(lang === 'ar' ? 'ar-OM' : 'en-OM', {
        dateStyle: 'medium',
        timeStyle: 'short',
        numberingSystem: NUMBERING_SYSTEM,
      }).format(new Date(payment.processedAt))
    : ''

  return (
    <>
      <Seo title={`${title} | ${shop.brand.name[lang]}`} path={paths.paymentResult} noindex />

      <Container className="pb-section pt-[calc(var(--header-h)+4rem)]">
        <div className="mx-auto max-w-xl rounded-card border border-ink/10 bg-ivory px-6 py-12 text-center sm:px-10">
          <ErrorBoundary
            source="payment_verification"
            fallback={
              <div>
                <p className="text-sm leading-relaxed text-ink/60">{t('paymentResult.unavailable')}</p>
                <Button
                  type="button"
                  variant="outline"
                  size="sm"
                  className="mt-5"
                  onClick={() => window.location.reload()}
                >
                  {t('paymentResult.retry')}
                </Button>
              </div>
            }
          >
          {status === 'verifying' ? (
            <>
              <div className="mx-auto h-10 w-10 animate-spin rounded-full border-2 border-brass border-t-transparent" />
              <h1 className="mt-6 text-display-sm text-ink">{t('paymentResult.verifying')}</h1>
              <p className="mt-3 text-sm text-ink/60">{t('paymentResult.verifyingHint')}</p>
              {message && <p className="mt-4 text-xs text-ink/50">{message}</p>}
            </>
          ) : (
            <>
              <span
                className={`mx-auto grid h-12 w-12 place-items-center rounded-full text-xl ${
                  status === 'success'
                    ? 'bg-brass-deep/10 text-brass-deep'
                    : 'bg-terracotta/10 text-terracotta'
                }`}
                aria-hidden="true"
              >
                {status === 'success' ? '✓' : '!'}
              </span>
              <h1 className="mt-5 text-display-sm text-ink">{title}</h1>
              <p className="mt-3 text-sm text-ink/60">
                {status === 'failed' ? message : t('paymentResult.noAutoRetry')}
              </p>

              {status === 'success' && payment && (
                <ActionReceipt
                  orderId={payment.orderId}
                  amount={formatPrice(payment.amount, lang, payment.currency)}
                  reference={payment.transactionId}
                  time={paidAt}
                  happened={t('paymentResult.successTitle')}
                  nextStep={t('paymentResult.noAutoRetry')}
                />
              )}

              <div className="mt-8 flex flex-wrap justify-center gap-3">
                {status === 'success' && (
                  <Button as={Link} to={paths.order(payment?.orderId || tranRef)} variant="ink" size="sm">
                    {t('paymentResult.viewOrder')}
                  </Button>
                )}
                <Button as={Link} to={paths.products} variant="outline" size="sm">
                  {t('paymentResult.continueShopping')}
                </Button>
                {status === 'failed' && (
                  <>
                    <Button type="button" variant="ghost" size="sm" onClick={() => setVerificationRound((n) => n + 1)}>
                      {t('paymentResult.retry')}
                    </Button>
                    <Button type="button" variant="ghost" size="sm" onClick={() => navigate(paths.checkout)}>
                      {t('paymentResult.changeMethod')}
                    </Button>
                  </>
                )}
              </div>
            </>
          )}
          </ErrorBoundary>
        </div>
      </Container>
    </>
  )
}
