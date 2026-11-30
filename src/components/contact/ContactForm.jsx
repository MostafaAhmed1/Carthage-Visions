import { useEffect, useState } from 'react'
import { useTranslation } from 'react-i18next'
import Button from '../ui/Button'
import WhatsAppButton from '../cta/WhatsAppButton'
import emailApi from '../../api/email'
import { ApiError } from '../../api/client'

const EMPTY = { name: '', email: '', phone: '', subject: 'inquiry', message: '' }
const SUBJECTS = ['inquiry', 'installation', 'support', 'other']

/**
 * POST /api/Email/contact is the only delivery path. The backend ContactEmailDto
 * accepts Name / Email / Message only, so phone and subject are folded into the
 * message body — no unsupported DTO fields are invented in the browser.
 */
export default function ContactForm() {
  const { t } = useTranslation()

  const [values, setValues] = useState(EMPTY)
  const [errors, setErrors] = useState({})
  const [status, setStatus] = useState('idle')
  const [cooldownUntil, setCooldownUntil] = useState(0)
  const [now, setNow] = useState(() => Date.now())

  useEffect(() => {
    if (!cooldownUntil) return undefined
    const timer = setInterval(() => setNow(Date.now()), 1000)
    return () => clearInterval(timer)
  }, [cooldownUntil])

  const remaining = cooldownUntil ? Math.max(0, Math.ceil((cooldownUntil - now) / 1000)) : 0
  const isCoolingDown = remaining > 0

  const setField = (field) => (event) => {
    setValues((current) => ({ ...current, [field]: event.target.value }))
    setErrors((current) => ({ ...current, [field]: undefined }))
    if (status === 'error' || status === 'rateLimited') setStatus('idle')
  }

  const validate = () => {
    const next = {}
    if (!values.name.trim()) next.name = t('contact.form.validation.name')
    if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(values.email.trim())) {
      next.email = t('contact.form.validation.email')
    }
    if (values.message.trim().length < 10) next.message = t('contact.form.validation.message')
    setErrors(next)
    return Object.keys(next).length === 0
  }

  const handleSubmit = async (event) => {
    event.preventDefault()
    if (isCoolingDown || !validate()) return

    setStatus('sending')
    const subject = t(`contact.form.subjects.${values.subject}`)
    const message = [
      t('contact.form.subjectLine', { subject }),
      values.phone.trim() ? t('contact.form.phoneLine', { phone: values.phone.trim() }) : '',
      values.message.trim(),
    ]
      .filter(Boolean)
      .join('\n')

    try {
      await emailApi.sendContact({
        name: values.name.trim(),
        email: values.email.trim(),
        message,
      })
      setValues(EMPTY)
      setErrors({})
      setStatus('success')
    } catch (error) {
      if (error instanceof ApiError && error.status === 429) {
        const retryAfter = Number(error.response?.headers?.['retry-after'])
        const seconds = Number.isFinite(retryAfter) && retryAfter > 0 ? retryAfter : 600
        setNow(Date.now())
        setCooldownUntil(Date.now() + seconds * 1000)
        setStatus('rateLimited')
      } else {
        setStatus('error')
      }
    }
  }

  const fieldClass =
    'mt-2 w-full rounded-lg border border-ink/15 bg-ivory px-3.5 py-3 text-sm text-ink outline-none transition placeholder:text-ink/35 focus:border-brass-deep'
  const labelClass = 'block text-xs font-medium text-ink/70'
  const errorClass = 'mt-1.5 block text-[0.6875rem] text-terracotta'

  if (status === 'success') {
    return (
      <section className="rounded-card border border-brass-deep/30 bg-brass-deep/5 p-7" aria-live="polite">
        <h2 className="font-display text-xl text-ink">{t('contact.form.successTitle')}</h2>
        <p className="mt-3 text-sm leading-relaxed text-ink/70">{t('contact.form.successBody')}</p>
        <div className="mt-6 flex flex-wrap gap-2">
          <Button type="button" variant="ink" size="sm" onClick={() => setStatus('idle')}>
            {t('contact.form.sendAnother')}
          </Button>
          <WhatsAppButton
            source="contact_form_success"
            context={t('wa.contexts.general')}
            page={t('wa.pages.contact')}
            label={t('contact.form.whatsappInstead')}
            variant="outline"
            size="sm"
          />
        </div>
      </section>
    )
  }

  return (
    <section className="rounded-card border border-ink/10 bg-ivory p-6 sm:p-8">
      <h2 className="font-display text-xl text-ink">{t('contact.form.title')}</h2>
      <p className="mt-2 text-sm leading-relaxed text-ink/60">{t('contact.form.lede')}</p>

      {status === 'rateLimited' && (
        <div role="alert" className="mt-5 rounded-lg border border-brass/40 bg-brass/10 p-4 text-xs leading-relaxed text-ink/75">
          <p>{t('contact.form.rateLimit')}</p>
          {isCoolingDown && (
            <p dir="ltr" className="mt-2 text-ink/55">
              {t('contact.form.cooldown', { seconds: remaining })}
            </p>
          )}
          <div className="mt-3">
            <WhatsAppButton
              source="contact_form_rate_limit"
              context={t('wa.contexts.general')}
              page={t('wa.pages.contact')}
              label={t('contact.form.whatsappInstead')}
              variant="outline"
              size="sm"
            />
          </div>
        </div>
      )}
      {status === 'error' && (
        <p role="alert" className="mt-5 rounded-lg border border-terracotta/30 bg-terracotta/5 p-4 text-xs text-terracotta">
          {t('contact.form.error')}
        </p>
      )}

      <form className="mt-6 space-y-5" onSubmit={handleSubmit} noValidate>
        <div>
          <label className={labelClass} htmlFor="contact-name">{t('contact.form.name')}</label>
          <input
            id="contact-name"
            className={fieldClass}
            value={values.name}
            onChange={setField('name')}
            placeholder={t('contact.form.namePlaceholder')}
            autoComplete="name"
            aria-invalid={Boolean(errors.name)}
            disabled={isCoolingDown}
          />
          {errors.name && <span className={errorClass}>{errors.name}</span>}
        </div>

        <div className="grid gap-5 sm:grid-cols-2">
          <div>
            <label className={labelClass} htmlFor="contact-email">{t('contact.form.email')}</label>
            <input
              id="contact-email"
              type="email"
              dir="ltr"
              className={`${fieldClass} text-start`}
              value={values.email}
              onChange={setField('email')}
              placeholder={t('contact.form.emailPlaceholder')}
              autoComplete="email"
              aria-invalid={Boolean(errors.email)}
              disabled={isCoolingDown}
            />
            {errors.email && <span className={errorClass}>{errors.email}</span>}
          </div>
          <div>
            <label className={labelClass} htmlFor="contact-phone">{t('contact.form.phone')}</label>
            <input
              id="contact-phone"
              type="tel"
              dir="ltr"
              className={`${fieldClass} text-start`}
              value={values.phone}
              onChange={setField('phone')}
              placeholder={t('contact.form.phonePlaceholder')}
              autoComplete="tel"
              disabled={isCoolingDown}
            />
          </div>
        </div>

        <div>
          <label className={labelClass} htmlFor="contact-subject">{t('contact.form.subject')}</label>
          <select
            id="contact-subject"
            className={fieldClass}
            value={values.subject}
            onChange={setField('subject')}
            disabled={isCoolingDown}
          >
            {SUBJECTS.map((key) => (
              <option key={key} value={key}>{t(`contact.form.subjects.${key}`)}</option>
            ))}
          </select>
        </div>

        <div>
          <label className={labelClass} htmlFor="contact-message">{t('contact.form.message')}</label>
          <textarea
            id="contact-message"
            rows={5}
            className={`${fieldClass} resize-y`}
            value={values.message}
            onChange={setField('message')}
            placeholder={t('contact.form.messagePlaceholder')}
            aria-invalid={Boolean(errors.message)}
            disabled={isCoolingDown}
          />
          {errors.message && <span className={errorClass}>{errors.message}</span>}
        </div>

        <Button type="submit" variant="ink" size="md" disabled={status === 'sending' || isCoolingDown}>
          {status === 'sending' ? t('contact.form.sending') : t('contact.form.submit')}
        </Button>
      </form>
    </section>
  )
}
