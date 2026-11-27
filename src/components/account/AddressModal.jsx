import { useState } from 'react'
import { useTranslation } from 'react-i18next'
import { isValidPhone } from '../../utils/validation'
import i18n from '../../i18n'

const DEFAULT_COUNTRY = i18n.language === 'ar' ? 'عُمان' : 'Oman'

export default function AddressModal({ isOpen, onClose, onSave, address, isSaving }) {
  const { t } = useTranslation()

  const [country, setCountry] = useState(address?.country || DEFAULT_COUNTRY)
  const [governorate, setGovernorate] = useState(address?.governorate || '')
  const [city, setCity] = useState(address?.city || '')
  const [street, setStreet] = useState(address?.street || '')
  const [postalCode, setPostalCode] = useState(address?.postalCode || '')
  const [phoneNumber, setPhoneNumber] = useState(address?.phone || '')
  const [description, setDescription] = useState(address?.description || '')
  const [isDefault, setIsDefault] = useState(address?.isDefault || false)
  const [errorMsg, setErrorMsg] = useState('')

  if (!isOpen) return null

  const handleSubmit = (e) => {
    e.preventDefault()
    setErrorMsg('')

    if (!city.trim() || !governorate.trim() || !street.trim() || !phoneNumber.trim()) {
      setErrorMsg(t('auth.fieldRequired'))
      return
    }

    if (!isValidPhone(phoneNumber)) {
      setErrorMsg(t('auth.fieldRequired'))
      return
    }

    onSave({
      id: address?.id,
      country: country.trim() || DEFAULT_COUNTRY,
      governorate: governorate.trim(),
      city: city.trim(),
      street: street.trim(),
      postalCode: postalCode.trim(),
      phone: phoneNumber.trim(),
      description: description.trim(),
      isDefault,
    })
  }

  return (
    <div
      role="dialog"
      aria-modal="true"
      className="fixed inset-0 z-50 flex items-center justify-center p-4"
    >
      <div
        className="fixed inset-0 bg-ink/40 backdrop-blur-sm transition-opacity"
        onClick={onClose}
        aria-hidden="true"
      />

      <div className="relative w-full max-w-lg rounded-2xl border border-ink/10 bg-ivory p-6 shadow-xl sm:p-8">
        <div className="flex items-center justify-between border-b border-ink/10 pb-4">
          <h3 className="font-serif text-xl font-medium text-ink">
            {address ? t('account.editAddress') : t('account.addNewAddress')}
          </h3>
          <button
            type="button"
            onClick={onClose}
            className="p-1 text-ink/40 transition hover:text-ink focus:outline-none"
            aria-label={t('common.close')}
          >
            <svg className="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M6 18L18 6M6 6l12 12" />
            </svg>
          </button>
        </div>

        {errorMsg && (
          <div className="mt-4 rounded-lg border border-terracotta/30 bg-terracotta/10 p-3 text-xs text-terracotta">
            {errorMsg}
          </div>
        )}

        <form onSubmit={handleSubmit} className="mt-4 space-y-3.5">
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-semibold uppercase tracking-wider text-ink/75">
                {t('account.country')}
              </label>
              <input
                type="text"
                value={country}
                onChange={(e) => setCountry(e.target.value)}
                required
                className="mt-1 w-full rounded-lg border border-ink/15 bg-white/70 px-3 py-2 text-sm text-ink outline-none focus:border-brass focus:ring-1 focus:ring-brass"
              />
            </div>
            <div>
              <label className="block text-xs font-semibold uppercase tracking-wider text-ink/75">
                {t('account.governorate')}
              </label>
              <input
                type="text"
                value={governorate}
                onChange={(e) => setGovernorate(e.target.value)}
                placeholder={t('account.governoratePlaceholder')}
                required
                className="mt-1 w-full rounded-lg border border-ink/15 bg-white/70 px-3 py-2 text-sm text-ink outline-none focus:border-brass focus:ring-1 focus:ring-brass"
              />
            </div>
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-semibold uppercase tracking-wider text-ink/75">
                {t('account.city')}
              </label>
              <input
                type="text"
                value={city}
                onChange={(e) => setCity(e.target.value)}
                placeholder={t('account.cityPlaceholder')}
                required
                className="mt-1 w-full rounded-lg border border-ink/15 bg-white/70 px-3 py-2 text-sm text-ink outline-none focus:border-brass focus:ring-1 focus:ring-brass"
              />
            </div>
            <div>
              <label className="block text-xs font-semibold uppercase tracking-wider text-ink/75">
                {t('account.postalCode')}
              </label>
              <input
                type="text"
                value={postalCode}
                onChange={(e) => setPostalCode(e.target.value)}
                className="mt-1 w-full rounded-lg border border-ink/15 bg-white/70 px-3 py-2 text-sm text-ink outline-none focus:border-brass focus:ring-1 focus:ring-brass"
              />
            </div>
          </div>

          <div>
            <label className="block text-xs font-semibold uppercase tracking-wider text-ink/75">
              {t('account.street')}
            </label>
            <input
              type="text"
              value={street}
              onChange={(e) => setStreet(e.target.value)}
              placeholder={t('account.streetPlaceholder')}
              required
              className="mt-1 w-full rounded-lg border border-ink/15 bg-white/70 px-3 py-2 text-sm text-ink outline-none focus:border-brass focus:ring-1 focus:ring-brass"
            />
          </div>

          <div>
            <label className="block text-xs font-semibold uppercase tracking-wider text-ink/75">
              {t('account.phone')}
            </label>
            <input
              type="tel"
              value={phoneNumber}
              onChange={(e) => setPhoneNumber(e.target.value)}
              placeholder="+968 9XXXXXXX"
              required
              className="mt-1 w-full rounded-lg border border-ink/15 bg-white/70 px-3 py-2 text-sm text-ink outline-none focus:border-brass focus:ring-1 focus:ring-brass"
            />
          </div>

          <div>
            <label className="block text-xs font-semibold uppercase tracking-wider text-ink/75">
              {t('account.instructions')}
            </label>
            <input
              type="text"
              value={description}
              onChange={(e) => setDescription(e.target.value)}
              placeholder={t('account.instructionsPlaceholder')}
              className="mt-1 w-full rounded-lg border border-ink/15 bg-white/70 px-3 py-2 text-sm text-ink outline-none focus:border-brass focus:ring-1 focus:ring-brass"
            />
          </div>

          <div className="flex items-center pt-2">
            <input
              id="is-default-address"
              type="checkbox"
              checked={isDefault}
              onChange={(e) => setIsDefault(e.target.checked)}
              className="h-4 w-4 rounded border-ink/20 text-brass focus:ring-brass"
            />
            <label htmlFor="is-default-address" className="ms-2 text-xs text-ink/75">
              {t('account.setAsDefaultCheckbox')}
            </label>
          </div>

          <div className="mt-6 flex justify-end gap-3 pt-3">
            <button
              type="button"
              onClick={onClose}
              disabled={isSaving}
              className="rounded-lg border border-ink/15 px-4 py-2.5 text-xs font-medium text-ink transition hover:bg-sand/30 disabled:opacity-50"
            >
              {t('common.close')}
            </button>
            <button
              type="submit"
              disabled={isSaving}
              className="flex items-center gap-2 rounded-lg bg-ink px-5 py-2.5 text-xs font-medium text-ivory transition hover:bg-ink/90 disabled:opacity-50"
            >
              {isSaving && (
                <svg className="h-4 w-4 animate-spin text-ivory" fill="none" viewBox="0 0 24 24">
                  <circle className="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" strokeWidth="4" />
                  <path className="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8v8H4z" />
                </svg>
              )}
              {t('account.saveAddressButton')}
            </button>
          </div>
        </form>
      </div>
    </div>
  )
}
