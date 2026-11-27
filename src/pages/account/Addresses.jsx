import { useEffect, useState } from 'react'
import { useTranslation } from 'react-i18next'
import usersApi from '../../api/users'
import { useAuthStore } from '../../stores/authStore'
import { toast } from '../../stores/toastStore'
import AddressCard from '../../components/account/AddressCard'
import AddressModal from '../../components/account/AddressModal'

export default function Addresses() {
  const { t } = useTranslation()
  const user = useAuthStore((state) => state.user)

  const [addresses, setAddresses] = useState([])
  const [loading, setLoading] = useState(true)
  const [isModalOpen, setIsModalOpen] = useState(false)
  const [editingAddress, setEditingAddress] = useState(null)
  const [actionLoading, setActionLoading] = useState(false)

  const fetchAddresses = async () => {
    if (!user?.id) return
    try {
      setLoading(true)
      const data = await usersApi.getUser(user.id)
      if (data && data.addresses) {
        setAddresses(data.addresses)
      }
    } catch {
      // Failed to load addresses
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => {
    fetchAddresses()
  }, [user?.id])

  const handleSaveAddress = async (addressDto) => {
    if (!user?.id) return
    setActionLoading(true)
    try {
      if (editingAddress?.id) {
        await usersApi.updateAddress(user.id, editingAddress.id, addressDto)
      } else {
        await usersApi.addAddress(user.id, addressDto)
      }
      toast.success(t('account.addressSaved'))
      setIsModalOpen(false)
      setEditingAddress(null)
      await fetchAddresses()
    } catch (err) {
      toast.error(err.message || t('auth.requestFailed'))
    } finally {
      setActionLoading(false)
    }
  }

  const handleDeleteAddress = async (addressId) => {
    if (!user?.id) return
    if (!window.confirm(t('account.confirmDeleteAddress'))) return

    setActionLoading(true)
    try {
      await usersApi.removeAddress(user.id, addressId)
      toast.success(t('account.addressDeleted'))
      setAddresses((prev) => prev.filter((a) => a.id !== addressId))
    } catch (err) {
      toast.error(err.message || t('auth.requestFailed'))
    } finally {
      setActionLoading(false)
    }
  }

  const handleSetDefaultAddress = async (addressId) => {
    if (!user?.id) return
    setActionLoading(true)
    try {
      await usersApi.setDefaultAddress(user.id, addressId)
      toast.success(t('account.defaultSet'))
      setAddresses((prev) =>
        prev.map((a) => ({ ...a, isDefault: a.id === addressId }))
      )
    } catch (err) {
      toast.error(err.message || t('auth.requestFailed'))
    } finally {
      setActionLoading(false)
    }
  }

  return (
    <div>
      <div className="flex flex-col items-start justify-between gap-4 border-b border-ink/10 pb-6 sm:flex-row sm:items-center">
        <div>
          <h2 className="font-serif text-lg font-medium text-ink">
            {t('account.addressesTitle')}
          </h2>
          <p className="mt-1 text-xs text-ink/65">
            {t('account.addressesSubtitle')}
          </p>
        </div>
        <button
          type="button"
          onClick={() => {
            setEditingAddress(null)
            setIsModalOpen(true)
          }}
          className="rounded-lg bg-ink px-4 py-2 text-xs font-medium text-ivory transition hover:bg-ink/90"
        >
          + {t('account.addNewAddress')}
        </button>
      </div>

      <div className="mt-6">
        {loading ? (
          <div className="flex justify-center py-12">
            <svg className="h-6 w-6 animate-spin text-ink/40" fill="none" viewBox="0 0 24 24">
              <circle className="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" strokeWidth="4" />
              <path className="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8v8H4z" />
            </svg>
          </div>
        ) : addresses.length === 0 ? (
          <div className="rounded-xl border border-dashed border-ink/20 p-8 text-center">
            <p className="text-sm font-medium text-ink">{t('account.noAddresses')}</p>
            <p className="mt-1 text-xs text-ink/60">{t('account.noAddressesPrompt')}</p>
            <button
              type="button"
              onClick={() => {
                setEditingAddress(null)
                setIsModalOpen(true)
              }}
              className="mt-4 text-xs font-medium text-brass hover:underline"
            >
              + {t('account.addNewAddress')}
            </button>
          </div>
        ) : (
          <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
            {addresses.map((address) => (
              <AddressCard
                key={address.id}
                address={address}
                onEdit={(address) => {
                  setEditingAddress(address)
                  setIsModalOpen(true)
                }}
                onDelete={handleDeleteAddress}
                onSetDefault={handleSetDefaultAddress}
                isActionLoading={actionLoading}
              />
            ))}
          </div>
        )}
      </div>

      <AddressModal
        isOpen={isModalOpen}
        onClose={() => {
          setIsModalOpen(false)
          setEditingAddress(null)
        }}
        onSave={handleSaveAddress}
        address={editingAddress}
        isSaving={actionLoading}
      />
    </div>
  )
}
