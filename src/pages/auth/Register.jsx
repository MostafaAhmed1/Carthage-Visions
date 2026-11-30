import { useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { useTranslation } from 'react-i18next'
import authApi from '../../api/auth'
import { useAuthStore } from '../../stores/authStore'
import { toast } from '../../stores/toastStore'
import { isValidEmail, isValidPassword } from '../../utils/validation'
import { mergeGuestCart } from '../../services/cartMerge'
import Container from '../../components/ui/Container'
import Seo from '../../components/layout/Seo'

export default function Register() {
  const { t } = useTranslation()
  const navigate = useNavigate()
  const setAuth = useAuthStore((state) => state.setAuth)

  const [firstName, setFirstName] = useState('')
  const [email, setEmail] = useState('')
  const [phoneNumber, setPhoneNumber] = useState('')
  const [password, setPassword] = useState('')
  const [confirmPassword, setConfirmPassword] = useState('')
  const [acceptTerms, setAcceptTerms] = useState(false)
  const [showPassword, setShowPassword] = useState(false)
  const [loading, setLoading] = useState(false)
  const [errorMsg, setErrorMsg] = useState('')

  const handleSubmit = async (e) => {
    e.preventDefault()
    setErrorMsg('')

    if (!firstName.trim() || !email.trim() || !phoneNumber.trim() || !password || !confirmPassword) {
      setErrorMsg(t('auth.fieldRequired'))
      return
    }

    if (!isValidEmail(email)) {
      setErrorMsg(t('auth.invalidEmail'))
      return
    }

    if (!isValidPassword(password)) {
      setErrorMsg(t('auth.passwordRequirements'))
      return
    }

    if (password !== confirmPassword) {
      setErrorMsg(t('auth.passwordsDoNotMatch'))
      return
    }

    if (!acceptTerms) {
      setErrorMsg(t('auth.acceptTerms'))
      return
    }

    setLoading(true)
    try {
      const response = await authApi.register({
        firstName: firstName.trim(),
        email: email.trim(),
        phoneNumber: phoneNumber.trim(),
        password,
        confirmPassword,
      })

      const token = response.token || response.data?.token
      const refreshToken = response.refreshToken || response.data?.refreshToken
      const user = response.user || response.data?.user || { firstName, email }

      await setAuth({ token, refreshToken, user })
      await mergeGuestCart()
      toast.success(t('auth.registerSuccess'))
      navigate('/account', { replace: true })
    } catch (err) {
      setErrorMsg(
        err.status === 429
          ? t('auth.rateLimitWarning')
          : err.message || t('auth.requestFailed')
      )
    } finally {
      setLoading(false)
    }
  }

  return (
    <>
      <Seo title={t('auth.registerTitle')} />
      <div className="py-16 sm:py-24">
        <Container size="sm">
          <div className="rounded-2xl border border-ink/10 bg-ivory/95 p-6 shadow-sm backdrop-blur-md sm:p-10">
            <div className="text-center">
              <span className="font-serif text-sm uppercase tracking-widest text-brass">
                {t('meta.brand')}
              </span>
              <h1 className="mt-2 font-serif text-3xl font-normal text-ink">
                {t('auth.registerTitle')}
              </h1>
              <p className="mt-2 text-sm text-ink/70">{t('auth.registerSubtitle')}</p>
            </div>

            {errorMsg && (
              <div
                role="alert"
                className="mt-6 rounded-lg border border-terracotta/30 bg-terracotta/10 p-3 text-sm text-terracotta"
              >
                {errorMsg}
              </div>
            )}

            <form onSubmit={handleSubmit} className="mt-8 space-y-4">
              <div>
                <label className="block text-xs font-semibold uppercase tracking-wider text-ink/80">
                  {t('auth.firstName')}
                </label>
                <input
                  type="text"
                  value={firstName}
                  onChange={(e) => setFirstName(e.target.value)}
                  placeholder={t('auth.firstNamePlaceholder')}
                  required
                  autoComplete="given-name"
                  className="mt-1.5 w-full rounded-lg border border-ink/15 bg-white/70 px-4 py-2.5 text-sm text-ink outline-none transition focus:border-brass focus:ring-1 focus:ring-brass"
                />
              </div>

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

              <div>
                <label className="block text-xs font-semibold uppercase tracking-wider text-ink/80">
                  {t('auth.phone')}
                </label>
                <input
                  type="tel"
                  value={phoneNumber}
                  onChange={(e) => setPhoneNumber(e.target.value)}
                  placeholder={t('auth.phonePlaceholder')}
                  required
                  autoComplete="tel"
                  className="mt-1.5 w-full rounded-lg border border-ink/15 bg-white/70 px-4 py-2.5 text-sm text-ink outline-none transition focus:border-brass focus:ring-1 focus:ring-brass"
                />
              </div>

              <div>
                <label className="block text-xs font-semibold uppercase tracking-wider text-ink/80">
                  {t('auth.password')}
                </label>
                <div className="relative mt-1.5">
                  <input
                    type={showPassword ? 'text' : 'password'}
                    value={password}
                    onChange={(e) => setPassword(e.target.value)}
                    placeholder={t('auth.passwordPlaceholder')}
                    required
                    autoComplete="new-password"
                    className="w-full rounded-lg border border-ink/15 bg-white/70 px-4 py-2.5 pe-10 text-sm text-ink outline-none transition focus:border-brass focus:ring-1 focus:ring-brass"
                  />
                  <button
                    type="button"
                    onClick={() => setShowPassword(!showPassword)}
                    className="absolute inset-y-0 end-0 flex items-center pe-3 text-ink/50 hover:text-ink focus:outline-none"
                    aria-label={t('a11y.togglePasswordVisibility')}
                  >
                    {showPassword ? (
                      <svg className="h-4 w-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                        <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M13.875 18.825A10.05 10.05 0 0112 19c-4.478 0-8.268-2.943-9.543-7a9.97 9.97 0 011.563-3.029m5.858.908a3 3 0 114.243 4.243M9.878 9.878l4.242 4.242M9.88 9.88l-3.29-3.29m7.532 7.532l3.29 3.29M3 3l18 18" />
                      </svg>
                    ) : (
                      <svg className="h-4 w-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                        <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M15 12a3 3 0 11-6 0 3 3 0 016 0z" />
                        <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M2.458 12C3.732 7.943 7.523 5 12 5c4.478 0 8.268 2.943 9.542 7-1.274 4.057-5.064 7-9.542 7-4.477 0-8.268-2.943-9.542-7z" />
                      </svg>
                    )}
                  </button>
                </div>
                <p className="mt-1.5 text-xs text-ink/60">
                  {t('auth.passwordRequirements')}
                </p>
              </div>

              <div>
                <label className="block text-xs font-semibold uppercase tracking-wider text-ink/80">
                  {t('auth.confirmPassword')}
                </label>
                <input
                  type={showPassword ? 'text' : 'password'}
                  value={confirmPassword}
                  onChange={(e) => setConfirmPassword(e.target.value)}
                  placeholder={t('auth.passwordPlaceholder')}
                  required
                  autoComplete="new-password"
                  className="mt-1.5 w-full rounded-lg border border-ink/15 bg-white/70 px-4 py-2.5 text-sm text-ink outline-none transition focus:border-brass focus:ring-1 focus:ring-brass"
                />
              </div>

              <div className="flex items-start pt-2">
                <input
                  id="accept-terms"
                  type="checkbox"
                  checked={acceptTerms}
                  onChange={(e) => setAcceptTerms(e.target.checked)}
                  className="mt-0.5 h-4 w-4 rounded border-ink/20 text-brass focus:ring-brass"
                />
                <label htmlFor="accept-terms" className="ms-2 text-xs text-ink/75">
                  {t('auth.acceptTerms')}
                </label>
              </div>

              <button
                type="submit"
                disabled={loading}
                className="mt-4 flex w-full items-center justify-center rounded-lg bg-ink px-4 py-3 text-sm font-medium text-ivory transition hover:bg-ink/90 focus:outline-none focus:ring-2 focus:ring-brass focus:ring-offset-2 disabled:opacity-50"
              >
                {loading ? (
                  <svg className="h-5 w-5 animate-spin text-ivory" fill="none" viewBox="0 0 24 24">
                    <circle className="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" strokeWidth="4" />
                    <path className="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8v8H4z" />
                  </svg>
                ) : (
                  t('auth.registerButton')
                )}
              </button>
            </form>

            <div className="mt-8 text-center text-xs text-ink/70">
              {t('auth.haveAccount')}{' '}
              <Link to="/auth/login" className="font-semibold text-brass hover:underline">
                {t('auth.signInButton')}
              </Link>
            </div>
          </div>
        </Container>
      </div>
    </>
  )
}
