import { useEffect, useState } from 'react'
import { Link, useNavigate, useSearchParams } from 'react-router-dom'
import { useTranslation } from 'react-i18next'
import authApi from '../../api/auth'
import { toast } from '../../stores/toastStore'
import { isValidPassword } from '../../utils/validation'
import Container from '../../components/ui/Container'
import Seo from '../../components/layout/Seo'

export default function ResetPassword() {
  const { t } = useTranslation()
  const navigate = useNavigate()
  const [searchParams] = useSearchParams()

  const emailParam = searchParams.get('email') || ''
  const tokenParam = searchParams.get('token') || ''

  const [email, setEmail] = useState(emailParam)
  const [code, setCode] = useState('')
  const [isCodeVerified, setIsCodeVerified] = useState(Boolean(tokenParam))
  const [newPassword, setNewPassword] = useState('')
  const [confirmPassword, setConfirmPassword] = useState('')
  const [showPassword, setShowPassword] = useState(false)
  const [countdown, setCountdown] = useState(60)
  const [loading, setLoading] = useState(false)
  const [errorMsg, setErrorMsg] = useState('')

  useEffect(() => {
    let timer
    if (countdown > 0) {
      timer = setInterval(() => setCountdown((c) => c - 1), 1000)
    }
    return () => clearInterval(timer)
  }, [countdown])

  const handleVerifyCode = async (e) => {
    e.preventDefault()
    setErrorMsg('')

    if (!code.trim() || code.trim().length !== 6) {
      setErrorMsg(t('auth.enterCode'))
      return
    }

    setLoading(true)
    try {
      await authApi.verifyResetCode({
        email: email.trim(),
        resetCode: code.trim(),
      })
      setIsCodeVerified(true)
      toast.success(t('auth.codeVerified'))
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

  const handleResend = async () => {
    if (countdown > 0 || !email.trim()) return
    setErrorMsg('')
    try {
      await authApi.forgotPassword({ email: email.trim() })
      toast.success(t('auth.resetCodeSent'))
      setCountdown(60)
    } catch (err) {
      if (err.status === 429) {
        setErrorMsg(t('auth.rateLimitWarning'))
      } else {
        setErrorMsg(err.message || t('auth.requestFailed'))
      }
    }
  }

  const handleResetPassword = async (e) => {
    e.preventDefault()
    setErrorMsg('')

    if (!newPassword || !confirmPassword) {
      setErrorMsg(t('auth.fieldRequired'))
      return
    }

    if (!isValidPassword(newPassword)) {
      setErrorMsg(t('auth.passwordRequirements'))
      return
    }

    if (newPassword !== confirmPassword) {
      setErrorMsg(t('auth.passwordsDoNotMatch'))
      return
    }

    setLoading(true)
    try {
      if (tokenParam) {
        await authApi.resetPasswordWithToken({
          resetToken: tokenParam,
          newPassword,
          confirmNewPassword: confirmPassword,
        })
      } else {
        await authApi.resetPassword({
          email: email.trim(),
          resetCode: code.trim(),
          newPassword,
          confirmNewPassword: confirmPassword,
        })
      }

      toast.success(t('auth.resetSuccess'))
      navigate('/auth/login', { replace: true })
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
      <Seo title={t('auth.resetTitle')} />
      <div className="py-16 sm:py-24">
        <Container size="sm">
          <div className="rounded-2xl border border-ink/10 bg-ivory/95 p-6 shadow-sm backdrop-blur-md sm:p-10">
            <div className="text-center">
              <span className="font-serif text-sm uppercase tracking-widest text-brass">
                {t('meta.brand')}
              </span>
              <h1 className="mt-2 font-serif text-3xl font-normal text-ink">
                {isCodeVerified ? t('auth.resetTitle') : t('auth.verifyCodeButton')}
              </h1>
              <p className="mt-2 text-sm text-ink/70">
                {isCodeVerified ? t('auth.resetSubtitle') : t('auth.enterCode')}
              </p>
            </div>

            {errorMsg && (
              <div
                role="alert"
                className="mt-6 rounded-lg border border-terracotta/30 bg-terracotta/10 p-3 text-sm text-terracotta"
              >
                {errorMsg}
              </div>
            )}

            {!isCodeVerified ? (
              <form onSubmit={handleVerifyCode} className="mt-8 space-y-5">
                <div>
                  <label className="block text-xs font-semibold uppercase tracking-wider text-ink/80">
                    {t('auth.email')}
                  </label>
                  <input
                    type="email"
                    value={email}
                    onChange={(e) => setEmail(e.target.value)}
                    required
                    className="mt-1.5 w-full rounded-lg border border-ink/15 bg-white/70 px-4 py-2.5 text-sm text-ink outline-none transition focus:border-brass focus:ring-1 focus:ring-brass"
                  />
                </div>

                <div>
                  <label className="block text-xs font-semibold uppercase tracking-wider text-ink/80">
                    {t('auth.enterCode')}
                  </label>
                  <input
                    type="text"
                    maxLength={6}
                    value={code}
                    onChange={(e) => setCode(e.target.value.replace(/\D/g, ''))}
                    placeholder={t('auth.codePlaceholder')}
                    required
                    className="mt-1.5 w-full rounded-lg border border-ink/15 bg-white/70 px-4 py-2.5 text-center font-mono text-lg tracking-widest text-ink outline-none transition focus:border-brass focus:ring-1 focus:ring-brass"
                  />
                </div>

                <div className="flex items-center justify-between text-xs">
                  <span className="text-ink/60">
                    {countdown > 0 ? t('auth.resendIn', { seconds: countdown }) : ''}
                  </span>
                  <button
                    type="button"
                    onClick={handleResend}
                    disabled={countdown > 0}
                    className="font-medium text-brass transition hover:underline disabled:opacity-40"
                  >
                    {t('auth.resendCode')}
                  </button>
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
                    t('auth.verifyCodeButton')
                  )}
                </button>
              </form>
            ) : (
              <form onSubmit={handleResetPassword} className="mt-8 space-y-4">
                <div>
                  <label className="block text-xs font-semibold uppercase tracking-wider text-ink/80">
                    {t('auth.password')}
                  </label>
                  <div className="relative mt-1.5">
                    <input
                      type={showPassword ? 'text' : 'password'}
                      value={newPassword}
                      onChange={(e) => setNewPassword(e.target.value)}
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
                    t('auth.resetButton')
                  )}
                </button>
              </form>
            )}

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
