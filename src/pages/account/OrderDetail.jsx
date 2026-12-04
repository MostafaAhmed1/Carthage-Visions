import { useRef, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { useQuery } from '@tanstack/react-query'
import { useTranslation } from 'react-i18next'
import Seo from '../../components/layout/Seo'
import Breadcrumbs from '../../components/layout/Breadcrumbs'
import Container from '../../components/ui/Container'
import Button from '../../components/ui/Button'
import ApiImage from '../../components/ui/ApiImage'
import OrderTimeline from '../../components/orders/OrderTimeline'
import InvoiceBreakdown from '../../components/orders/InvoiceBreakdown'
import ordersApi from '../../api/orders'
import directTransferApi from '../../api/directTransfer'
import { requestPayment } from '../../api/payments'
import { newIdempotencyKey } from '../../api/client'
import { formatPrice } from '../../utils/currency'
import { isDirectTransfer, isAmwalPay, paymentMethodName, paymentStatusName } from '../../utils/orderEnums'
import { paths } from '../../lib/paths'
import { NUMBERING_SYSTEM } from '../../lib/format'
import shop from '../../config/shop'

export default function OrderDetail() {
  const { t, i18n } = useTranslation()
  const lang = i18n.language === 'en' ? 'en' : 'ar'
  const { orderId } = useParams()

  const [startingPayment, setStartingPayment] = useState(false)
  const [paymentError, setPaymentError] = useState('')
  // One key per intentional retry: duplicate clicks replay the same attempt,
  // while a later retry gets a fresh key (N2/N3).
  const retryKeyRef = useRef(null)

  const orderQuery = useQuery({
    queryKey: ['orders', 'detail', orderId],
    queryFn: () => ordersApi.getOrder(orderId),
    enabled: Boolean(orderId),
    retry: 1,
  })

  const order = orderQuery.data
  const directTransfer = isDirectTransfer(order?.paymentMethod)

  const proofQuery = useQuery({
    queryKey: ['direct-transfer-proof', orderId],
    queryFn: () => directTransferApi.getProofByOrderId(orderId),
    enabled: Boolean(orderId) && directTransfer,
    retry: false,
  })

  const statusLabel = (value, group = 'orders') =>
    t(`${group}.statuses.${value}`, { defaultValue: value || '—' })

  const handleRetryPayment = async () => {
    if (!order) return
    if (!retryKeyRef.current) retryKeyRef.current = newIdempotencyKey()
    setStartingPayment(true)
    setPaymentError('')
    try {
      const payment = await requestPayment(
        {
          cartId: String(order.id),
          amount: order.totalAmount,
          description: `${order.orderNumber || order.id} — ${shop.brand.name[lang]}`,
        },
        retryKeyRef.current
      )
      if (!payment?.redirectUrl || !/^https?:\/\//i.test(payment.redirectUrl)) {
        throw new Error(t('orders.paymentRetry.error'))
      }
      window.location.assign(payment.redirectUrl)
    } catch (error) {
      setPaymentError(error?.message || t('orders.paymentRetry.error'))
      retryKeyRef.current = null
    } finally {
      setStartingPayment(false)
    }
  }

  const address = order?.shippingAddress
  const addressLine = address
    ? [address.street, address.city, address.governorate, address.country].filter(Boolean).join('، ')
    : ''
  const proof = proofQuery.data
  const proofImage = proof?.imageFile?.filePath || proof?.proofImagePath || ''
  const proofStatus = proof ? statusLabel(proof.status, 'orders') : ''

  const placedAt = order?.createdAt
    ? new Intl.DateTimeFormat(lang === 'ar' ? 'ar-OM' : 'en-OM', {
        dateStyle: 'medium',
        timeStyle: 'short',
        numberingSystem: NUMBERING_SYSTEM,
      }).format(new Date(order.createdAt))
    : ''

  const title = `${t('orderDetail.title')} | ${shop.brand.name[lang]}`

  return (
    <>
      <Seo title={title} path={paths.order(orderId)} noindex />

      <Container className="pb-section pt-[calc(var(--header-h)+2.5rem)]">
        <Breadcrumbs
          items={[
            { label: t('common.home'), to: paths.home },
            { label: t('account.title'), to: paths.account },
            { label: t('orders.title'), to: `${paths.account}/orders` },
            { label: t('orderDetail.title') },
          ]}
        />

        <div className="mt-8 flex flex-wrap items-end justify-between gap-4 print:hidden">
          <div>
            <span className="eyebrow text-ink/55">{shop.brand.name[lang]}</span>
            <h1 className="mt-2 text-display-md">{t('orderDetail.title')}</h1>
            <p dir="ltr" className="mt-2 text-sm text-ink/60">
              #{order?.orderNumber || orderId} {placedAt && `— ${placedAt}`}
            </p>
          </div>
          <Button type="button" variant="outline" size="sm" onClick={() => window.print()}>
            {t('orders.print')}
          </Button>
        </div>

        {orderQuery.isLoading ? (
          <div className="mt-10 h-72 animate-pulse rounded-card bg-sand/30" />
        ) : orderQuery.isError || !order ? (
          <div className="mt-10 rounded-card border border-terracotta/30 bg-terracotta/5 p-6 text-sm text-terracotta">
            <p>{t('orderDetail.loadError')}</p>
            <button type="button" onClick={() => orderQuery.refetch()} className="mt-3 text-xs underline">
              {t('orderDetail.retry')}
            </button>
          </div>
        ) : (
          <div className="mt-10 grid gap-6 lg:grid-cols-12">
            <div className="space-y-6 lg:col-span-8">
              {order.isPaymentPending && (
                <section className="rounded-card border border-brass/40 bg-brass/10 p-6 print:hidden">
                  <h2 className="font-display text-lg text-ink">{t('orders.paymentRetry.title')}</h2>
                  <p className="mt-2 text-sm leading-relaxed text-ink/70">{t('orders.paymentRetry.body')}</p>
                  <p className="mt-2 text-xs text-ink/55">{t('paymentResult.noAutoRetry')}</p>
                  <div className="mt-5 flex flex-wrap gap-2">
                    {isAmwalPay(order.paymentMethod) && (
                      <Button type="button" variant="ink" size="sm" onClick={handleRetryPayment} disabled={startingPayment}>
                        {startingPayment ? t('orders.paymentRetry.working') : t('orders.paymentRetry.action')}
                      </Button>
                    )}
                    {isDirectTransfer(order.paymentMethod) && (
                      <Button as={Link} to={paths.directTransfer(order.id)} variant="ink" size="sm">
                        {t('orders.paymentInfo.upload')}
                      </Button>
                    )}
                  </div>
                  {paymentError && <p className="mt-3 text-xs text-terracotta">{paymentError}</p>}
                </section>
              )}

              <InvoiceBreakdown order={order} />
              <OrderTimeline order={order} />
            </div>

            <aside className="h-fit space-y-6 lg:col-span-4">
              <section className="rounded-card border border-ink/10 bg-ivory p-6">
                <h2 className="font-display text-lg text-ink">{t('orderDetail.address')}</h2>
                <p className="mt-3 text-sm leading-relaxed text-ink/70">{addressLine || '—'}</p>
                {address?.phone && (
                  <p dir="ltr" className="mt-2 text-xs text-ink/55">{address.phone}</p>
                )}
                {address?.description && (
                  <p className="mt-3 text-xs leading-relaxed text-ink/55">{address.description}</p>
                )}
              </section>

              <section className="rounded-card border border-ink/10 bg-ivory p-6">
                <h2 className="font-display text-lg text-ink">{t('orders.paymentInfo.title')}</h2>
                <dl className="mt-4 space-y-3 text-xs">
                  <div className="flex items-center justify-between gap-3">
                    <dt className="text-ink/60">{t('orders.paymentInfo.method')}</dt>
                    <dd className="text-end font-medium text-ink">
                      {statusLabel(paymentMethodName(order.paymentMethod))}
                    </dd>
                  </div>
                  <div className="flex items-center justify-between gap-3">
                    <dt className="text-ink/60">{t('orders.paymentInfo.status')}</dt>
                    <dd className="text-end font-medium text-ink">
                      {statusLabel(paymentStatusName(order.paymentStatus))}
                    </dd>
                  </div>
                  {order.payment?.transactionId && (
                    <div className="flex items-center justify-between gap-3">
                      <dt className="text-ink/60">{t('orders.paymentInfo.reference')}</dt>
                      <dd dir="ltr" className="text-end font-medium text-ink">{order.payment.transactionId}</dd>
                    </div>
                  )}
                  {order.payment?.errorMessage && (
                    <p className="rounded-lg border border-terracotta/25 bg-terracotta/5 px-3 py-2 text-terracotta">
                      {order.payment.errorMessage}
                    </p>
                  )}
                </dl>

                {directTransfer && (
                  <div className="mt-5 border-t border-ink/10 pt-5">
                    {proofQuery.isLoading ? (
                      <div className="h-20 animate-pulse rounded-lg bg-sand/30" />
                    ) : proof ? (
                      <div className="space-y-3 text-xs">
                        <p className="font-medium text-ink">{t('orders.paymentInfo.proofImage')}: {proofStatus}</p>
                        {proofImage && <ApiImage src={proofImage} alt="" className="h-32 w-full rounded-lg" />}
                        <p dir="ltr" className="text-ink/55">
                          {t('orders.paymentInfo.submittedAt')}: {new Date(proof.submittedAt).toLocaleString(lang === 'ar' ? 'ar-OM' : 'en-OM', { numberingSystem: NUMBERING_SYSTEM })}
                        </p>
                        {proof.verifiedAt && (
                          <p dir="ltr" className="text-ink/55">
                            {t('orders.paymentInfo.verifiedAt')}: {new Date(proof.verifiedAt).toLocaleString(lang === 'ar' ? 'ar-OM' : 'en-OM', { numberingSystem: NUMBERING_SYSTEM })}
                          </p>
                        )}
                        {proof.adminNotes && (
                          <p className="rounded-lg bg-sand/25 p-3 leading-relaxed text-ink/70">
                            {t('orders.paymentInfo.adminNotes')}: {proof.adminNotes}
                          </p>
                        )}
                      </div>
                    ) : (
                      <p className="text-xs text-ink/55">{t('orders.paymentInfo.noProof')}</p>
                    )}
                  </div>
                )}
              </section>

              <section className="rounded-card border border-ink/10 bg-sand/25 p-6">
                <dl className="flex items-center justify-between gap-4">
                  <dt className="text-sm font-medium text-ink">{t('orderDetail.total')}</dt>
                  <dd dir="ltr" className="font-display text-xl text-ink">{formatPrice(order.totalAmount, lang)}</dd>
                </dl>
              </section>
            </aside>
          </div>
        )}
      </Container>
    </>
  )
}
