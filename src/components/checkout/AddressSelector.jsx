import { useEffect, useState } from 'react'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { useTranslation } from 'react-i18next'
import usersApi from '../../api/users'

const configuredCountry = import.meta.env.VITE_DEFAULT_COUNTRY

// The configured env value may be ``Oman``; Arabic forms must stay Arabic.
const defaultCountry = (lang) => {
  if (lang === 'en') return configuredCountry || 'Oman'
  return configuredCountry && configuredCountry !== 'Oman' ? configuredCountry : 'عُمان'
}

const emptyForm = (lang = 'ar') => ({
  label: '',
  phone: '',
  governorate: '',
  city: '',
  street: '',
  country: defaultCountry(lang),
  postalCode: '',
  description: '',
  isDefault: false,
})

export default function AddressSelector({ userId, selectedId, onSelect }) {
  const { t, i18n } = useTranslation()
  const lang = i18n.language === 'en' ? 'en' : 'ar'
  const queryClient = useQueryClient()
  const [showForm, setShowForm] = useState(false)
  const [form, setForm] = useState(() => emptyForm(lang))
  const [localError, setLocalError] = useState('')

  const addressesQuery = useQuery({
    queryKey: ['user', userId],
    queryFn: () => usersApi.getUser(userId),
    enabled: Boolean(userId),
    retry: 1,
  })

  const addresses = addressesQuery.data?.addresses || []

  useEffect(() => {
    if (!selectedId && addresses.length) {
      const preferred = addresses.find((address) => address.isDefault) || addresses[0]
      if (preferred?.id) onSelect(preferred.id)
    }
  }, [addresses, selectedId, onSelect])

  const addAddress = useMutation({
    mutationFn: (dto) => usersApi.addAddress(userId, dto),
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: ['user', userId] })
      setForm(emptyForm(lang))
      setShowForm(false)
      setLocalError('')
    },
    onError: (error) => setLocalError(error?.message || t('checkout.address.loadError')),
  })

  const handleChange = (field) => (event) => {
    const value = field === 'isDefault' ? event.target.checked : event.target.value
    setForm((current) => ({ ...current, [field]: value }))
  }

  const handleSubmit = async (event) => {
    event.preventDefault()
    if (!form.label.trim() || !form.phone.trim() || !form.city.trim() || !form.street.trim()) {
      setLocalError(t('checkout.address.required'))
      return
    }
    try {
      const user = await addAddress.mutateAsync({
        phone: form.phone.trim(),
        governorate: form.governorate.trim(),
        city: form.city.trim(),
        street: form.street.trim(),
        country: form.country.trim() || defaultCountry(lang),
        postalCode: form.postalCode.trim(),
        description: form.description.trim(),
        isDefault: form.isDefault,
      })
      const created = user?.addresses?.at(-1)
      if (created?.id) onSelect(created.id)
    } catch {
      // The shared client already reports the server error; keep the form open.
    }
  }

  const addressLabel = (address) =>
    [address.label, address.street, address.city, address.governorate, address.country]
      .filter(Boolean)
      .join('، ')

  return (
    <section className="rounded-card border border-ink/10 bg-ivory p-6">
      <h2 className="font-display text-lg text-ink">{t('checkout.address.title')}</h2>

      {addressesQuery.isLoading ? (
        <div className="mt-5 h-24 animate-pulse rounded-xl bg-sand/30" />
      ) : addressesQuery.isError ? (
        <div className="mt-5 text-sm text-terracotta">
          <p>{t('checkout.address.loadError')}</p>
          <button
            type="button"
            onClick={() => addressesQuery.refetch()}
            className="mt-2 text-xs underline"
          >
            {t('checkout.address.retry')}
          </button>
        </div>
      ) : addresses.length === 0 ? (
        <p className="mt-5 text-sm text-ink/60">{t('checkout.address.empty')}</p>
      ) : (
        <div className="mt-5 grid gap-3 sm:grid-cols-2">
          {addresses.map((address) => (
            <label
              key={address.id}
              className={`cursor-pointer rounded-xl border p-4 text-sm transition ${
                selectedId === address.id
                  ? 'border-brass-deep bg-brass/10 text-ink'
                  : 'border-ink/10 text-ink/70 hover:border-ink/30'
              }`}
            >
              <span className="flex items-start gap-3">
                <input
                  type="radio"
                  name="shippingAddress"
                  value={address.id}
                  checked={selectedId === address.id}
                  onChange={() => onSelect(address.id)}
                  className="mt-1 accent-brass-deep"
                />
                <span>
                  <span className="block font-medium text-ink">{addressLabel(address)}</span>
                  <span dir="ltr" className="mt-1 block text-xs text-ink/55">
                    {address.phone}
                  </span>
                </span>
              </span>
            </label>
          ))}
        </div>
      )}

      <button
        type="button"
        onClick={() => setShowForm((value) => !value)}
        className="mt-5 text-xs font-medium text-brass-deep underline"
      >
        {showForm ? t('checkout.address.cancel') : t('checkout.address.add')}
      </button>

      {showForm && (
        <form onSubmit={handleSubmit} className="mt-5 grid gap-3 rounded-xl border border-ink/10 bg-sand/20 p-4 sm:grid-cols-2">
          {[
            ['label', 'checkout.address.fields.label'],
            ['phone', 'checkout.address.fields.phone'],
            ['governorate', 'checkout.address.fields.governorate'],
            ['city', 'checkout.address.fields.city'],
            ['street', 'checkout.address.fields.street'],
            ['country', 'checkout.address.fields.country'],
            ['postalCode', 'checkout.address.fields.postalCode'],
            ['description', 'checkout.address.fields.description'],
          ].map(([field, labelKey]) => (
            <label key={field} className="block text-xs text-ink/65">
              {t(labelKey)}
              <input
                type="text"
                value={form[field]}
                onChange={handleChange(field)}
                className="mt-1 w-full rounded-lg border border-ink/15 bg-white/80 px-3 py-2 text-sm text-ink outline-none focus:border-brass-deep"
              />
            </label>
          ))}

          <label className="flex items-center gap-2 text-xs text-ink/70 sm:col-span-2">
            <input
              type="checkbox"
              checked={form.isDefault}
              onChange={handleChange('isDefault')}
              className="accent-brass-deep"
            />
            {t('checkout.address.fields.isDefault')}
          </label>

          {localError && (
            <p className="text-xs text-terracotta sm:col-span-2">{localError}</p>
          )}

          <div className="sm:col-span-2">
            <button
              type="submit"
              disabled={addAddress.isPending}
              className="rounded-full bg-ink px-5 py-2 text-xs font-medium text-ivory transition hover:bg-ink-2 disabled:opacity-50"
            >
              {addAddress.isPending ? t('checkout.address.saving') : t('checkout.address.save')}
            </button>
          </div>
        </form>
      )}
    </section>
  )
}
