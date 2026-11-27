import { AnimatePresence, motion } from 'framer-motion'
import { Link, useNavigate } from 'react-router-dom'
import { useTranslation } from 'react-i18next'
import { useCartStore } from '../../stores/cartStore'
import { useCartController } from '../../hooks/useCartController'
import CartItemRow from './CartItemRow'
import CartConsultationBanner from './CartConsultationBanner'
import Button from '../ui/Button'
import { formatPrice } from '../../utils/currency'
import { paths } from '../../lib/paths'

export default function CartDrawer() {
  const { t, i18n } = useTranslation()
  const lang = i18n.language === 'en' ? 'en' : 'ar'
  const navigate = useNavigate()
  const isDrawerOpen = useCartStore((state) => state.isDrawerOpen)
  const closeDrawer = useCartStore((state) => state.closeDrawer)
  const cart = useCartController()

  const updateQuantity = async (row, quantity) => {
    try {
      await cart.updateQuantity(row, quantity)
    } catch {
      // Shared client surfaces the Arabic server error.
    }
  }

  const removeItem = async (row) => {
    try {
      await cart.removeItem(row)
    } catch {
      // Shared client surfaces the Arabic server error.
    }
  }

  const checkout = () => {
    closeDrawer()
    navigate('/checkout')
  }

  return (
    <AnimatePresence>
      {isDrawerOpen && (
        <>
          <motion.div
            key="backdrop"
            className="fixed inset-0 z-40 bg-ink/45 backdrop-blur-[2px]"
            initial={{ opacity: 0 }}
            animate={{ opacity: 1 }}
            exit={{ opacity: 0 }}
            onClick={closeDrawer}
          />

          <motion.aside
            key="drawer"
            role="dialog"
            aria-modal="true"
            aria-label={t('cart.title')}
            className="fixed inset-y-0 end-0 z-50 flex w-full max-w-md flex-col bg-ivory shadow-2xl"
            initial={{ x: '100%' }}
            animate={{ x: 0 }}
            exit={{ x: '100%' }}
            transition={{ type: 'tween', duration: 0.28 }}
          >
            <div className="flex items-center justify-between border-b border-ink/10 px-6 py-4">
              <div>
                <h2 className="font-display text-lg text-ink">{t('cart.title')}</h2>
                {cart.items.length > 0 && (
                  <p dir="ltr" className="mt-0.5 text-[0.6875rem] text-ink/55">
                    {t('cart.itemCount', { count: cart.totalCount })}
                  </p>
                )}
              </div>
              <button
                type="button"
                onClick={closeDrawer}
                aria-label={t('cart.close')}
                className="grid h-9 w-9 place-items-center rounded-full text-xl text-ink/60 transition hover:bg-ink/5 hover:text-ink"
              >
                ×
              </button>
            </div>

            <div className="flex-1 overflow-y-auto px-6">
              {cart.isLoading ? (
                <div className="mt-6 h-64 animate-pulse rounded-2xl bg-sand/30" />
              ) : cart.isError ? (
                <div className="py-16 text-center text-sm text-ink/65">
                  <p>{t('cart.loadError')}</p>
                  <button
                    type="button"
                    onClick={cart.refetch}
                    className="mt-4 text-xs font-medium text-brass-deep underline"
                  >
                    {t('cart.retry')}
                  </button>
                </div>
              ) : cart.items.length === 0 ? (
                <div className="flex h-full flex-col items-center justify-center gap-5 py-16 text-center">
                  <span className="text-5xl" aria-hidden="true">🛒</span>
                  <p className="text-sm text-ink/60">{t('cart.emptyBody')}</p>
                  <Button
                    as={Link}
                    to={paths.products}
                    variant="ink"
                    size="sm"
                    onClick={closeDrawer}
                  >
                    {t('cart.browse')}
                  </Button>
                </div>
              ) : (
                <ul className="divide-y divide-ink/10">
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
              )}
            </div>

            {!cart.isLoading && !cart.isError && cart.items.length > 0 && (
              <div className="space-y-4 border-t border-ink/10 px-6 py-5">
                <div className="flex items-center justify-between text-sm">
                  <span className="text-ink/65">{t('cart.subtotal')}</span>
                  <span dir="ltr" className="font-medium text-ink">
                    {formatPrice(cart.subtotal, lang)}
                  </span>
                </div>
                <p className="text-[0.6875rem] leading-relaxed text-ink/55">{t('cart.shippingNote')}</p>
                <CartConsultationBanner items={cart.items} subtotal={cart.subtotal} compact />
                <Button type="button" variant="ink" size="md" className="w-full" onClick={checkout}>
                  {t('cart.checkout')}
                </Button>
                <Link
                  to="/cart"
                  onClick={closeDrawer}
                  className="block text-center text-xs text-ink/60 underline transition hover:text-ink"
                >
                  {t('cart.viewFull')}
                </Link>
              </div>
            )}
          </motion.aside>
        </>
      )}
    </AnimatePresence>
  )
}
