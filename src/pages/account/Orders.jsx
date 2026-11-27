import { useState } from 'react'
import { Link } from 'react-router-dom'
import { useMutation, useQueryClient } from '@tanstack/react-query'
import { useTranslation } from 'react-i18next'
import Seo from '../../components/layout/Seo'
import Breadcrumbs from '../../components/layout/Breadcrumbs'
import Container from '../../components/ui/Container'
import Button from '../../components/ui/Button'
import OrderCard from '../../components/orders/OrderCard'
import { useOrdersQuery } from '../../hooks/useOrdersQuery'
import ordersApi from '../../api/orders'
import { useAuthStore } from '../../stores/authStore'
import { orderStatusName } from '../../utils/orderEnums'
import { paths } from '../../lib/paths'
import shop from '../../config/shop'

const FILTERS = [
  { id: 'all', labelKey: 'orders.filters.all', statuses: null },
  { id: 'inProgress', labelKey: 'orders.filters.inProgress', statuses: ['Pending', 'Processing', 'Shipped'] },
  { id: 'delivered', labelKey: 'orders.filters.delivered', statuses: ['Delivered'] },
  { id: 'cancelled', labelKey: 'orders.filters.cancelled', statuses: ['Cancelled', 'PaymentFailed'] },
]

export default function Orders() {
  const { t, i18n } = useTranslation()
  const lang = i18n.language === 'en' ? 'en' : 'ar'
  const queryClient = useQueryClient()
  const userId = useAuthStore((state) => state.user?.id)

  const [filter, setFilter] = useState('all')
  const [pendingCancel, setPendingCancel] = useState(null)

  const ordersQuery = useOrdersQuery()
  const orders = ordersQuery.data || []

  const cancelOrder = useMutation({
    mutationFn: (orderId) => ordersApi.cancelOrder(orderId),
    onSuccess: async () => {
      await Promise.all([
        queryClient.invalidateQueries({ queryKey: ['orders', 'user', userId] }),
        queryClient.invalidateQueries({ queryKey: ['orders', 'detail'] }),
        queryClient.invalidateQueries({ queryKey: ['order'] }),
      ])
      setPendingCancel(null)
    },
  })

  const activeFilter = FILTERS.find((item) => item.id === filter) || FILTERS[0]
  const visibleOrders = activeFilter.statuses
    ? orders.filter((order) => activeFilter.statuses.includes(orderStatusName(order.status)))
    : orders

  const title = `${t('orders.title')} | ${shop.brand.name[lang]}`

  return (
    <>
      <Seo title={title} path={`${paths.account}/orders`} noindex />

      <Container className="pb-section pt-[calc(var(--header-h)+2.5rem)]">
        <Breadcrumbs
          items={[
            { label: t('common.home'), to: paths.home },
            { label: t('account.title'), to: paths.account },
            { label: t('orders.title') },
          ]}
        />

        <div className="mt-8">
          <span className="eyebrow text-ink/55">{shop.brand.name[lang]}</span>
          <h1 className="mt-2 text-display-md">{t('orders.title')}</h1>
          <p className="mt-3 max-w-xl text-sm text-ink/65">{t('orders.subtitle')}</p>
        </div>

        {ordersQuery.isLoading ? (
          <div className="mt-10 h-72 animate-pulse rounded-card bg-sand/30" />
        ) : ordersQuery.isError ? (
          <div className="mt-10 rounded-card border border-terracotta/30 bg-terracotta/5 p-6 text-sm text-terracotta">
            <p>{t('orders.loadError')}</p>
            <button type="button" onClick={() => ordersQuery.refetch()} className="mt-3 text-xs underline">
              {t('orders.retry')}
            </button>
          </div>
        ) : orders.length === 0 ? (
          <div className="mt-10 rounded-card border border-dashed border-ink/15 bg-sand/25 px-6 py-14 text-center">
            <h2 className="text-display-sm text-ink">{t('orders.emptyTitle')}</h2>
            <p className="mt-3 text-sm text-ink/60">{t('orders.emptyBody')}</p>
            <Button as={Link} to={paths.products} variant="ink" size="sm" className="mt-6">
              {t('orders.startShopping')}
            </Button>
          </div>
        ) : (
          <>
            <div className="mt-10 flex flex-wrap gap-2" role="tablist" aria-label={t('orders.title')}>
              {FILTERS.map((item) => (
                <button
                  key={item.id}
                  type="button"
                  role="tab"
                  aria-selected={filter === item.id}
                  onClick={() => setFilter(item.id)}
                  className={`rounded-full border px-4 py-2 text-xs transition ${
                    filter === item.id
                      ? 'border-ink bg-ink text-ivory'
                      : 'border-ink/15 text-ink/65 hover:border-ink/40'
                  }`}
                >
                  {t(item.labelKey)}
                </button>
              ))}
            </div>

            {visibleOrders.length === 0 ? (
              <p className="mt-8 text-sm text-ink/60">{t('orders.emptyTitle')}</p>
            ) : (
              <div className="mt-6 grid gap-5">
                {visibleOrders.map((order) => (
                  <OrderCard key={order.id} order={order} onCancel={setPendingCancel} />
                ))}
              </div>
            )}
          </>
        )}
      </Container>

      {pendingCancel && (
        <div role="dialog" aria-modal="true" className="fixed inset-0 z-50 flex items-center justify-center p-4">
          <div className="fixed inset-0 bg-ink/40 backdrop-blur-sm" onClick={() => setPendingCancel(null)} aria-hidden="true" />
          <div className="relative w-full max-w-md rounded-card border border-ink/10 bg-ivory p-6 shadow-xl">
            <h2 className="font-display text-lg text-ink">{t('orders.cancelTitle')}</h2>
            <p className="mt-3 text-sm leading-relaxed text-ink/65">{t('orders.cancelBody')}</p>
            <p dir="ltr" className="mt-2 text-xs text-ink/50">
              #{pendingCancel.orderNumber || pendingCancel.id}
            </p>
            {cancelOrder.isError && (
              <p className="mt-3 text-xs text-terracotta">{t('orders.cancelError')}</p>
            )}
            <div className="mt-6 flex flex-wrap gap-2">
              <Button
                type="button"
                variant="ink"
                size="sm"
                disabled={cancelOrder.isPending}
                onClick={() => cancelOrder.mutate(pendingCancel.id)}
              >
                {cancelOrder.isPending ? t('orders.cancelling') : t('orders.cancelConfirm')}
              </Button>
              <Button type="button" variant="outline" size="sm" onClick={() => setPendingCancel(null)}>
                {t('orders.cancelKeep')}
              </Button>
            </div>
          </div>
        </div>
      )}
    </>
  )
}
