import { motion } from 'framer-motion'
import { Link } from 'react-router-dom'
import { useTranslation } from 'react-i18next'
import ApiImage from '../ui/ApiImage'
import { ArrowIcon, WhatsAppIcon } from '../ui/Icons'
import { paths } from '../../lib/paths'
import { localizedDescription, localizedName } from '../../utils/localized'
import { buildWhatsAppLink } from '../../lib/whatsapp'
import { track } from '../../lib/analytics'

export default function CategoryCard({ category, count, familyLabel, index = 0 }) {
  const { t, i18n } = useTranslation()
  const lang = i18n.language === 'en' ? 'en' : 'ar'

  const categoryId = category.id || category.slug
  const categoryName = localizedName(category, lang)
  const categoryBlurb = localizedDescription(category, lang)
  const imagePath = category.image?.filePath || category.image?.fileName || category.imageUrls?.[0] || ''
  const imageSrc = typeof imagePath === 'string' ? imagePath : ''
  const categoryHref = category.slug ? paths.category(category.slug) : paths.products

  const whatsappHref = buildWhatsAppLink({
    context: `${categoryName} — ${t('wa.contexts.consultation')}`,
    lang,
    page: t('wa.pages.products'),
  })

  return (
    <motion.article
      initial={{ opacity: 0, y: 18 }}
      whileInView={{ opacity: 1, y: 0 }}
      viewport={{ once: true, margin: '-50px' }}
      transition={{ duration: 0.65, delay: Math.min(index * 0.06, 0.24), ease: [0.22, 1, 0.36, 1] }}
      className="group flex h-full flex-col overflow-hidden rounded-card border border-ink/10 bg-ivory transition-colors duration-300 hover:border-ink/25"
    >
      <Link
        to={categoryHref}
        tabIndex={-1}
        aria-hidden="true"
        className="relative block aspect-[5/4] overflow-hidden bg-sand/40"
      >
        {imageSrc ? (
          <ApiImage
            src={imageSrc}
            alt={categoryName}
            className="h-full w-full object-cover transition-transform duration-[900ms] ease-calm group-hover:scale-[1.035]"
          />
        ) : (
          <div className="flex h-full w-full items-center justify-center px-4 text-center text-xs text-ink/40">
            {t('catalog.imageUnavailable')}
          </div>
        )}
        {familyLabel && (
          <span className="absolute start-4 top-4 rounded-full bg-ivory/90 px-2.5 py-1 text-[0.625rem] uppercase tracking-[0.14em] text-ink/60 backdrop-blur-sm">
            {familyLabel}
          </span>
        )}
      </Link>

      <div className="flex flex-1 flex-col p-5 md:p-6">
        <div className="flex items-baseline justify-between gap-3">
          <h2 className="font-body text-[1.0625rem] font-medium leading-snug">
            <Link to={categoryHref} className="link-underline">
              {categoryName}
            </Link>
          </h2>
          {count !== undefined && (
            <span className="shrink-0 text-[0.6875rem] text-ink/60">
              {t('catalog.products.itemsCount', { count })}
            </span>
          )}
        </div>

        <p className="mt-2.5 flex-1 text-[0.8125rem] leading-relaxed text-ink/65 line-clamp-2">
          {categoryBlurb}
        </p>

        <div className="mt-6 flex items-center justify-between gap-3 border-t border-ink/10 pt-4 text-[0.75rem]">
          <Link
            to={categoryHref}
            className="inline-flex items-center gap-1.5 font-medium text-ink transition-colors group-hover:text-brass-deep"
          >
            {t('catalog.category.view')}
            <ArrowIcon className="h-3.5 w-3.5 transition-transform duration-300 group-hover:translate-x-0.5 rtl:group-hover:-translate-x-0.5" />
          </Link>
          <a
            href={whatsappHref}
            target="_blank"
            rel="noopener noreferrer"
            onClick={() =>
              track('whatsapp_click', {
                source: 'category_card',
                category: categoryId,
                lang,
              })
            }
            className="inline-flex items-center gap-1.5 text-ink/65 hover:text-green"
          >
            <WhatsAppIcon className="h-3.5 w-3.5 text-green" />
            <span>{t('catalog.category.askWa')}</span>
          </a>
        </div>
      </div>
    </motion.article>
  )
}
