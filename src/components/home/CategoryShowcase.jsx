import { useMemo } from 'react'
import { Link } from 'react-router-dom'
import { motion } from 'framer-motion'
import { useTranslation } from 'react-i18next'
import Section from '../ui/Section'
import Button from '../ui/Button'
import ApiImage from '../ui/ApiImage'
import EmptyState from '../ui/EmptyState'
import { ArrowIcon, CameraIcon } from '../ui/Icons'
import { useCategoriesQuery } from '../../hooks/useCategoriesQuery'
import { localizedName } from '../../utils/localized'
import { paths } from '../../lib/paths'

const CARD_MOTION = {
  initial: { opacity: 0, y: 18 },
  whileInView: { opacity: 1, y: 0 },
  viewport: { once: true, margin: '-50px' },
}

/** Live top-level categories — the first step into the catalogue. */
export default function CategoryShowcase() {
  const { t, i18n } = useTranslation()
  const lang = i18n.language === 'en' ? 'en' : 'ar'
  const { data: categories = [], isLoading, isError, refetch } = useCategoriesQuery()

  const mainCategories = useMemo(
    () => categories.filter((category) => !category.parentCategoryId).slice(0, 6),
    [categories]
  )

  return (
    <Section
      id="categories"
      eyebrow={t('storefront.categories.eyebrow')}
      title={t('storefront.categories.title')}
      lede={t('storefront.categories.lede')}
      className="scroll-mt-header"
      action={
        <Button
          as={Link}
          to={paths.products}
          variant="outline"
          size="sm"
          iconEnd={<ArrowIcon className="h-4 w-4 rtl:-scale-x-100" />}
        >
          {t('storefront.categories.viewAll')}
        </Button>
      }
    >
      {isLoading ? (
        <div className="grid grid-cols-2 gap-3 sm:gap-4 lg:grid-cols-3">
          {[0, 1, 2, 3, 4, 5].map((key) => (
            <div key={key} className="aspect-[4/3] animate-pulse rounded-card bg-sand/40" />
          ))}
        </div>
      ) : isError ? (
        <EmptyState
          title={t('catalog.loadError')}
          ctaLabel={t('common.whatsapp')}
          context={t('wa.contexts.consultation')}
          page={t('nav.products')}
          source="home_categories_error"
        >
          <Button type="button" variant="outline" size="sm" onClick={() => refetch()}>
            {t('catalog.retry')}
          </Button>
        </EmptyState>
      ) : mainCategories.length === 0 ? (
        <EmptyState
          title={t('catalog.products.emptyTitle')}
          body={t('catalog.products.emptyBody')}
          ctaLabel={t('common.whatsapp')}
          context={t('wa.contexts.consultation')}
          page={t('nav.products')}
          source="home_categories_empty"
        />
      ) : (
        <div className="grid grid-cols-2 gap-3 sm:gap-4 lg:grid-cols-3">
          {mainCategories.map((category, index) => {
            const name = localizedName(category, lang)
            const imagePath =
              category.image?.filePath || category.image?.fileName || category.imageUrls?.[0] || ''
            const href = category.slug ? paths.category(category.slug) : paths.products

            return (
              <motion.article
                key={category.id || category.slug || name}
                {...CARD_MOTION}
                transition={{ duration: 0.65, delay: Math.min(index * 0.05, 0.2), ease: [0.22, 1, 0.36, 1] }}
              >
                <Link
                  to={href}
                  className="group block h-full overflow-hidden rounded-card border border-ink/10 bg-ink transition-colors duration-300 hover:border-brass/40"
                >
                  <div className="relative aspect-[4/3] overflow-hidden">
                    {imagePath ? (
                      <ApiImage
                        src={imagePath}
                        alt={name}
                        sizes="(min-width: 1024px) 30vw, 50vw"
                        className="h-full w-full transition-transform duration-[900ms] ease-calm group-hover:scale-[1.045]"
                      />
                    ) : (
                      <div className="flex h-full w-full items-center justify-center bg-[radial-gradient(70%_70%_at_70%_20%,rgb(176_141_87_/_0.22),transparent_70%)] bg-ink-2 text-brass/70">
                        <CameraIcon className="h-9 w-9" />
                      </div>
                    )}

                    <div
                      className="pointer-events-none absolute inset-0 bg-gradient-to-t from-ink via-ink/25 to-transparent"
                      aria-hidden="true"
                    />

                    <div className="absolute inset-x-0 bottom-0 p-4 sm:p-5">
                      <h3 className="font-body text-[0.9375rem] font-medium leading-snug text-ivory sm:text-[1.0625rem]">
                        {name}
                      </h3>
                      <span className="mt-1.5 inline-flex items-center gap-1.5 text-[0.6875rem] text-ivory/70">
                        {t('storefront.categories.browse')}
                        <ArrowIcon className="h-3.5 w-3.5 transition-transform duration-300 ease-calm group-hover:translate-x-0.5 rtl:group-hover:-translate-x-0.5" />
                      </span>
                    </div>
                  </div>
                </Link>
              </motion.article>
            )
          })}
        </div>
      )}
    </Section>
  )
}
