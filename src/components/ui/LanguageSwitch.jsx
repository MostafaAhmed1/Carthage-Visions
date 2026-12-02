import { useTranslation } from 'react-i18next'
import { motion } from 'framer-motion'
import { SUPPORTED } from '../../i18n'
import { setSessionLanguage } from '../../api/client'
import { toast } from '../../stores/toastStore'

export default function LanguageSwitch({ tone = 'light', className = '' }) {
  const { i18n, t } = useTranslation()
  const current = i18n.language === 'en' ? 'en' : 'ar'
  const dark = tone === 'dark'

  const change = async (lang) => {
    if (lang === current) return
    try {
      await setSessionLanguage(lang)
    } catch {
      // The document keeps the last signed direction; no local fallback write.
      toast.error(t('auth.requestFailed'))
    }
  }

  return (
    <div
      className={`inline-flex items-center gap-1 rounded-full p-1 ${
        dark ? 'bg-ivory/[0.06]' : 'bg-ink/[0.04]'
      } ${className}`}
      role="group"
      aria-label={t('a11y.languageSwitch')}
    >
      {SUPPORTED.map((lang) => {
        const active = lang === current
        return (
          <button
            key={lang}
            type="button"
            lang={lang}
            dir="auto"
            onClick={() => change(lang)}
            aria-pressed={active}
            className={`relative rounded-full px-3 py-1.5 text-[0.75rem] font-medium transition-colors duration-300 ${
              active
                ? dark
                  ? 'text-ink'
                  : 'text-ivory'
                : dark
                  ? 'text-ivory/60 hover:text-ivory'
                  : 'text-ink/65 hover:text-ink'
            }`}
          >
            {active ? (
              <motion.span
                layoutId={`lang-pill-${tone}`}
                className={`absolute inset-0 rounded-full ${dark ? 'bg-ivory' : 'bg-ink'}`}
                transition={{ duration: 0.45, ease: [0.22, 1, 0.36, 1] }}
              />
            ) : null}
            <span className="relative">
              {t(active ? 'meta.langName' : 'meta.otherLangName')}
            </span>
          </button>
        )
      })}
    </div>
  )
}
