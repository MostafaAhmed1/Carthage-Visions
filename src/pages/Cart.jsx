import { Link, useNavigate } from 'react-router-dom'
import { useTranslation } from 'react-i18next'
import Seo from '../components/layout/Seo'
import Breadcrumbs from '../components/layout/Breadcrumbs'
import Container from '../components/ui/Container'
import Button from '../components/ui/Button'
import EmptyState from '../components/ui/EmptyState'
import CartItemRow from '../components/cart/CartItemRow'
import CartConsultationBanner from '../components/cart/CartConsultationBanner'
import { ArrowIcon } from '../components/ui/Icons'
import { formatPrice } from '../utils/currency'
import { paths } from '../lib/paths'
import shop from '../config/shop'
import { useCartController } from '../hooks/useCartController'
import { toast } from '../stores/toastStore'

export default function Cart() {
  const { t, i18n } = useTranslation()
  const lang = i18n.language === 'en' ? 'en' : 'ar'
  const navigate = useNavigate()
  const cart = useCartController()

  const title = `${t('cart.title')} | ${shop.brand.name[lang]}`

  const updateQuantity = async (row, quantity) => {
    try {
      await cart.updateQuantity(row, quantity)
    } catch {
      // The shared client already surfaces the Arabic server error.
    }
  }

  const removeItem = async (row) => {
    try {
      await cart.removeItem(row)
    } catch {
      // The shared client already surfaces the Arabic server error.
    }
  }

  const clearCart = async () => {
    try {
      await cart.clearCart()
      toast.info(t('cart.clear'))
    } catch {
      // The shared client already surfaces the Arabic server error.
    }
  }

  return (
    <>
      <Seo title={title} path={paths.products} noindex />

      <Container className="pb-section pt-[calc(var(--header-h)+2.5rem)]">
        <Breadcrumbs
          items={[
            { label: t('common.home'), to: paths.home },
            { label: t('cart.title') },
          ]}
        />

        <div className="mt-8 flex flex-wrap items-end justify-between gap-4">
          <div>
            <span className="eyebrow text-ink/55">{shop.brand.name[lang]}</span>
            <h1 className="mt-2 text-display-md">{t('cart.title')}</h1>
            {cart.items.length > 0 && (
              <p className="mt-2 text-xs text-ink/60">
                {t('cart.itemCount', { count: cart.totalCount })}
              </p>
            )}
          </div>
          <Button as={Link} to={paths.products} variant="ghost" size="sm">
            {t('cart.continue')}
          </Button>
        </div>

        {cart.isLoading ? (
          <div className="mt-10 grid gap-8 lg:grid-cols-12">
            <div className="h-64 animate-pulse rounded-card bg-sand/30 lg:col-span-8" />
            <div className="h-48 animate-pulse rounded-card bg-sand/30 lg:col-span-4" />
          </div>
        ) : cart.isError ? (
          <div className="mt-10">
            <EmptyState
              title={t('cart.loadError')}
              ctaLabel={t('common.whatsapp')}
              context={t('wa.contexts.consultation')}
              page={t('wa.pages.products')}
              source="cart_error"
            >
              <Button type="button" variant="outline" size="sm" onClick={cart.refetch}>
                {t('cart.retry')}
              </Button>
            </EmptyState>
          </div>
        ) : cart.items.length === 0 ? (
          <div className="mt-10">
            <EmptyState
              title={t('cart.emptyTitle')}
              body={t('cart.emptyBody')}
              ctaLabel={t('common.whatsapp')}
              context={t('wa.contexts.consultation')}
              page={t('wa.pages.products')}
              source="cart_empty"
            >
              <div className="mt-5">
                <Button as={Link} to={paths.products} variant="ink" size="sm">
                  {t('cart.browse')}
                </Button>
              </div>
            </EmptyState>
          </div>
        ) : (
          <div className="mt-10 grid gap-8 lg:grid-cols-12">
            <section className="lg:col-span-8">
              <ul className="divide-y divide-ink/10 rounded-card border border-ink/10 bg-ivory px-5 sm:px-6">
                {cart.items.map((item) => (
                  <CartItemRow
                    key={item.productId}
                    item={item}
                    onUpdateQuantity={updateQuantity}
                    onRemove={removeItem}
                    disabled={cart.isMutating}
                  />
                ))}
              </ul>
              <button
                type="button"
                onClick={clearCart}
                disabled={cart.isMutating}
                className="mt-4 text-xs text-terracotta transition hover:underline disabled:opacity-40"
              >
                {t('cart.clear')}
              </button>
            </section>

            <aside className="h-fit rounded-card border border-ink/10 bg-sand/25 p-6 lg:col-span-4 lg:sticky lg:top-[calc(var(--header-h)+2rem)]">
              <h2 className="font-display text-lg text-ink">{t('cart.summary')}</h2>

              <dl className="mt-6 space-y-3 text-sm">
                <div className="flex items-center justify-between gap-4">
                  <dt className="text-ink/65">{t('cart.subtotal')}</dt>
                  <dd dir="ltr" className="font-medium text-ink">
                    {formatPrice(cart.subtotal, lang)}
                  </dd>
                </div>
                <div className="flex items-center justify-between gap-4">
                  <dt className="text-ink/65">{t('cart.shipping')}</dt>
                  <dd className="text-xs text-ink/55">{t('cart.shippingNote')}</dd>
                </div>
              </dl>

              <div className="mt-5 flex items-center justify-between border-t border-ink/10 pt-5">
                <span className="text-sm font-medium text-ink">{t('cart.total')}</span>
                <span dir="ltr" className="font-display text-xl text-ink">
                  {formatPrice(cart.subtotal, lang)}
                </span>
              </div>

              {cart.isGuest && <p className="mt-4 text-[0.6875rem] leading-relaxed text-ink/55">{t('cart.guestNote')}</p>}

              <Button
                type="button"
                variant="ink"
                size="md"
                className="mt-6 w-full"
                disabled={cart.isMutating}
                iconEnd={<ArrowIcon className="h-4 w-4 rtl:-scale-x-100" />}
                onClick={() => navigate('/checkout')}
              >
                {t('cart.checkout')}
              </Button>

              <div className="mt-6">
                <CartConsultationBanner items={cart.items} subtotal={cart.subtotal} />
              </div>
            </aside>
          </div>
        )}
      </Container>
    </>
  )
}
