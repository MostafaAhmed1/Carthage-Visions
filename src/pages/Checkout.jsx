import { useRef, useState } from 'react'
import { Link, Navigate, useNavigate } from 'react-router-dom'
import { useTranslation } from 'react-i18next'
import Seo from '../components/layout/Seo'
import Breadcrumbs from '../components/layout/Breadcrumbs'
import Container from '../components/ui/Container'
import Button from '../components/ui/Button'
import { ArrowIcon } from '../components/ui/Icons'
import AddressSelector from '../components/checkout/AddressSelector'
import PaymentMethodSelector, { PAYMENT_METHODS } from '../components/checkout/PaymentMethodSelector'
import OrderReviewSummary from '../components/checkout/OrderReviewSummary'
import { ordersApi } from '../api/orders'
import { requestPayment } from '../api/payments'
import { newIdempotencyKey } from '../api/client'
import { useAuthStore } from '../stores/authStore'
import { useCartController } from '../hooks/useCartController'
import { formatPrice } from '../utils/currency'
import { track } from '../lib/analytics'
import { getAttribution } from '../lib/attribution'
import { paths } from '../lib/paths'
import shop from '../config/shop'

const steps = ['address', 'payment', 'review']

export default function Checkout() {
  const { t, i18n } = useTranslation()
  const lang = i18n.language === 'en' ? 'en' : 'ar'
  const navigate = useNavigate()
  const userId = useAuthStore((state) => state.user?.id)
  const cart = useCartController()

  const [step, setStep] = useState(0)
  const [shippingAddressId, setShippingAddressId] = useState('')
  const [paymentMethod, setPaymentMethod] = useState(null)
  const [discountCode, setDiscountCode] = useState('')
  const [agreedToTerms, setAgreedToTerms] = useState(false)
  const [loading, setLoading] = useState(false)
  const [redirecting, setRedirecting] = useState(false)
  const [orderComplete, setOrderComplete] = useState(false)
  const [error, setError] = useState('')

  // Stable per checkout attempt: a repeated click replays the original request
  // on the backend instead of creating a second order or charge (N3).
  const orderKeyRef = useRef(null)
  const paymentKeyRef = useRef(null)
  if (!orderKeyRef.current) orderKeyRef.current = newIdempotencyKey()
  if (!paymentKeyRef.current) paymentKeyRef.current = newIdempotencyKey()

  const title = `${t('checkout.title')} | ${shop.brand.name[lang]}`

  const goNext = () => {
    setError('')
    if (step === 0 && !shippingAddressId) {
      setError(t('checkout.address.required'))
      return
    }
    setStep((current) => Math.min(current + 1, steps.length - 1))
  }

  const handlePlaceOrder = async () => {
    if (!shippingAddressId) {
      setError(t('checkout.address.required'))
      return
    }
    if (!agreedToTerms) {
      setError(t('checkout.review.termsRequired'))
      return
    }

    setLoading(true)
    setError('')
    try {
      const orderItems = cart.items.map((item) => ({
        productId: item.productId,
        quantity: item.quantity,
        unitPrice: item.unitPrice ?? 0,
      }))

      const order = await ordersApi.createOrder(
        {
          userId,
          shippingAddressId,
          paymentMethod,
          orderItems,
          discountCode: discountCode.trim() || undefined,
          attribution: getAttribution(),
        },
        orderKeyRef.current
      )

      // Prevent the empty-cart guard below from redirecting away from the
      // receipt while the just-cleared cart is being rendered.
      setOrderComplete(true)
      // Browser-side Purchase (Meta Pixel + GA4). The server sends the same
      // order id as CAPI event_id so Meta deduplicates the two.
      track('purchase', {
        source: 'checkout',
        value: Number(order.totalAmount ?? cart.subtotal ?? 0),
        currency: 'OMR',
        eventID: String(order.id),
        content_ids: orderItems.map((item) => String(item.productId)),
        num_items: orderItems.reduce((sum, item) => sum + (Number(item.quantity) || 0), 0),
      })
      await cart.clearCart()

      if (paymentMethod === PAYMENT_METHODS.AMWALPAY) {
        setRedirecting(true)
        const payment = await requestPayment(
          {
            cartId: String(order.id),
            amount: order.totalAmount ?? cart.subtotal,
            description: `${order.orderNumber || order.id} — ${shop.brand.name[lang]}`,
          },
          paymentKeyRef.current
        )
        if (!payment?.redirectUrl || !/^https?:\/\//i.test(payment.redirectUrl)) {
          throw new Error(t('checkout.review.error'))
        }
        window.location.assign(payment.redirectUrl)
        return
      }

      if (paymentMethod === PAYMENT_METHODS.CASH_ON_DELIVERY) {
        navigate(paths.order(order.id))
        return
      }

      navigate(paths.directTransfer(order.id))
    } catch (requestError) {
      setError(requestError?.message || t('checkout.review.error'))
    } finally {
      setLoading(false)
      setRedirecting(false)
    }
  }

  if (cart.isLoading) {
    return (
      <Container className="pb-section pt-[calc(var(--header-h)+3rem)]">
        <div className="h-72 animate-pulse rounded-card bg-sand/30" />
      </Container>
    )
  }

  if (cart.items.length === 0 && !orderComplete) {
    return <Navigate to={paths.products} replace />
  }

  return (
    <>
      <Seo title={title} path={paths.checkout} noindex />

      {redirecting && (
        <div className="fixed inset-0 z-[60] grid place-items-center bg-ink/60 px-6 text-center backdrop-blur-sm">
          <div className="rounded-card bg-ivory px-8 py-10 shadow-2xl">
            <div className="mx-auto h-9 w-9 animate-spin rounded-full border-2 border-brass border-t-transparent" />
            <p className="mt-5 font-display text-lg text-ink">{t('checkout.review.redirecting')}</p>
          </div>
        </div>
      )}

      <Container className="pb-section pt-[calc(var(--header-h)+2.5rem)]">
        <Breadcrumbs
          items={[
            { label: t('common.home'), to: paths.home },
            { label: t('cart.title'), to: paths.cart },
            { label: t('checkout.title') },
          ]}
        />

        <div className="mt-8 flex flex-wrap items-end justify-between gap-4">
          <div>
            <span className="eyebrow text-ink/55">{shop.brand.name[lang]}</span>
            <h1 className="mt-2 text-display-md">{t('checkout.title')}</h1>
          </div>
          <ol className="flex items-center gap-2 text-xs" aria-label={t('checkout.title')}>
            {steps.map((key, index) => (
              <li key={key} className="flex items-center gap-2">
                <span
                  className={`rounded-full px-2.5 py-1 ${
                    step === index ? 'bg-ink text-ivory' : 'bg-ink/5 text-ink/55'
                  }`}
                >
                  <span dir="ltr">{index + 1}</span>. {t(`checkout.steps.${key}`)}
                </span>
              </li>
            ))}
          </ol>
        </div>

        <div className="mt-10 grid gap-6 lg:grid-cols-12">
          <div className="space-y-6 lg:col-span-7">
            {step === 0 && (
              <AddressSelector userId={userId} selectedId={shippingAddressId} onSelect={setShippingAddressId} />
            )}

            {step === 1 && (
              <PaymentMethodSelector selected={paymentMethod} onSelect={setPaymentMethod} />
            )}

            {step === 2 && (
              <OrderReviewSummary
                items={cart.items}
                subtotal={cart.subtotal}
                discountCode={discountCode}
                onDiscountChange={setDiscountCode}
                agreedToTerms={agreedToTerms}
                onAgreedToTermsChange={setAgreedToTerms}
              />
            )}

            {error && (
              <p role="alert" className="rounded-lg border border-terracotta/30 bg-terracotta/5 px-4 py-3 text-xs text-terracotta">
                {error}
              </p>
            )}

            <div className="flex flex-wrap items-center gap-3">
              {step > 0 && (
                <Button type="button" variant="outline" size="sm" onClick={() => setStep(step - 1)}>
                  {t('checkout.back')}
                </Button>
              )}

              {step < 2 ? (
                <Button
                  type="button"
                  variant="ink"
                  size="sm"
                  onClick={goNext}
                  disabled={step === 0 && !shippingAddressId}
                  iconEnd={<ArrowIcon className="h-4 w-4 rtl:-scale-x-100" />}
                >
                  {t('checkout.continue')}
                </Button>
              ) : (
                <Button
                  type="button"
                  variant="ink"
                  size="md"
                  onClick={handlePlaceOrder}
                  disabled={loading || redirecting || !agreedToTerms}
                >
                  {loading ? t('checkout.review.placing') : t('checkout.review.place')}
                </Button>
              )}
            </div>
          </div>

          <aside className="h-fit rounded-card border border-ink/10 bg-sand/25 p-6 lg:col-span-5 lg:sticky lg:top-[calc(var(--header-h)+2rem)]">
            <h2 className="font-display text-lg text-ink">{t('cart.summary')}</h2>
            <p className="mt-4 text-xs text-ink/60">{t('cart.itemCount', { count: cart.totalCount })}</p>
            <dl className="mt-5 space-y-3 text-sm">
              <div className="flex items-center justify-between gap-4">
                <dt className="text-ink/65">{t('checkout.summary.subtotal')}</dt>
                <dd dir="ltr" className="font-medium text-ink">
                  {formatPrice(cart.subtotal, lang)}
                </dd>
              </div>
              <div className="flex items-center justify-between border-t border-ink/10 pt-4">
                <dt className="font-medium text-ink">{t('checkout.summary.total')}</dt>
                <dd dir="ltr" className="font-display text-xl text-ink">
                  {formatPrice(cart.subtotal, lang)}
                </dd>
              </div>
            </dl>
            <Link to={paths.cart} className="mt-6 block text-xs text-ink/60 underline transition hover:text-ink">
              {t('cart.viewFull')}
            </Link>
          </aside>
        </div>
      </Container>
    </>
  )
}
