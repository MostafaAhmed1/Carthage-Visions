import { useState } from 'react'
import { Link, useLocation, useNavigate } from 'react-router-dom'
import { useTranslation } from 'react-i18next'
import authApi from '../../api/auth'
import { useAuthStore } from '../../stores/authStore'
import { toast } from '../../stores/toastStore'
import { isValidEmail } from '../../utils/validation'
import { mergeGuestCart } from '../../services/cartMerge'
import Container from '../../components/ui/Container'
import Seo from '../../components/layout/Seo'

export default function Login() {
  const { t } = useTranslation()
  const navigate = useNavigate()
  const location = useLocation()
  const setAuth = useAuthStore((state) => state.setAuth)

  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [showPassword, setShowPassword] = useState(false)
  const [rememberMe, setRememberMe] = useState(false)
  const [loading, setLoading] = useState(false)
  const [errorMsg, setErrorMsg] = useState('')

  const from = location.state?.from?.pathname || '/account'

  const handleSubmit = async (e) => {
    e.preventDefault()
    setErrorMsg('')

    if (!email.trim() || !password) {
      setErrorMsg(t('auth.fieldRequired'))
      return
    }

    if (!isValidEmail(email)) {
      setErrorMsg(t('auth.invalidEmail'))
      return
    }

    setLoading(true)
    try {
      const response = await authApi.login({
        emailOrPhone: email.trim(),
        password,
      })

      // Backend returns { token, refreshToken, user } or unboxed in data
      const token = response.token || response.data?.token
      const refreshToken = response.refreshToken || response.data?.refreshToken
      const user = response.user || response.data?.user || { email: email.trim() }

      await setAuth({ token, refreshToken, user })
      await mergeGuestCart()
      toast.success(t('auth.loginSuccess'))
      navigate(from, { replace: true })
    } catch (err) {
      const msg = err.status === 429 ? t('auth.rateLimitWarning') : err.message || t('auth.loginSubtitle')
      setErrorMsg(msg)
    } finally {
      setLoading(false)
    }
  }

  return (
    <>
      <Seo title={t('auth.loginTitle')} />
      <div className="py-16 sm:py-24">
        <Container size="sm">
          <div className="rounded-2xl border border-ink/10 bg-ivory/95 p-6 shadow-sm backdrop-blur-md sm:p-10">
            <div className="text-center">
              <span className="font-serif text-sm uppercase tracking-widest text-brass">
                {t('meta.brand')}
              </span>
              <h1 className="mt-2 font-serif text-3xl font-normal text-ink">
                {t('auth.loginTitle')}
              </h1>
              <p className="mt-2 text-sm text-ink/70">{t('auth.loginSubtitle')}</p>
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

              <div>
                <div className="flex items-center justify-between">
                  <label className="block text-xs font-semibold uppercase tracking-wider text-ink/80">
                    {t('auth.password')}
                  </label>
                  <Link
                    to="/auth/forgot-password"
                    className="text-xs text-brass transition hover:underline"
                  >
                    {t('auth.forgotPasswordLink')}
                  </Link>
                </div>
                <div className="relative mt-1.5">
                  <input
                    type={showPassword ? 'text' : 'password'}
                    value={password}
                    onChange={(e) => setPassword(e.target.value)}
                    placeholder={t('auth.passwordPlaceholder')}
                    required
                    autoComplete="current-password"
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
              </div>

              <div className="flex items-center">
                <input
                  id="remember-me"
                  type="checkbox"
                  checked={rememberMe}
                  onChange={(e) => setRememberMe(e.target.checked)}
                  className="h-4 w-4 rounded border-ink/20 text-brass focus:ring-brass"
                />
                <label htmlFor="remember-me" className="ms-2 text-xs text-ink/75">
                  {t('auth.rememberMe')}
                </label>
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
                  t('auth.signInButton')
                )}
              </button>
            </form>

            <div className="mt-8 text-center text-xs text-ink/70">
              {t('auth.noAccount')}{' '}
              <Link to="/auth/register" className="font-semibold text-brass hover:underline">
                {t('auth.registerButton')}
              </Link>
            </div>
          </div>
        </Container>
      </div>
    </>
  )
}
