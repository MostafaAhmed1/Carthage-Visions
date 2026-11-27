import { useEffect, useState } from 'react'
import { useTranslation } from 'react-i18next'
import usersApi from '../../api/users'
import { useAuthStore } from '../../stores/authStore'
import { toast } from '../../stores/toastStore'
import { isValidPassword } from '../../utils/validation'

export default function Profile() {
  const { t } = useTranslation()
  const { user, updateUser } = useAuthStore()

  // Profile Form state
  const [firstName, setFirstName] = useState(user?.firstName || '')
  const [phoneNumber, setPhoneNumber] = useState(user?.phoneNumber || '')
  const [profileLoading, setProfileLoading] = useState(false)
  const [profileMsg, setProfileMsg] = useState('')

  // Password Form state
  const [currentPassword, setCurrentPassword] = useState('')
  const [newPassword, setNewPassword] = useState('')
  const [confirmNewPassword, setConfirmNewPassword] = useState('')
  const [passwordLoading, setPasswordLoading] = useState(false)
  const [passwordMsg, setPasswordMsg] = useState('')
  const [passwordError, setPasswordError] = useState('')

  useEffect(() => {
    if (user?.id) {
      usersApi
        .getUser(user.id)
        .then((data) => {
          if (data) {
            setFirstName(data.firstName || data.userName || '')
            setPhoneNumber(data.phoneNumber || '')
            updateUser(data)
          }
        })
        .catch(() => {
          // Keep local user values if fetch fails
        })
    }
  }, [user?.id, updateUser])

  const handleProfileSubmit = async (e) => {
    e.preventDefault()
    setProfileMsg('')

    if (!user?.id) return

    setProfileLoading(true)
    try {
      await usersApi.updateUser(user.id, {
        firstName: firstName.trim(),
        phoneNumber: phoneNumber.trim(),
      })
      updateUser({ firstName: firstName.trim(), phoneNumber: phoneNumber.trim() })
      toast.success(t('account.profileUpdated'))
      setProfileMsg(t('account.profileUpdated'))
    } catch (err) {
      setProfileMsg(err.message || t('auth.requestFailed'))
    } finally {
      setProfileLoading(false)
    }
  }

  const handlePasswordSubmit = async (e) => {
    e.preventDefault()
    setPasswordMsg('')
    setPasswordError('')

    if (!currentPassword || !newPassword || !confirmNewPassword) {
      setPasswordError(t('auth.fieldRequired'))
      return
    }

    if (!isValidPassword(newPassword)) {
      setPasswordError(t('auth.passwordRequirements'))
      return
    }

    if (newPassword !== confirmNewPassword) {
      setPasswordError(t('auth.passwordsDoNotMatch'))
      return
    }

    setPasswordLoading(true)
    try {
      await usersApi.changePassword(user.id, {
        currentPassword,
        newPassword,
        confirmNewPassword,
      })
      toast.success(t('account.passwordChanged'))
      setPasswordMsg(t('account.passwordChanged'))
      setCurrentPassword('')
      setNewPassword('')
      setConfirmNewPassword('')
    } catch (err) {
      setPasswordError(err.message || t('auth.requestFailed'))
    } finally {
      setPasswordLoading(false)
    }
  }

  return (
    <div className="space-y-12">
      {/* Personal Details */}
      <section>
        <div>
          <h2 className="font-serif text-lg font-medium text-ink">
            {t('account.personalDetails')}
          </h2>
          <p className="mt-1 text-xs text-ink/65">
            {t('account.personalDetailsSubtitle')}
          </p>
        </div>

        {profileMsg && (
          <div className="mt-4 rounded-lg bg-sand/30 p-3 text-xs text-ink">
            {profileMsg}
          </div>
        )}

        <form onSubmit={handleProfileSubmit} className="mt-6 max-w-md space-y-4">
          <div>
            <label className="block text-xs font-semibold uppercase tracking-wider text-ink/75">
              {t('auth.firstName')}
            </label>
            <input
              type="text"
              value={firstName}
              onChange={(e) => setFirstName(e.target.value)}
              className="mt-1.5 w-full rounded-lg border border-ink/15 bg-white/70 px-3.5 py-2 text-sm text-ink outline-none focus:border-brass focus:ring-1 focus:ring-brass"
            />
          </div>

          <div>
            <label className="block text-xs font-semibold uppercase tracking-wider text-ink/75">
              {t('auth.email')}
            </label>
            <input
              type="email"
              value={user?.email || ''}
              disabled
              className="mt-1.5 w-full cursor-not-allowed rounded-lg border border-ink/10 bg-ink/5 px-3.5 py-2 text-sm text-ink/60 outline-none"
            />
          </div>

          <div>
            <label className="block text-xs font-semibold uppercase tracking-wider text-ink/75">
              {t('auth.phone')}
            </label>
            <input
              type="tel"
              value={phoneNumber}
              onChange={(e) => setPhoneNumber(e.target.value)}
              placeholder="+968 9XXXXXXX"
              className="mt-1.5 w-full rounded-lg border border-ink/15 bg-white/70 px-3.5 py-2 text-sm text-ink outline-none focus:border-brass focus:ring-1 focus:ring-brass"
            />
          </div>

          <button
            type="submit"
            disabled={profileLoading}
            className="rounded-lg bg-ink px-5 py-2.5 text-xs font-medium text-ivory transition hover:bg-ink/90 disabled:opacity-50"
          >
            {profileLoading ? '...' : t('account.saveChanges')}
          </button>
        </form>
      </section>

      {/* Security & Password */}
      <section className="border-t border-ink/10 pt-8">
        <div>
          <h2 className="font-serif text-lg font-medium text-ink">
            {t('account.security')}
          </h2>
          <p className="mt-1 text-xs text-ink/65">
            {t('account.securitySubtitle')}
          </p>
        </div>

        {passwordError && (
          <div className="mt-4 rounded-lg border border-terracotta/30 bg-terracotta/10 p-3 text-xs text-terracotta">
            {passwordError}
          </div>
        )}
        {passwordMsg && (
          <div className="mt-4 rounded-lg bg-sand/30 p-3 text-xs text-ink">
            {passwordMsg}
          </div>
        )}

        <form onSubmit={handlePasswordSubmit} className="mt-6 max-w-md space-y-4">
          <div>
            <label className="block text-xs font-semibold uppercase tracking-wider text-ink/75">
              {t('account.currentPassword')}
            </label>
            <input
              type="password"
              value={currentPassword}
              onChange={(e) => setCurrentPassword(e.target.value)}
              required
              className="mt-1.5 w-full rounded-lg border border-ink/15 bg-white/70 px-3.5 py-2 text-sm text-ink outline-none focus:border-brass focus:ring-1 focus:ring-brass"
            />
          </div>

          <div>
            <label className="block text-xs font-semibold uppercase tracking-wider text-ink/75">
              {t('account.newPassword')}
            </label>
            <input
              type="password"
              value={newPassword}
              onChange={(e) => setNewPassword(e.target.value)}
              required
              className="mt-1.5 w-full rounded-lg border border-ink/15 bg-white/70 px-3.5 py-2 text-sm text-ink outline-none focus:border-brass focus:ring-1 focus:ring-brass"
            />
            <p className="mt-1 text-xs text-ink/60">
              {t('auth.passwordRequirements')}
            </p>
          </div>

          <div>
            <label className="block text-xs font-semibold uppercase tracking-wider text-ink/75">
              {t('account.confirmNewPassword')}
            </label>
            <input
              type="password"
              value={confirmNewPassword}
              onChange={(e) => setConfirmNewPassword(e.target.value)}
              required
              className="mt-1.5 w-full rounded-lg border border-ink/15 bg-white/70 px-3.5 py-2 text-sm text-ink outline-none focus:border-brass focus:ring-1 focus:ring-brass"
            />
          </div>

          <button
            type="submit"
            disabled={passwordLoading}
            className="rounded-lg bg-ink px-5 py-2.5 text-xs font-medium text-ivory transition hover:bg-ink/90 disabled:opacity-50"
          >
            {passwordLoading ? '...' : t('account.changePasswordButton')}
          </button>
        </form>
      </section>
    </div>
  )
}
