import { useTranslation } from 'react-i18next'

export default function AddressCard({ address, onEdit, onDelete, onSetDefault, isActionLoading }) {
  const { t } = useTranslation()

  return (
    <div
      className={`relative rounded-xl border p-5 transition ${
        address.isDefault
          ? 'border-brass/60 bg-sand/20 shadow-sm'
          : 'border-ink/10 bg-white/70 hover:border-ink/20'
      }`}
    >
      <div className="flex items-start justify-between gap-3">
        <div>
          <div className="flex items-center gap-2">
            <h4 className="font-serif text-base font-medium text-ink">
              {address.city}, {address.governorate}
            </h4>
            {address.isDefault && (
              <span className="rounded-full bg-brass/15 px-2.5 py-0.5 text-[11px] font-semibold text-brass-deep">
                {t('account.defaultBadge')}
              </span>
            )}
          </div>
          <p className="mt-1 text-sm text-ink/80">{address.street}</p>
          <p className="mt-0.5 text-xs text-ink/60">
            {address.country} {address.postalCode ? `· ${address.postalCode}` : ''}
          </p>
          {address.phone && (
            <p dir="ltr" className="mt-2 text-xs font-mono text-ink/75">{address.phone}</p>
          )}
          {address.description && (
            <p className="mt-1 text-xs italic text-ink/65">{address.description}</p>
          )}
        </div>
      </div>

      <div className="mt-4 flex flex-wrap items-center gap-2 border-t border-ink/5 pt-3">
        {!address.isDefault && (
          <button
            type="button"
            disabled={isActionLoading}
            onClick={() => onSetDefault(address.id)}
            className="text-xs font-medium text-brass transition hover:underline disabled:opacity-50"
          >
            {t('account.setDefault')}
          </button>
        )}
        {onEdit && (
          <button
            type="button"
            disabled={isActionLoading}
            onClick={() => onEdit(address)}
            className="text-xs text-ink/70 transition hover:text-ink disabled:opacity-50"
          >
            {t('account.editAddress')}
          </button>
        )}
        <button
          type="button"
          disabled={isActionLoading}
          onClick={() => onDelete(address.id)}
          className="text-xs text-terracotta transition hover:underline disabled:opacity-50"
        >
          {t('account.deleteAddress')}
        </button>
      </div>
    </div>
  )
}
