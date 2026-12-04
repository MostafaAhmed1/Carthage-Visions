import { Link } from 'react-router-dom'
import { useTranslation } from 'react-i18next'
import { CalendarIcon, PhoneIcon, WhatsAppIcon } from '../ui/Icons'
import { buildWhatsAppLink, buildTelLink, hasWhatsApp, hasPhone } from '../../lib/whatsapp'
import { useContact } from '../../lib/contact'
import { track } from '../../lib/analytics'

/**
 * Always-visible thumb bar: WhatsApp, Call and Request a survey.
 * It never waits for scroll or consent, and only WhatsApp uses green.
 */
export default function StickyMobileBar() {
  const { t, i18n } = useTranslation()
  const lang = i18n.language === 'en' ? 'en' : 'ar'

  const waHref = buildWhatsAppLink({ context: t('wa.contexts.general'), lang, page: t('wa.pages.home') })
  // Dashboard empties hide their segment; the survey entry always stays.
  useContact()
  const showWa = hasWhatsApp()
  const showCall = hasPhone()

  return (
    <div
      className="fixed inset-x-0 bottom-0 z-50 border-t border-ink/10 bg-ivory/95 backdrop-blur-md md:hidden"
      style={{ paddingBottom: 'env(safe-area-inset-bottom, 0px)' }}
    >
      <div className="flex items-stretch gap-2 px-3 py-2.5">
        {showWa ? (
          <a
            href={waHref}
            target="_blank"
            rel="noopener noreferrer"
            onClick={() => track('whatsapp_click', { source: 'sticky_mobile_bar', lang })}
            className="flex min-h-[3.25rem] flex-1 items-center justify-center gap-2.5 rounded-full bg-green text-[0.9375rem] font-medium text-ivory active:scale-[0.99]"
          >
            <WhatsAppIcon className="h-5 w-5" />
            {t('common.whatsapp')}
          </a>
        ) : null}
        {showCall ? (
          <a
            href={buildTelLink()}
            onClick={() => track('call_click', { source: 'sticky_mobile_bar' })}
            className="flex min-h-[3.25rem] flex-1 items-center justify-center gap-2.5 rounded-full border border-ink/20 text-[0.9375rem] font-medium text-ink active:scale-[0.99]"
          >
            <PhoneIcon className="h-[1.15rem] w-[1.15rem]" />
            {t('common.call')}
          </a>
        ) : null}
        <Link
          to="/site-survey"
          className="flex min-h-[3.25rem] flex-1 items-center justify-center gap-2.5 rounded-full border border-ink/20 text-[0.9375rem] font-medium text-ink active:scale-[0.99]"
        >
          <CalendarIcon className="h-[1.15rem] w-[1.15rem]" />
          {t('common.requestSurvey')}
        </Link>
      </div>
    </div>
  )
}
