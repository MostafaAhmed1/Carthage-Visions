import { Link, useParams } from 'react-router-dom'
import { useTranslation } from 'react-i18next'
import Seo from '../components/layout/Seo'
import PageHeader from '../components/layout/PageHeader'
import Breadcrumbs from '../components/layout/Breadcrumbs'
import Container from '../components/ui/Container'
import Button from '../components/ui/Button'
import EmptyState from '../components/ui/EmptyState'
import WhatsAppButton from '../components/cta/WhatsAppButton'
import ProductCard from '../components/catalog/ProductCard'
import AskStrip from '../components/catalog/AskStrip'
import { useCategoriesQuery } from '../hooks/useCategoriesQuery'
import { useCategoryBySlugQuery } from '../hooks/useCategoryBySlugQuery'
import { useProductsQuery } from '../hooks/useProductsQuery'
import { localizedDescription, localizedName } from '../utils/localized'
import { paths } from '../lib/paths'
import { collectionSchema, productBreadcrumbSchema } from '../lib/seoSchema'
import shop from '../config/shop'

export default function ProductCategory() {
  const params = useParams()
  const categorySlug = params.categorySlug || params.legacyParam || ''
  const { t, i18n } = useTranslation()
  const lang = i18n.language === 'en' ? 'en' : 'ar'

  const {
    data: category,
    isLoading: isCategoryLoading,
    isError: isCategoryError,
    refetch: refetchCategory,
  } = useCategoryBySlugQuery(categorySlug)
  const { data: categories = [] } = useCategoriesQuery()
  const {
    data: productData,
    isLoading: areProductsLoading,
    isError: areProductsError,
    refetch: refetchProducts,
  } = useProductsQuery(
    { categoryIds: category?.id ? [category.id] : [], pageSize: 24, enabled: Boolean(category?.id) },
  )

  const categoryName = localizedName(category, lang)
  const categoryDescription = localizedDescription(category, lang)
  const items = productData?.items || []

  if (isCategoryLoading || (category?.id && areProductsLoading)) {
    return (
      <Container className="pb-section pt-[calc(var(--header-h)+5rem)]">
        <div className="h-10 w-1/3 animate-pulse rounded bg-sand/30" />
        <div className="mt-10 grid gap-5 sm:grid-cols-2 lg:grid-cols-3">
          {[1, 2, 3, 4, 5, 6].map((n) => (
            <div key={n} className="h-80 animate-pulse rounded-card bg-sand/30" />
          ))}
        </div>
      </Container>
    )
  }

  if (isCategoryError || areProductsError) {
    return (
      <>
        <Seo title={`${t('catalog.loadError')} | ${shop.brand.name[lang]}`} noindex />
        <Container className="pb-section pt-[calc(var(--header-h)+5rem)]">
          <EmptyState
            title={t('catalog.loadError')}
            ctaLabel={t('catalog.category.ask')}
            context={t('wa.contexts.consultation')}
            page={t('wa.pages.products')}
            source="category_error"
          >
            <Button
              type="button"
              variant="ghost"
              size="sm"
              onClick={() => (isCategoryError ? refetchCategory() : refetchProducts())}
            >
              {t('catalog.retry')}
            </Button>
          </EmptyState>
        </Container>
      </>
    )
  }

  if (!category?.id) {
    return (
      <>
        <Seo title={`404 — ${t('catalog.category.emptyTitle')}`} path={paths.category(categorySlug)} noindex />
        <PageHeader
          breadcrumbs={
            <Breadcrumbs
              items={[
                { label: t('common.home'), to: paths.home },
                { label: t('nav.products'), to: paths.products },
                { label: t('catalog.category.emptyTitle') },
              ]}
            />
          }
          eyebrow={t('catalog.products.eyebrow')}
          title={t('catalog.category.emptyTitle')}
        />
        <Container className="pb-section">
          <EmptyState
            title={t('catalog.category.emptyTitle')}
            body={t('catalog.category.emptyBody')}
            whatsappHint={t('catalog.emptyWhatsapp')}
            ctaLabel={t('catalog.category.emptyCta')}
            context={t('wa.contexts.consultation')}
            source="category_unknown"
          />
        </Container>
      </>
    )
  }

  const collectionJsonLd = collectionSchema({
    name: categoryName,
    description: categoryDescription,
    url: `${shop.siteUrl}${paths.category(category.slug)}`,
    items: items.map((product) => ({
      ...product,
      localizedName: localizedName(product, lang),
    })),
    lang,
  })
  const breadcrumbJsonLd = productBreadcrumbSchema({
    categoryName,
    categorySlug: category.slug,
    productsLabel: t('nav.products'),
    homeLabel: t('common.home'),
    lang,
  })

  const siblings = categories.filter(
    (item) => item.id !== category.id && item.parentCategoryId === category.parentCategoryId,
  )

  return (
    <>
      <Seo
        title={`${categoryName} — ${t('nav.products')} | ${shop.brand.name[lang]}`}
        description={categoryDescription}
        path={paths.category(category.slug)}
        jsonLd={[collectionJsonLd, breadcrumbJsonLd]}
      />

      <PageHeader
        breadcrumbs={
          <Breadcrumbs
            items={[
              { label: t('common.home'), to: paths.home },
              { label: t('nav.products'), to: paths.products },
              { label: categoryName },
            ]}
          />
        }
        eyebrow={t('catalog.products.eyebrow')}
        title={categoryName}
        lede={categoryDescription}
        aside={
          <WhatsAppButton
            source="category_header"
            context={`${categoryName} — ${t('wa.contexts.consultation')}`}
            page={t('wa.pages.products')}
            label={t('common.whatsappUs')}
          />
        }
      >
        {siblings.length > 0 && (
          <nav
            aria-label={t('catalog.category.all')}
            className="mt-10 flex flex-wrap gap-x-6 gap-y-2 border-t border-ink/10 pt-5"
          >
            <Link
              to={paths.products}
              className="text-[0.8125rem] font-medium text-ink/65 transition-colors hover:text-ink"
            >
              {t('catalog.category.all')}
            </Link>
            {siblings.map((item) => (
              <Link
                key={item.id || item.slug}
                to={paths.category(item.slug)}
                className="text-[0.8125rem] text-ink/65 transition-colors hover:text-ink"
              >
                {localizedName(item, lang)}
              </Link>
            ))}
          </nav>
        )}
      </PageHeader>

      <Container className="pb-section">
        <div className="flex items-center justify-between gap-4 pb-7">
          <p className="text-[0.75rem] uppercase tracking-[0.14em] text-ink/60">
            {t('catalog.category.items', { count: productData?.totalCount || items.length })}
          </p>
        </div>

        {items.length ? (
          <div className="grid gap-5 sm:grid-cols-2 lg:grid-cols-3">
            {items.map((product, index) => (
              <ProductCard
                key={product.id || product.slug}
                product={product}
                index={index}
                categorySlug={product.categorySlug || category.slug}
              />
            ))}
          </div>
        ) : (
          <EmptyState
            title={t('catalog.category.emptyTitle')}
            body={t('catalog.category.emptyBody')}
            whatsappHint={t('catalog.emptyWhatsapp')}
            ctaLabel={t('catalog.category.emptyCta')}
            context={`${categoryName} — ${t('wa.contexts.consultation')}`}
            page={t('wa.pages.products')}
            source="category_empty"
          />
        )}

        <AskStrip
          className="mt-16"
          title={t('catalog.products.stripTitle')}
          body={t('catalog.products.stripBody')}
          context={`${categoryName} — ${t('wa.contexts.consultation')}`}
          page={t('wa.pages.products')}
          source="category_strip"
        />
      </Container>
    </>
  )
}
