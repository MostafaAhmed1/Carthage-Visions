import { useEffect, useState } from 'react'
import { Link, useLocation, useNavigate, useParams } from 'react-router-dom'
import { useTranslation } from 'react-i18next'
import { motion } from 'framer-motion'
import Seo from '../components/layout/Seo'
import Breadcrumbs from '../components/layout/Breadcrumbs'
import Container from '../components/ui/Container'
import EmptyState from '../components/ui/EmptyState'
import Button from '../components/ui/Button'
import WhatsAppButton from '../components/cta/WhatsAppButton'
import OpenNowBadge from '../components/cta/OpenNowBadge'
import ProductMediaViewer from '../components/catalog/ProductMediaViewer'
import ProductSpecifications from '../components/catalog/ProductSpecifications'
import ProductCard from '../components/catalog/ProductCard'
import ProductStickyBar from '../components/catalog/ProductStickyBar'
import AskStrip from '../components/catalog/AskStrip'
import ErrorBoundary from '../components/layout/ErrorBoundary'
import { ArrowIcon } from '../components/ui/Icons'
import { localizedDescription, localizedName } from '../utils/localized'
import shop from '../config/shop'
import { paths, absolute } from '../lib/paths'
import { productBreadcrumbSchema, productSchema } from '../lib/seoSchema'
import { buildWhatsAppLink } from '../lib/whatsapp'
import { formatPrice } from '../utils/currency'
import { track } from '../lib/analytics'
import { useProductDetailQuery } from '../hooks/useProductDetailQuery'
import { useProductsQuery } from '../hooks/useProductsQuery'
import { useCartController } from '../hooks/useCartController'
import { useWishlistController } from '../hooks/useWishlistController'
import { useCartStore } from '../stores/cartStore'
import { toast } from '../stores/toastStore'

export default function ProductDetail() {
  const { categorySlug = '', productSlug = '' } = useParams()
  const location = useLocation()
  const navigate = useNavigate()
  const { t, i18n } = useTranslation()
  const lang = i18n.language === 'en' ? 'en' : 'ar'
  const [quantity, setQuantity] = useState(1)

  const {
    data: product,
    isLoading,
    isError,
    refetch,
  } = useProductDetailQuery(productSlug)
  const { data: relatedData } = useProductsQuery({
    categoryIds: product?.categoryId ? [product.categoryId] : [],
    pageSize: 4,
    enabled: Boolean(product?.categoryId),
  })

  const { addItem } = useCartController()
  const openDrawer = useCartStore((state) => state.openDrawer)
  const { isInWishlist, toggleWishlist } = useWishlistController()

  const canonicalPath =
    product?.categorySlug && product?.slug
      ? paths.product(product.categorySlug, product.slug)
      : null

  useEffect(() => {
    if (canonicalPath && location.pathname !== canonicalPath) {
      navigate(canonicalPath, { replace: true })
    }
  }, [canonicalPath, location.pathname, navigate])

  useEffect(() => {
    if (!product?.id) return
    const base = Number(product.basePrice ?? 0)
    const promo = product.discountedPrice === null ? null : Number(product.discountedPrice)
    track('view_item', {
      source: 'product_detail',
      id: product.id,
      value: promo !== null && promo < base ? promo : base,
      currency: 'OMR',
    })
  }, [product?.id])

  if (isLoading) {
    return (
      <Container className="pb-section pt-[calc(var(--header-h)+4rem)]">
        <div className="grid gap-10 lg:grid-cols-12">
          <div className="h-96 animate-pulse rounded-2xl bg-sand/30 lg:col-span-7" />
          <div className="space-y-4 lg:col-span-5">
            <div className="h-6 w-32 animate-pulse rounded bg-sand/30" />
            <div className="h-10 w-3/4 animate-pulse rounded bg-sand/30" />
            <div className="h-20 w-full animate-pulse rounded bg-sand/30" />
          </div>
        </div>
      </Container>
    )
  }

  if (isError) {
    return (
      <>
        <Seo title={`${t('catalog.loadError')} | ${shop.brand.name[lang]}`} noindex />
        <Container className="pb-section pt-[calc(var(--header-h)+4rem)]">
          <EmptyState
            title={t('catalog.loadError')}
            ctaLabel={t('catalog.category.ask')}
            context={t('wa.contexts.consultation')}
            page={t('wa.pages.product')}
            source="product_error"
          >
            <Button type="button" variant="ghost" size="sm" onClick={() => refetch()}>
              {t('catalog.retry')}
            </Button>
          </EmptyState>
        </Container>
      </>
    )
  }

  if (!product?.id) {
    return (
      <>
        <Seo title={`404 — ${t('catalog.product.notFoundTitle')}`} noindex />
        <Container className="pb-section pt-[calc(var(--header-h)+4rem)]">
          <EmptyState
            title={t('catalog.product.notFoundTitle')}
            body={t('catalog.product.notFoundBody')}
            ctaLabel={t('catalog.category.ask')}
            context={t('wa.contexts.consultation')}
            page={t('wa.pages.products')}
            source="product_unknown"
          >
            <div className="mt-5">
              <Button as={Link} to={paths.products} variant="ghost" size="sm">
                {t('catalog.category.all')}
              </Button>
            </div>
          </EmptyState>
        </Container>
      </>
    )
  }

  const name = localizedName(product, lang)
  const description = localizedDescription(product, lang)
  const categoryName = localizedName(
    { nameAr: product.categoryNameAr, nameEn: product.categoryNameEn, name: product.categoryName },
    lang,
  ) || product.categoryName || ''
  const effectiveCategorySlug = product.categorySlug || categorySlug
  const stockQty = product.stockQuantity ?? 0
  const isAvailable = Boolean(product.isAvailable) && stockQty > 0

  const basePrice = Number(product.basePrice ?? 0)
  const discountedPrice = product.discountedPrice === null ? null : Number(product.discountedPrice)
  const hasDiscount = discountedPrice !== null && discountedPrice < basePrice
  const finalPrice = hasDiscount ? discountedPrice : basePrice

  const productUrl = absolute(canonicalPath || location.pathname, shop.siteUrl)
  const isFavorited = isInWishlist(product.id)
  const images = Array.isArray(product.images) && product.images.length
    ? product.images
    : (product.imageUrls || []).map((path) => ({ filePath: path }))
  const related = (relatedData?.items || []).filter((item) => item.id !== product.id).slice(0, 3)

  const handleAddToCart = async () => {
    await addItem(product, Math.min(quantity, stockQty))
    track('add_to_cart', {
      source: 'product_detail',
      id: product.id,
      value: finalPrice,
      currency: 'OMR',
      quantity: Math.min(quantity, stockQty),
    })
    toast.success(t('catalog.addedToCart', { name }))
    openDrawer()
  }

  const handleBuyNow = async () => {
    await addItem(product, Math.min(quantity, stockQty))
    track('begin_checkout', { source: 'product_detail_buy_now', value: finalPrice, currency: 'OMR' })
    navigate('/checkout')
  }

  const handleToggleWishlist = async () => {
    const added = await toggleWishlist(product.id)
    toast.info(
      added
        ? t('catalog.addedToWishlist', { name })
        : t('catalog.removedFromWishlist', { name })
    )
  }

  // Product inquiry carries the live price and canonical URL — never a cached
  // catalogue snapshot. A zero/absent price stays unpriced instead of "0".
  const inquiryProduct = {
    name,
    price: finalPrice > 0 ? finalPrice : null,
    category: categoryName,
    url: productUrl,
  }

  const whatsappHref = buildWhatsAppLink({
    product: inquiryProduct,
    lang,
    page: `${categoryName} — ${t('nav.products')}`,
  })

  const imagePaths = images
    .map((image) => image?.filePath || image?.fileName || (typeof image === 'string' ? image : ''))
    .filter(Boolean)
  const productJsonLd = productSchema({
    id: product.id,
    name,
    description,
    url: productUrl,
    images: imagePaths,
    price: finalPrice,
    available: isAvailable,
    lang,
  })
  const breadcrumbJsonLd = productBreadcrumbSchema({
    categoryName,
    productName: name,
    categorySlug: effectiveCategorySlug,
    productSlug: product.slug,
    productsLabel: t('nav.products'),
    homeLabel: t('common.home'),
    lang,
  })

  return (
    <>
      <Seo
        title={`${name} | ${shop.brand.name[lang]}`}
        description={description}
        path={canonicalPath || location.pathname}
        image={imagePaths[0] || null}
        jsonLd={[productJsonLd, breadcrumbJsonLd]}
        type="product"
      />

      <article className="bg-ivory">
        <Container className="pb-16 pt-[calc(var(--header-h)+2rem)] md:pb-24">
          <Breadcrumbs
            items={[
              { label: t('common.home'), to: paths.home },
              { label: t('nav.products'), to: paths.products },
              ...(effectiveCategorySlug
                ? [{ label: categoryName || t('nav.products'), to: paths.category(effectiveCategorySlug) }]
                : []),
              { label: name },
            ]}
          />

          <div className="mt-8 grid gap-10 lg:grid-cols-12 lg:gap-14">
            <motion.div
              className="lg:col-span-7"
              initial={{ opacity: 0, y: 16 }}
              animate={{ opacity: 1, y: 0 }}
              transition={{ duration: 0.7, ease: [0.22, 1, 0.36, 1] }}
            >
              <ErrorBoundary
                source="product_media"
                fallback={
                  <div className="grid aspect-[4/3] w-full place-items-center rounded-2xl border border-ink/10 bg-sand/30 px-6 text-center text-xs text-ink/50">
                    {t('catalog.imageUnavailable')}
                  </div>
                }
              >
                <ProductMediaViewer images={images} videos={product.videos} productName={name} />
              </ErrorBoundary>
            </motion.div>

            <div className="lg:col-span-5">
              <div className="lg:sticky lg:top-[calc(var(--header-h)+2rem)]">
                <motion.div
                  initial={{ opacity: 0, y: 16 }}
                  animate={{ opacity: 1, y: 0 }}
                  transition={{ duration: 0.7, delay: 0.06, ease: [0.22, 1, 0.36, 1] }}
                >
                  {categoryName && (
                    <span className="eyebrow inline-block text-ink/60">{categoryName}</span>
                  )}

                  <h1 className="mt-3 text-display-md">{name}</h1>
                  {description && (
                    <p className="mt-4 max-w-prose text-[0.9375rem] leading-relaxed text-ink/70">
                      {description}
                    </p>
                  )}

                  <div className="mt-4 flex items-center gap-2">
                    {isAvailable && stockQty > 5 ? (
                      <span className="inline-flex items-center gap-1.5 text-xs font-medium text-brass-deep">
                        <span className="h-2 w-2 rounded-full bg-brass-deep" />
                        {t('catalog.inStock')}
                      </span>
                    ) : isAvailable ? (
                      <span className="inline-flex items-center gap-1.5 text-xs font-medium text-amber-700">
                        <span className="h-2 w-2 rounded-full bg-amber-600" />
                        {t('catalog.lowStock', { count: stockQty })}
                      </span>
                    ) : (
                      <span className="inline-flex items-center gap-1.5 text-xs font-medium text-terracotta">
                        <span className="h-2 w-2 rounded-full bg-terracotta" />
                        {t('catalog.outOfStock')}
                      </span>
                    )}
                  </div>

                  <div className="mt-6 flex items-baseline gap-3 border-t border-ink/10 pt-5">
                    <span dir="ltr" className="font-display text-[1.75rem] leading-none text-ink">
                      {finalPrice ? formatPrice(finalPrice, lang) : t('catalog.product.requestPrice')}
                    </span>
                    {hasDiscount && (
                      <span dir="ltr" className="text-sm text-ink/40 line-through">
                        {formatPrice(basePrice, lang)}
                      </span>
                    )}
                  </div>

                  <div className="mt-6 space-y-3">
                    {isAvailable && (
                      <div className="flex items-center gap-3">
                        <span className="text-xs text-ink/75">{t('catalog.quantity')}:</span>
                        <div className="flex items-center rounded-lg border border-ink/15 bg-white/70">
                          <button
                            type="button"
                            onClick={() => setQuantity(Math.max(1, quantity - 1))}
                            className="px-3 py-1.5 text-xs font-medium text-ink/70 hover:text-ink"
                          >
                            −
                          </button>
                          <span dir="ltr" className="w-8 text-center text-xs font-semibold text-ink">
                            {quantity}
                          </span>
                          <button
                            type="button"
                            onClick={() => setQuantity(Math.min(stockQty, quantity + 1))}
                            className="px-3 py-1.5 text-xs font-medium text-ink/70 hover:text-ink"
                          >
                            +
                          </button>
                        </div>
                      </div>
                    )}

                    <div className="grid grid-cols-2 gap-3 pt-2">
                      <button
                        type="button"
                        onClick={handleAddToCart}
                        disabled={!isAvailable}
                        className="rounded-lg bg-ink py-3 text-center text-xs font-medium text-ivory transition hover:bg-ink/90 disabled:opacity-40"
                      >
                        {t('catalog.addToCart')}
                      </button>
                      <button
                        type="button"
                        onClick={handleBuyNow}
                        disabled={!isAvailable}
                        className="rounded-lg border border-ink bg-transparent py-3 text-center text-xs font-medium text-ink transition hover:bg-ink/5 disabled:opacity-40"
                      >
                        {t('catalog.buyNow')}
                      </button>
                    </div>

                    <div className="flex items-center gap-3 pt-1">
                      <button
                        type="button"
                        onClick={handleToggleWishlist}
                        className="flex flex-1 items-center justify-center gap-2 rounded-lg border border-ink/15 py-2.5 text-xs text-ink/80 transition hover:bg-sand/30"
                      >
                        <svg
                          className={`h-4 w-4 ${isFavorited ? 'fill-terracotta text-terracotta' : ''}`}
                          fill="none"
                          viewBox="0 0 24 24"
                          stroke="currentColor"
                        >
                          <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={1.75} d="M4.318 6.318a4.5 4.5 0 000 6.364L12 20.364l7.682-7.682a4.5 4.5 0 00-6.364-6.364L12 7.636l-1.318-1.318a4.5 4.5 0 00-6.364 0z" />
                        </svg>
                        <span>{t('catalog.wishlist')}</span>
                      </button>

                      <WhatsAppButton
                        source="product_detail"
                        context={name}
                        label={t('catalog.product.ask')}
                        product={inquiryProduct}
                        page={t('wa.pages.product')}
                        size="md"
                        className="flex-1"
                      />
                    </div>
                  </div>

                  <div className="mt-6 flex flex-wrap items-center gap-x-4 gap-y-2">
                    <OpenNowBadge />
                    <span className="h-3 w-px bg-ink/15" aria-hidden="true" />
                    <span className="text-[0.75rem] text-ink/65">{t('common.freeSurvey')}</span>
                  </div>

                  {product.specifications?.length > 0 && (
                    <ErrorBoundary source="product_specifications" fallback={null}>
                      <ProductSpecifications specifications={product.specifications} />
                    </ErrorBoundary>
                  )}
                </motion.div>
              </div>
            </div>
          </div>

          {related.length > 0 && (
            <section aria-labelledby="related" className="mt-16 border-t border-ink/10 pt-12">
              <div className="mb-7 flex flex-wrap items-end justify-between gap-4">
                <h2 id="related" className="text-display-sm">
                  {t('catalog.product.related')}
                </h2>
                <Link
                  to={paths.category(effectiveCategorySlug)}
                  className="inline-flex items-center gap-1.5 text-[0.8125rem] font-medium text-ink/60 transition-colors hover:text-ink"
                >
                  {t('catalog.product.back', { category: categoryName })}
                  <ArrowIcon className="h-3.5 w-3.5 rtl:-scale-x-100" />
                </Link>
              </div>
              <div className="grid gap-5 sm:grid-cols-2 lg:grid-cols-3">
                {related.map((item, index) => (
                  <ProductCard key={item.id || item.slug} product={item} index={index} />
                ))}
              </div>
            </section>
          )}

          <AskStrip
            className="mt-16"
            title={t('catalog.product.relatedCta')}
            body={t('catalog.products.stripBody')}
            context={`${name} — ${t('wa.contexts.consultation')}`}
            page={t('wa.pages.product')}
            source="product_strip"
          />
        </Container>
      </article>

      <ProductStickyBar whatsappHref={whatsappHref} context={name} />
    </>
  )
}
