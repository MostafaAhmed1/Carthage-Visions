import { useMemo, useState } from 'react'
import { useSearchParams } from 'react-router-dom'
import { useTranslation } from 'react-i18next'
import Seo from '../components/layout/Seo'
import PageHeader from '../components/layout/PageHeader'
import Breadcrumbs from '../components/layout/Breadcrumbs'
import Container from '../components/ui/Container'
import Button from '../components/ui/Button'
import FilterChips from '../components/ui/FilterChips'
import EmptyState from '../components/ui/EmptyState'
import WhatsAppButton from '../components/cta/WhatsAppButton'
import CategoryCard from '../components/catalog/CategoryCard'
import ProductCard from '../components/catalog/ProductCard'
import ProductFilters from '../components/catalog/ProductFilters'
import ProductSearch from '../components/catalog/ProductSearch'
import AskStrip from '../components/catalog/AskStrip'
import { useCategoriesQuery } from '../hooks/useCategoriesQuery'
import { useProductsQuery } from '../hooks/useProductsQuery'
import { localizedName } from '../utils/localized'
import { paths } from '../lib/paths'
import { collectionSchema } from '../lib/seoSchema'
import shop from '../config/shop'

function collectFamilyIds(category, byId) {
  const ids = [category.id]
  const children = byId.get(category.id)?.subCategories || []
  children.forEach((child) => {
    if (child.id) ids.push(...collectFamilyIds(child, byId))
  })
  return ids
}

export default function Products() {
  const { t, i18n } = useTranslation()
  const lang = i18n.language === 'en' ? 'en' : 'ar'
  const [searchParams, setSearchParams] = useSearchParams()
  const [family, setFamily] = useState('all')
  const [isMobileFilterOpen, setIsMobileFilterOpen] = useState(false)

  const searchTerm = searchParams.get('q') || ''
  const categoryIdParam = searchParams.get('categoryId') || ''
  const minPrice = searchParams.get('min') !== null ? Number(searchParams.get('min')) : undefined
  const maxPrice = searchParams.get('max') !== null ? Number(searchParams.get('max')) : undefined
  const inStock = searchParams.get('inStock') === 'true'
  const hasDiscount = searchParams.get('discount') === 'true'
  const sortBy = searchParams.get('sort') || ''
  const ascending = searchParams.get('asc') === 'true'
  const pageIndex = Math.max(1, Number(searchParams.get('page')) || 1)

  const activeFilters = useMemo(
    () => ({
      searchTerm,
      categoryIds: categoryIdParam ? categoryIdParam.split(',') : [],
      minPrice,
      maxPrice,
      inStock,
      hasDiscount,
      sortBy,
      ascending,
      pageIndex,
    }),
    [searchTerm, categoryIdParam, minPrice, maxPrice, inStock, hasDiscount, sortBy, ascending, pageIndex]
  )

  const {
    data: categories = [],
    isLoading: isCategoriesLoading,
    isError: isCategoriesError,
    refetch: refetchCategories,
  } = useCategoriesQuery()
  const {
    data: productData,
    isLoading: isProductsLoading,
    isError: isProductsError,
    refetch: refetchProducts,
  } = useProductsQuery(activeFilters)

  const isListingMode = Boolean(
    searchTerm || categoryIdParam || minPrice !== undefined || maxPrice !== undefined || inStock || hasDiscount || sortBy
  )

  const familyData = useMemo(() => {
    const byId = new Map(categories.filter((category) => category.id).map((category) => [category.id, category]))
    const roots = categories.filter((category) => !category.parentCategoryId)
    return {
      byId,
      roots,
      options: [
        { value: 'all', label: t('catalog.products.families.all'), count: categories.length },
        ...roots.map((root) => ({
          value: root.id,
          label: localizedName(root, lang),
          count: collectFamilyIds(root, byId).length,
        })),
      ],
    }
  }, [categories, lang, t])

  const visibleCategories = useMemo(() => {
    if (family === 'all') return categories
    const root = familyData.byId.get(family)
    if (!root) return []
    return [root, ...root.subCategories || []]
  }, [categories, family, familyData])

  const products = productData?.items || []

  const updateFilters = (newFilters) => {
    const nextParams = new URLSearchParams()
    if (newFilters.searchTerm) nextParams.set('q', newFilters.searchTerm)
    if (newFilters.categoryIds?.length) {
      const cats = Array.isArray(newFilters.categoryIds)
        ? newFilters.categoryIds.join(',')
        : newFilters.categoryIds
      nextParams.set('categoryId', cats)
    }
    if (newFilters.minPrice !== undefined) nextParams.set('min', String(newFilters.minPrice))
    if (newFilters.maxPrice !== undefined) nextParams.set('max', String(newFilters.maxPrice))
    if (newFilters.inStock) nextParams.set('inStock', 'true')
    if (newFilters.hasDiscount) nextParams.set('discount', 'true')
    if (newFilters.sortBy) nextParams.set('sort', newFilters.sortBy)
    if (newFilters.ascending) nextParams.set('asc', 'true')
    if (newFilters.pageIndex && newFilters.pageIndex > 1) nextParams.set('page', String(newFilters.pageIndex))

    setSearchParams(nextParams)
  }

  const handleResetFilters = () => setSearchParams(new URLSearchParams())

  // Canonical stays on /products to avoid indexable filter permutations; the
  // CollectionPage describes the exact live result set currently on screen.
  const query = searchParams.toString()
  const listingJsonLd = collectionSchema({
    name: isListingMode ? t('catalog.products.eyebrow') : t('nav.products'),
    description: t('catalog.products.lede'),
    url: `${shop.siteUrl}${paths.products}${query ? `?${query}` : ''}`,
    items: products.map((product) => ({
      ...product,
      localizedName: localizedName(product, lang),
    })),
    lang,
  })

  return (
    <>
      <Seo
        title={
          lang === 'ar'
            ? 'الأجهزة — كاميرات مراقبة وأنظمة أمن | قرطاج فيجن'
            : 'Equipment — cameras, recorders and access | Carthage Visions'
        }
        description={t('catalog.products.lede')}
        path={paths.products}
        jsonLd={listingJsonLd}
      />

      <PageHeader
        breadcrumbs={
          <Breadcrumbs items={[{ label: t('common.home'), to: paths.home }, { label: t('nav.products') }]} />
        }
        eyebrow={t('catalog.products.eyebrow')}
        title={t('catalog.products.title')}
        lede={t('catalog.products.lede')}
        aside={
          <WhatsAppButton
            source="products_header"
            context={t('wa.contexts.consultation')}
            page={t('wa.pages.products')}
            label={t('common.requestQuote')}
          />
        }
      />

      <Container className="pb-section">
        <div className="mb-8 flex flex-col gap-4 border-b border-ink/10 pb-6 sm:flex-row sm:items-center sm:justify-between">
          <ProductSearch
            value={searchTerm}
            onChange={(term) => updateFilters({ ...activeFilters, searchTerm: term, pageIndex: 1 })}
          />

          <div className="flex items-center gap-3">
            <button
              type="button"
              onClick={() => setIsMobileFilterOpen(true)}
              className="flex items-center gap-2 rounded-full border border-ink/15 bg-white/70 px-4 py-2 text-xs font-medium text-ink transition hover:border-ink/30 lg:hidden"
            >
              <svg className="h-4 w-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M3 4a1 1 0 011-1h16a1 1 0 011 1v2.586a1 1 0 01-.293.707l-6.414 6.414a1 1 0 00-.293.707V17l-4 4v-6.586a1 1 0 00-.293-.707L3.293 7.293A1 1 0 013 6.586V4z" />
              </svg>
              {t('catalog.filterTitle')}
            </button>

            {isListingMode && (
              <button
                type="button"
                onClick={handleResetFilters}
                className="text-xs text-terracotta hover:underline"
              >
                {t('catalog.clearFilters')}
              </button>
            )}
          </div>
        </div>

        {isListingMode ? (
          <div className="flex items-start gap-8">
            <div className="hidden lg:block">
              <ProductFilters
                filters={activeFilters}
                onChange={updateFilters}
                onReset={handleResetFilters}
                totalResults={productData?.totalCount || 0}
              />
            </div>

            <div className="flex-1">
              {isProductsLoading ? (
                <div className="grid gap-5 sm:grid-cols-2 lg:grid-cols-3">
                  {[1, 2, 3, 4, 5, 6].map((n) => (
                    <div key={n} className="h-80 animate-pulse rounded-card bg-sand/30" />
                  ))}
                </div>
              ) : isProductsError ? (
                <LoadError onRetry={() => refetchProducts()} />
              ) : products.length > 0 ? (
                <>
                  <div className="grid gap-5 sm:grid-cols-2 lg:grid-cols-3">
                    {products.map((product, index) => (
                      <ProductCard key={product.id || product.slug} product={product} index={index} />
                    ))}
                  </div>

                  {productData?.totalPages > 1 && (
                    <div className="mt-12 flex items-center justify-center gap-2">
                      <button
                        type="button"
                        disabled={!productData.hasPreviousPage}
                        onClick={() => updateFilters({ ...activeFilters, pageIndex: pageIndex - 1 })}
                        className="rounded-lg border border-ink/15 px-3 py-1.5 text-xs font-medium text-ink transition hover:bg-sand/30 disabled:opacity-40"
                      >
                        {t('catalog.pagination.previous')}
                      </button>
                      <span className="px-3 text-xs text-ink/70">
                        {pageIndex} / {productData.totalPages}
                      </span>
                      <button
                        type="button"
                        disabled={!productData.hasNextPage}
                        onClick={() => updateFilters({ ...activeFilters, pageIndex: pageIndex + 1 })}
                        className="rounded-lg border border-ink/15 px-3 py-1.5 text-xs font-medium text-ink transition hover:bg-sand/30 disabled:opacity-40"
                      >
                        {t('catalog.pagination.next')}
                      </button>
                    </div>
                  )}
                </>
              ) : (
                <EmptyState
                  title={t('catalog.products.emptyTitle')}
                  body={t('catalog.products.emptyBody')}
                  whatsappHint={t('catalog.emptyWhatsapp')}
                  ctaLabel={t('catalog.products.emptyCta')}
                  context={t('wa.contexts.consultation')}
                  page={t('wa.pages.products')}
                  source="products_empty"
                />
              )}
            </div>
          </div>
        ) : (
          <>
            <div className="flex flex-col gap-5 border-b border-ink/10 pb-8 md:flex-row md:items-center md:justify-between">
              <FilterChips
                label={t('catalog.products.filterLabel')}
                options={familyData.options}
                value={family}
                onChange={setFamily}
              />
              <p className="text-[0.75rem] text-ink/60">
                {t('catalog.products.itemsCount', { count: visibleCategories.length })}
              </p>
            </div>

            {isCategoriesLoading ? (
              <div className="mt-10 grid gap-5 sm:grid-cols-2 lg:grid-cols-3">
                {[1, 2, 3].map((n) => (
                  <div key={n} className="h-80 animate-pulse rounded-card bg-sand/30" />
                ))}
              </div>
            ) : isCategoriesError ? (
              <div className="mt-10">
                <LoadError onRetry={() => refetchCategories()} />
              </div>
            ) : visibleCategories.length ? (
              <div className="mt-10 grid gap-5 sm:grid-cols-2 lg:grid-cols-3">
                {visibleCategories.map((category, index) => (
                  <CategoryCard
                    key={category.id || category.slug}
                    category={category}
                    familyLabel={localizedName(familyData.byId.get(family), lang) || undefined}
                    index={index}
                  />
                ))}
              </div>
            ) : (
              <div className="mt-10">
                <EmptyState
                  title={t('catalog.category.emptyTitle')}
                  body={t('catalog.category.emptyBody')}
                  whatsappHint={t('catalog.emptyWhatsapp')}
                  ctaLabel={t('catalog.category.emptyCta')}
                  context={t('wa.contexts.consultation')}
                  page={t('wa.pages.products')}
                  source="categories_empty"
                />
              </div>
            )}
          </>
        )}

        {isMobileFilterOpen && (
          <ProductFilters
            filters={activeFilters}
            onChange={updateFilters}
            onReset={handleResetFilters}
            totalResults={productData?.totalCount || 0}
            isMobileDrawer
            onClose={() => setIsMobileFilterOpen(false)}
          />
        )}

        <AskStrip
          className="mt-16"
          title={t('catalog.products.stripTitle')}
          body={t('catalog.products.stripBody')}
          context={t('wa.contexts.consultation')}
          page={t('wa.pages.products')}
          source="products_strip"
        />
      </Container>
    </>
  )
}

function LoadError({ onRetry }) {
  const { t } = useTranslation()
  return (
    <EmptyState
      title={t('catalog.loadError')}
      ctaLabel={t('catalog.category.ask')}
      context={t('wa.contexts.consultation')}
      page={t('wa.pages.products')}
      source="catalog_error"
    >
      <Button type="button" variant="ghost" size="sm" onClick={onRetry}>
        {t('catalog.retry')}
      </Button>
    </EmptyState>
  )
}
