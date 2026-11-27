import { useEffect, useRef, useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { useTranslation } from 'react-i18next'
import { useAuthStore } from '../../stores/authStore'

export default function UserMenu({ transparent }) {
  const { t } = useTranslation()
  const navigate = useNavigate()
  const { user, isAuthenticated, logout } = useAuthStore()
  const [isOpen, setIsOpen] = useState(false)
  const menuRef = useRef(null)

  useEffect(() => {
    const handleOutsideClick = (e) => {
      if (menuRef.current && !menuRef.current.contains(e.target)) {
        setIsOpen(false)
      }
    }
    document.addEventListener('mousedown', handleOutsideClick)
    return () => document.removeEventListener('mousedown', handleOutsideClick)
  }, [])

  const handleSignOut = async () => {
    setIsOpen(false)
    await logout()
    navigate('/', { replace: true })
  }

  if (!isAuthenticated) {
    return (
      <Link
        to="/auth/login"
        className={`flex items-center gap-1.5 rounded-full px-3 py-1.5 text-[0.8125rem] font-medium transition ${
          transparent
            ? 'text-ivory/80 hover:bg-ivory/10 hover:text-ivory'
            : 'text-ink/75 hover:bg-ink/5 hover:text-ink'
        }`}
        aria-label={t('auth.signInButton')}
      >
        <svg
          className="h-4 w-4"
          fill="none"
          viewBox="0 0 24 24"
          stroke="currentColor"
          strokeWidth={1.75}
        >
          <path
            strokeLinecap="round"
            strokeLinejoin="round"
            d="M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z"
          />
        </svg>
        <span className="hidden sm:inline">{t('auth.signInButton')}</span>
      </Link>
    )
  }

  const displayName = user?.firstName || user?.email?.split('@')[0] || t('account.myAccount')

  return (
    <div className="relative" ref={menuRef}>
      <button
        type="button"
        onClick={() => setIsOpen(!isOpen)}
        aria-expanded={isOpen}
        aria-haspopup="true"
        className={`flex items-center gap-1.5 rounded-full px-3 py-1.5 text-[0.8125rem] font-medium transition ${
          transparent
            ? 'text-ivory hover:bg-ivory/10'
            : 'text-ink hover:bg-ink/5'
        }`}
      >
        <svg
          className="h-4 w-4 text-brass"
          fill="none"
          viewBox="0 0 24 24"
          stroke="currentColor"
          strokeWidth={1.75}
        >
          <path
            strokeLinecap="round"
            strokeLinejoin="round"
            d="M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z"
          />
        </svg>
        <span className="max-w-[100px] truncate sm:max-w-[140px]">{displayName}</span>
        <svg
          className={`h-3 w-3 transition-transform ${isOpen ? 'rotate-180' : ''}`}
          fill="none"
          viewBox="0 0 24 24"
          stroke="currentColor"
        >
          <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M19 9l-7 7-7-7" />
        </svg>
      </button>

      {isOpen && (
        <div
          role="menu"
          className="absolute end-0 mt-2 w-48 origin-top-right rounded-xl border border-ink/10 bg-ivory p-1.5 shadow-xl ring-1 ring-black/5 focus:outline-none"
        >
          <div className="border-b border-ink/5 px-3 py-2">
            <p className="text-xs font-semibold text-ink">{displayName}</p>
            <p className="truncate text-[11px] text-ink/60">{user?.email}</p>
          </div>

          <Link
            to="/account/profile"
            onClick={() => setIsOpen(false)}
            role="menuitem"
            className="flex w-full items-center rounded-lg px-3 py-2 text-xs text-ink/80 transition hover:bg-sand/30 hover:text-ink"
          >
            {t('account.profileTab')}
          </Link>

          <Link
            to="/account/addresses"
            onClick={() => setIsOpen(false)}
            role="menuitem"
            className="flex w-full items-center rounded-lg px-3 py-2 text-xs text-ink/80 transition hover:bg-sand/30 hover:text-ink"
          >
            {t('account.addressesTab')}
          </Link>

          <Link
            to="/account/orders"
            onClick={() => setIsOpen(false)}
            role="menuitem"
            className="flex w-full items-center rounded-lg px-3 py-2 text-xs text-ink/80 transition hover:bg-sand/30 hover:text-ink"
          >
            {t('account.ordersTab')}
          </Link>

          <Link
            to="/account/wishlist"
            onClick={() => setIsOpen(false)}
            role="menuitem"
            className="flex w-full items-center rounded-lg px-3 py-2 text-xs text-ink/80 transition hover:bg-sand/30 hover:text-ink"
          >
            {t('account.wishlistTab')}
          </Link>

          <div className="my-1 border-t border-ink/5" />

          <button
            type="button"
            onClick={handleSignOut}
            role="menuitem"
            className="flex w-full items-center rounded-lg px-3 py-2 text-xs text-terracotta transition hover:bg-terracotta/10"
          >
            {t('account.signOut')}
          </button>
        </div>
      )}
    </div>
  )
}
