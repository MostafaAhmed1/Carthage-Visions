import { Link } from 'react-router-dom'
import { useTranslation } from 'react-i18next'
import Seo from '../../components/layout/Seo'
import Breadcrumbs from '../../components/layout/Breadcrumbs'
import Container from '../../components/ui/Container'
import Button from '../../components/ui/Button'
import EmptyState from '../../components/ui/EmptyState'
import ProductCard from '../../components/catalog/ProductCard'
import { paths } from '../../lib/paths'
import shop from '../../config/shop'
import { useWishlistController } from '../../hooks/useWishlistController'
import { toast } from '../../stores/toastStore'

export default function WishlistPage() {
  const { t, i18n } = useTranslation()
  const lang = i18n.language === 'en' ? 'en' : 'ar'
  const wishlist = useWishlistController()

  const clearWishlist = async () => {
    try {
      await wishlist.clearWishlist()
      toast.info(t('wishlist.clear'))
    } catch {
      // Shared client surfaces the Arabic server error.
    }
  }

  return (
    <>
      <Seo title={`${t('wishlist.title')} | ${shop.brand.name[lang]}`} path="/account/wishlist" noindex />

      <Container className="pb-section pt-10">
        <Breadcrumbs
          items={[
            { label: t('common.home'), to: paths.home },
            { label: t('account.title'), to: '/account' },
            { label: t('wishlist.title') },
          ]}
        />

        <div className="mt-8 flex flex-wrap items-end justify-between gap-4">
          <div>
            <span className="eyebrow text-ink/55">{shop.brand.name[lang]}</span>
            <h1 className="mt-2 text-display-md">{t('wishlist.title')}</h1>
          </div>
          {wishlist.items.length > 0 && (
            <Button type="button" variant="ghost" size="sm" onClick={clearWishlist} disabled={wishlist.isMutating}>
              {t('wishlist.clear')}
            </Button>
          )}
        </div>

        {wishlist.isLoading ? (
          <div className="mt-10 grid gap-5 sm:grid-cols-2 lg:grid-cols-3">
            {[0, 1, 2].map((key) => (
              <div key={key} className="h-80 animate-pulse rounded-card bg-sand/30" />
            ))}
          </div>
        ) : wishlist.isError ? (
          <div className="mt-10">
            <EmptyState
              title={t('wishlist.loadError')}
              ctaLabel={t('common.whatsapp')}
              context={t('wa.contexts.consultation')}
              page={t('wa.pages.products')}
              source="wishlist_error"
            >
              <Button type="button" variant="outline" size="sm" onClick={wishlist.refetch}>
                {t('wishlist.retry')}
              </Button>
            </EmptyState>
          </div>
        ) : wishlist.items.length === 0 ? (
          <div className="mt-10">
            <EmptyState
              title={t('wishlist.emptyTitle')}
              body={wishlist.isGuest ? `${t('wishlist.emptyBody')} ${t('wishlist.guestNote')}` : t('wishlist.emptyBody')}
              ctaLabel={t('common.whatsapp')}
              context={t('wa.contexts.consultation')}
              page={t('wa.pages.products')}
              source="wishlist_empty"
            >
              <div className="mt-5">
                <Button as={Link} to={paths.products} variant="ink" size="sm">
                  {t('wishlist.browse')}
                </Button>
              </div>
            </EmptyState>
          </div>
        ) : (
          <>
            <div className="mt-10 grid gap-5 sm:grid-cols-2 lg:grid-cols-3">
              {wishlist.items.map((product, index) => (
                <ProductCard key={product.id} product={product} index={index} />
              ))}
            </div>
            {wishlist.isGuest && (
              <p className="mt-8 text-[0.75rem] text-ink/55">{t('wishlist.guestNote')}</p>
            )}
          </>
        )}
      </Container>
    </>
  )
}
