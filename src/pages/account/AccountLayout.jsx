import { NavLink, Outlet, useNavigate } from 'react-router-dom'
import { useTranslation } from 'react-i18next'
import { useAuthStore } from '../../stores/authStore'
import Container from '../../components/ui/Container'
import Seo from '../../components/layout/Seo'

export default function AccountLayout() {
  const { t } = useTranslation()
  const navigate = useNavigate()
  const user = useAuthStore((state) => state.user)
  const logout = useAuthStore((state) => state.logout)

  const handleSignOut = async () => {
    await logout()
    navigate('/', { replace: true })
  }

  const navItems = [
    { to: '/account/profile', label: t('account.profileTab') },
    { to: '/account/addresses', label: t('account.addressesTab') },
    { to: '/account/orders', label: t('account.ordersTab') },
    { to: '/account/wishlist', label: t('account.wishlistTab') },
  ]

  const displayName = user?.firstName || user?.email?.split('@')[0] || ''

  return (
    <>
      <Seo title={t('account.title')} announce={false} />
      <div className="py-12 sm:py-16">
        <Container size="lg">
          <div className="border-b border-ink/10 pb-6">
            <span className="font-serif text-xs uppercase tracking-widest text-brass">
              {t('account.myAccount')}
            </span>
            <h1 className="mt-1 font-serif text-2xl font-normal text-ink sm:text-3xl">
              {t('account.welcome', { name: displayName })}
            </h1>
            <p className="mt-1 text-xs font-mono text-ink/60">{user?.email}</p>
          </div>

          <div className="mt-8 grid grid-cols-1 gap-8 md:grid-cols-4">
            {/* Sidebar navigation */}
            <aside className="md:col-span-1">
              <nav className="flex flex-row gap-1 overflow-x-auto rounded-xl border border-ink/10 bg-ivory/80 p-2 md:flex-col">
                {navItems.map((item) => (
                  <NavLink
                    key={item.to}
                    to={item.to}
                    className={({ isActive }) =>
                      `whitespace-nowrap rounded-lg px-4 py-2.5 text-xs font-medium transition ${
                        isActive
                          ? 'bg-ink text-ivory shadow-sm'
                          : 'text-ink/75 hover:bg-sand/40 hover:text-ink'
                      }`
                    }
                  >
                    {item.label}
                  </NavLink>
                ))}
                <button
                  type="button"
                  onClick={handleSignOut}
                  className="whitespace-nowrap rounded-lg px-4 py-2.5 text-start text-xs font-medium text-terracotta transition hover:bg-terracotta/10"
                >
                  {t('account.signOut')}
                </button>
              </nav>
            </aside>

            {/* Main view container */}
            <main className="md:col-span-3">
              <div className="rounded-2xl border border-ink/10 bg-ivory/95 p-6 shadow-sm backdrop-blur-md sm:p-8">
                <Outlet />
              </div>
            </main>
          </div>
        </Container>
      </div>
    </>
  )
}
