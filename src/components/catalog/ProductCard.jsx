import { motion } from 'framer-motion'
import { Link } from 'react-router-dom'
import { useTranslation } from 'react-i18next'
import ApiImage from '../ui/ApiImage'
import { ArrowIcon } from '../ui/Icons'
import { formatPrice } from '../../utils/currency'
import { effectivePrice } from '../../utils/pricing'
import { localizedName, localizedDescription, productHref } from '../../utils/localized'
import { useCartController } from '../../hooks/useCartController'
import { useWishlistController } from '../../hooks/useWishlistController'
import { useCartStore } from '../../stores/cartStore'
import { toast } from '../../stores/toastStore'

export default function ProductCard({ product, index = 0, categorySlug }) {
  const { t, i18n } = useTranslation()
  const lang = i18n.language === 'en' ? 'en' : 'ar'

  const { addItem } = useCartController()
  const openDrawer = useCartStore((state) => state.openDrawer)
  const { isInWishlist, toggleWishlist } = useWishlistController()

  const productId = product.id
  const productName = localizedName(product, lang)
  const productSummary = localizedDescription(product, lang)
  const href = productHref(product, categorySlug)

  const basePrice = Number(product.basePrice ?? 0)
  const discountedPrice = product.discountedPrice === null || product.discountedPrice === undefined
    ? null
    : Number(product.discountedPrice)
  const hasDiscount = discountedPrice !== null && discountedPrice < basePrice
  const finalPrice = effectivePrice(product)

  const apiImagePath =
    product.imageUrls?.[0] || product.images?.[0]?.filePath || product.productImage || ''
  const isFavorited = isInWishlist(productId)

  const handleAddToCart = async (e) => {
    e.preventDefault()
    e.stopPropagation()
    await addItem(product, 1)
    toast.success(t('catalog.addedToCart', { name: productName }))
    openDrawer()
  }

  const handleToggleWishlist = async (e) => {
    e.preventDefault()
    e.stopPropagation()
    const added = await toggleWishlist(productId)
    toast.info(
      added
        ? t('catalog.addedToWishlist', { name: productName })
        : t('catalog.removedFromWishlist', { name: productName })
    )
  }

  return (
    <motion.article
      initial={{ opacity: 0, y: 18 }}
      whileInView={{ opacity: 1, y: 0 }}
      viewport={{ once: true, margin: '-40px' }}
      transition={{ duration: 0.6, delay: Math.min(index * 0.06, 0.24), ease: [0.22, 1, 0.36, 1] }}
      className="group"
    >
      <Link
        to={href}
        className="flex h-full flex-col overflow-hidden rounded-card border border-ink/10 bg-ivory transition-colors duration-300 hover:border-ink/25"
      >
        <div className="relative aspect-[4/5] overflow-hidden bg-sand/40">
          {apiImagePath ? (
            <ApiImage
              src={apiImagePath}
              alt={productName}
              className="h-full w-full object-cover transition-transform duration-[900ms] ease-calm group-hover:scale-[1.035]"
            />
          ) : (
            <div className="flex h-full w-full items-center justify-center px-4 text-center text-xs text-ink/40">
              {t('catalog.imageUnavailable')}
            </div>
          )}

          <div className="absolute start-3 top-3 flex flex-col gap-1.5">
            {hasDiscount && (
              <span className="rounded-full bg-terracotta px-2.5 py-0.5 text-[10px] font-semibold text-ivory">
                {t('catalog.saleBadge')}
              </span>
            )}
            {product.stockQuantity <= 0 && (
              <span className="rounded-full bg-ink/75 px-2.5 py-0.5 text-[10px] font-semibold text-ivory">
                {t('catalog.outOfStock')}
              </span>
            )}
          </div>

          <button
            type="button"
            onClick={handleToggleWishlist}
            aria-label={t('catalog.wishlist')}
            className="absolute end-3 top-3 grid h-8 w-8 place-items-center rounded-full bg-ivory/80 text-ink/70 backdrop-blur-sm transition hover:bg-ivory hover:text-terracotta"
          >
            <svg
              className={`h-4 w-4 ${isFavorited ? 'fill-terracotta text-terracotta' : ''}`}
              fill="none"
              viewBox="0 0 24 24"
              stroke="currentColor"
            >
              <path
                strokeLinecap="round"
                strokeLinejoin="round"
                strokeWidth={1.75}
                d="M4.318 6.318a4.5 4.5 0 000 6.364L12 20.364l7.682-7.682a4.5 4.5 0 00-6.364-6.364L12 7.636l-1.318-1.318a4.5 4.5 0 00-6.364 0z"
              />
            </svg>
          </button>
        </div>

        <div className="flex flex-1 flex-col p-5">
          <h3 className="font-body text-[1rem] font-medium leading-snug text-ink">{productName}</h3>
          {productSummary && (
            <p className="mt-2 flex-1 text-[0.8125rem] leading-relaxed text-ink/65 line-clamp-2">
              {productSummary}
            </p>
          )}

          <div className="mt-4 flex items-center justify-between gap-3 border-t border-ink/10 pt-3">
            <div className="flex flex-col">
              <span dir="ltr" className="text-[0.8125rem] font-semibold text-ink">
                {finalPrice ? formatPrice(finalPrice, lang) : t('catalog.product.requestPrice')}
              </span>
              {hasDiscount && (
                <span dir="ltr" className="text-[10px] text-ink/40 line-through">
                  {formatPrice(basePrice, lang)}
                </span>
              )}
            </div>

            <div className="flex items-center gap-2">
              <button
                type="button"
                onClick={handleAddToCart}
                disabled={!product.isAvailable || product.stockQuantity <= 0}
                className="rounded-lg bg-ink/5 p-2 text-ink/80 transition hover:bg-ink hover:text-ivory disabled:opacity-30"
                aria-label={t('catalog.addToCart')}
              >
                <svg className="h-4 w-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={1.75} d="M16 11V7a4 4 0 00-8 0v4M5 9h14l1 12H4L5 9z" />
                </svg>
              </button>
              <span className="inline-flex items-center gap-1 text-[0.75rem] font-medium text-ink/60 transition-colors group-hover:text-ink">
                <ArrowIcon className="h-3.5 w-3.5 transition-transform duration-300 group-hover:translate-x-0.5 rtl:group-hover:-translate-x-0.5" />
              </span>
            </div>
          </div>
        </div>
      </Link>
    </motion.article>
  )
}
