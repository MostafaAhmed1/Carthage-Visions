import { Link } from 'react-router-dom'
import { motion } from 'framer-motion'
import { useTranslation } from 'react-i18next'
import Section from '../ui/Section'
import Button from '../ui/Button'
import { ArrowIcon } from '../ui/Icons'
import { services } from '../../data/services'
import { paths } from '../../lib/paths'

/** The services that sit around the equipment: survey, install, care. */
export default function ServiceTeaser() {
  const { t, i18n } = useTranslation()
  const lang = i18n.language === 'en' ? 'en' : 'ar'

  return (
    <Section
      id="services"
      eyebrow={t('storefront.services.eyebrow')}
      title={t('storefront.services.title')}
      lede={t('storefront.services.lede')}
      className="scroll-mt-header"
      action={
        <Button
          as={Link}
          to={paths.services}
          variant="outline"
          size="sm"
          iconEnd={<ArrowIcon className="h-4 w-4 rtl:-scale-x-100" />}
        >
          {t('storefront.services.viewAll')}
        </Button>
      }
    >
      <div className="grid gap-3 sm:grid-cols-2 sm:gap-4 lg:grid-cols-3">
        {services.map((service, index) => (
          <motion.article
            key={service.slug}
            initial={{ opacity: 0, y: 16 }}
            whileInView={{ opacity: 1, y: 0 }}
            viewport={{ once: true, margin: '-40px' }}
            transition={{ duration: 0.6, delay: Math.min(index * 0.04, 0.2), ease: [0.22, 1, 0.36, 1] }}
          >
            <Link
              to={service.link || paths.services}
              className="group flex h-full flex-col rounded-card border border-ink/10 bg-sand/20 p-5 transition-colors duration-300 hover:border-brass/40 hover:bg-ivory sm:p-6"
            >
              <span className="font-display text-[1.75rem] leading-none text-brass/80" aria-hidden="true">
                {String(index + 1).padStart(2, '0')}
              </span>
              <h3 className="mt-5 font-body text-[1.0625rem] font-medium leading-snug text-ink">
                {service.name[lang]}
              </h3>
              <p className="mt-2 flex-1 text-[0.875rem] leading-relaxed text-ink/65">
                {service.benefit[lang]}
              </p>
              <span className="mt-5 inline-flex items-center gap-2 text-[0.75rem] font-medium text-ink/65 transition-colors group-hover:text-ink">
                {t('storefront.services.learn')}
                <ArrowIcon className="h-3.5 w-3.5 transition-transform duration-300 ease-calm group-hover:translate-x-0.5 rtl:group-hover:-translate-x-0.5" />
              </span>
            </Link>
          </motion.article>
        ))}
      </div>
    </Section>
  )
}
