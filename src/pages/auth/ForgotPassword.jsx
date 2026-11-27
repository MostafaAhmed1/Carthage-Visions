import { useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { useTranslation } from 'react-i18next'
import authApi from '../../api/auth'
import { toast } from '../../stores/toastStore'
import { isValidEmail } from '../../utils/validation'
import Container from '../../components/ui/Container'
import Seo from '../../components/layout/Seo'

export default function ForgotPassword() {
  const { t } = useTranslation()
  const navigate = useNavigate()

  const [email, setEmail] = useState('')
  const [loading, setLoading] = useState(false)
  const [errorMsg, setErrorMsg] = useState('')

  const handleSubmit = async (e) => {
    e.preventDefault()
    setErrorMsg('')

    if (!email.trim()) {
      setErrorMsg(t('auth.fieldRequired'))
      return
    }

    if (!isValidEmail(email)) {
      setErrorMsg(t('auth.invalidEmail'))
      return
    }

    setLoading(true)
    try {
      await authApi.forgotPassword({ email: email.trim() })
      toast.success(t('auth.resetCodeSent'))
      navigate(`/auth/reset-password?email=${encodeURIComponent(email.trim())}`)
    } catch (err) {
      if (err.status === 429) {
        setErrorMsg(t('auth.rateLimitWarning'))
      } else {
        setErrorMsg(err.message || t('auth.requestFailed'))
      }
    } finally {
      setLoading(false)
    }
  }

  return (
    <>
      <Seo title={t('auth.forgotTitle')} />
      <div className="py-16 sm:py-24">
        <Container size="sm">
          <div className="rounded-2xl border border-ink/10 bg-ivory/95 p-6 shadow-sm backdrop-blur-md sm:p-10">
            <div className="text-center">
              <span className="font-serif text-sm uppercase tracking-widest text-brass">
                {t('meta.brand')}
              </span>
              <h1 className="mt-2 font-serif text-3xl font-normal text-ink">
                {t('auth.forgotTitle')}
              </h1>
              <p className="mt-2 text-sm text-ink/70">{t('auth.forgotSubtitle')}</p>
            </div>

            {errorMsg && (
              <div
                role="alert"
                className="mt-6 rounded-lg border border-terracotta/30 bg-terracotta/10 p-3 text-sm text-terracotta"
              >
                {errorMsg}
              </div>
            )}

            <form onSubmit={handleSubmit} className="mt-8 space-y-5">
              <div>
                <label className="block text-xs font-semibold uppercase tracking-wider text-ink/80">
                  {t('auth.email')}
                </label>
                <input
                  type="email"
                  value={email}
                  onChange={(e) => setEmail(e.target.value)}
                  placeholder={t('auth.emailPlaceholder')}
                  required
                  autoComplete="email"
                  className="mt-1.5 w-full rounded-lg border border-ink/15 bg-white/70 px-4 py-2.5 text-sm text-ink outline-none transition focus:border-brass focus:ring-1 focus:ring-brass"
                />
              </div>

              <button
                type="submit"
                disabled={loading}
                className="flex w-full items-center justify-center rounded-lg bg-ink px-4 py-3 text-sm font-medium text-ivory transition hover:bg-ink/90 focus:outline-none focus:ring-2 focus:ring-brass focus:ring-offset-2 disabled:opacity-50"
              >
                {loading ? (
                  <svg className="h-5 w-5 animate-spin text-ivory" fill="none" viewBox="0 0 24 24">
                    <circle className="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" strokeWidth="4" />
                    <path className="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8v8H4z" />
                  </svg>
                ) : (
                  t('auth.sendCodeButton')
                )}
              </button>
            </form>

            <div className="mt-8 text-center text-xs text-ink/70">
              <Link to="/auth/login" className="font-semibold text-brass hover:underline">
                {t('auth.backToLogin')}
              </Link>
            </div>
          </div>
        </Container>
      </div>
    </>
  )
}
