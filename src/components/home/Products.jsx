import { Link } from 'react-router-dom'
import { useTranslation } from 'react-i18next'
import Section from '../ui/Section'
import Button from '../ui/Button'
import ProductCard from '../catalog/ProductCard'
import EmptyState from '../ui/EmptyState'
import { ArrowIcon } from '../ui/Icons'
import { paths } from '../../lib/paths'
import { useMainCategoriesWithProducts } from '../../hooks/useMainCategoriesWithProducts'

/** Live catalogue picks from /api/Category/mainWithProducts/{count}. */
export default function Products() {
  const { t } = useTranslation()
  const { data: categories = [], isLoading, isError, refetch } = useMainCategoriesWithProducts(4)

  const products = categories
    .flatMap((category) =>
      (category.products || []).map((product) => ({
        ...product,
        categorySlug: product.categorySlug || category.slug,
      }))
    )
    .slice(0, 4)

  return (
    <Section
      id="products"
      tone="sand"
      eyebrow={t('products.eyebrow')}
      title={t('products.title')}
      lede={t('products.lede')}
      className="scroll-mt-header"
      action={
        <Button
          as={Link}
          to={paths.products}
          variant="outline"
          size="sm"
          iconEnd={<ArrowIcon className="h-4 w-4 rtl:-scale-x-100" />}
        >
          {t('catalog.products.view')}
        </Button>
      }
    >
      {isLoading ? (
        <div className="grid grid-cols-2 gap-4 md:grid-cols-4 md:gap-5">
          {[0, 1, 2, 3].map((key) => (
            <div key={key} className="aspect-[4/5] animate-pulse rounded-card bg-ivory/60" />
          ))}
        </div>
      ) : isError ? (
        <EmptyState
          title={t('catalog.loadError')}
          ctaLabel={t('common.whatsapp')}
          context={t('wa.contexts.consultation')}
          page={t('nav.products')}
          source="home_products_error"
        >
          <Button type="button" variant="outline" size="sm" onClick={refetch}>
            {t('catalog.retry')}
          </Button>
        </EmptyState>
      ) : products.length === 0 ? (
        <EmptyState
          title={t('catalog.products.emptyTitle')}
          body={t('catalog.products.emptyBody')}
          ctaLabel={t('common.whatsapp')}
          context={t('wa.contexts.consultation')}
          page={t('nav.products')}
          source="home_products_empty"
        />
      ) : (
        <div className="grid grid-cols-2 gap-4 md:grid-cols-4 md:gap-5">
          {products.map((product, index) => (
            <ProductCard key={product.id || product.slug} product={product} index={index} />
          ))}
        </div>
      )}

      <p className="mt-8 text-[0.75rem] text-ink/65">{t('products.pricesNote')}</p>
    </Section>
  )
}
