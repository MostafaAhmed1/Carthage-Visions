import { useEffect, useState } from 'react'
import { NavLink, useLocation } from 'react-router-dom'
import { AnimatePresence, motion } from 'framer-motion'
import { useTranslation } from 'react-i18next'
import Logo from './Logo'
import SectionLink from './SectionLink'
import Container from '../ui/Container'
import LanguageSwitch from '../ui/LanguageSwitch'
import WhatsAppButton from '../cta/WhatsAppButton'
import OpenNowBadge from '../cta/OpenNowBadge'
import CallButton from '../cta/CallButton'
import { CloseIcon, MenuIcon, PhoneIcon, WhatsAppIcon } from '../ui/Icons'
import { useQuote } from '../../lib/quoteContext'
import { useMediaQuery } from '../../hooks/useMedia'
import { buildWhatsAppLink, buildTelLink, displayPhone } from '../../lib/whatsapp'
import { track } from '../../lib/analytics'
import { setScrollLocked } from '../../hooks/useLenis'
import MoreMenu from './MoreMenu'
import UserMenu from './UserMenu'
import { primaryNav, moreNav } from '../../config/nav'
import { useCartStore } from '../../stores/cartStore'
import { useCartController } from '../../hooks/useCartController'
import { useCategoriesQuery } from '../../hooks/useCategoriesQuery'
import { localizedName } from '../../utils/localized'
import { paths } from '../../lib/paths'

export default function Header() {
  const { t, i18n } = useTranslation()
  const lang = i18n.language === 'en' ? 'en' : 'ar'
  const location = useLocation()
  const [scrolled, setScrolled] = useState(false)
  const [menuOpen, setMenuOpen] = useState(false)
  const { openQuote } = useQuote()
  const isXl = useMediaQuery('(min-width: 1280px)')
  const { toggleDrawer } = useCartStore()
  const { totalCount: cartCount } = useCartController()
  const { data: categories = [] } = useCategoriesQuery()

  const onHome = location.pathname === '/'
  const transparent = onHome && !scrolled

  useEffect(() => {
    const onScroll = () => setScrolled(window.scrollY > 24)
    onScroll()
    window.addEventListener('scroll', onScroll, { passive: true })
    return () => window.removeEventListener('scroll', onScroll)
  }, [])

  useEffect(() => {
    setMenuOpen(false)
  }, [location.pathname])

  useEffect(() => {
    if (isXl) setMenuOpen(false)
  }, [isXl])

  useEffect(() => {
    setScrollLocked(menuOpen)
    return () => setScrollLocked(false)
  }, [menuOpen])

  return (
    <>
      <header
        className={`fixed inset-x-0 top-0 z-50 transition-[background-color,border-color,backdrop-filter] duration-500 ease-calm ${
          transparent
            ? 'border-b border-transparent bg-transparent'
            : 'border-b border-ink/10 bg-ivory/90 backdrop-blur-xl'
        }`}
        style={{ height: 'var(--header-h)' }}
      >
        <Container className="flex h-full items-center justify-between gap-4">
          <Logo tone={transparent ? 'dark' : 'light'} compact />

          {/* A short primary list plus a single "More" control keeps Arabic
              labels readable; secondary links live in the sheet below xl. */}
          <nav className="hidden items-center gap-4 xl:flex" aria-label={t('common.menu')}>
            {primaryNav.map((item) => {
              const className = `link-underline text-[0.8125rem] font-medium transition-colors duration-300 ${
                transparent ? 'text-ivory/80 hover:text-ivory' : 'text-ink/70 hover:text-ink'
              }`
              return item.to ? (
                <NavLink
                  key={item.key}
                  to={item.to}
                  className={({ isActive }) =>
                    `${className} ${isActive ? (transparent ? 'text-ivory' : 'text-ink') : ''} ${
                      isActive ? 'after:scale-x-100' : ''
                    }`
                  }
                >
                  {t(item.key)}
                </NavLink>
              ) : (
                <SectionLink key={item.key} id={item.id} className={className}>
                  {t(item.key)}
                </SectionLink>
              )
            })}
            <MoreMenu transparent={transparent} />
          </nav>

          <div className="flex items-center gap-1.5 xl:gap-2.5">
            {/* Cart Icon Button */}
            <button
              type="button"
              onClick={toggleDrawer}
              className={`relative p-2 rounded-full transition-colors ${
                transparent ? 'text-ivory/80 hover:text-ivory' : 'text-ink/70 hover:text-ink'
              }`}
              aria-label={t('a11y.openCart')}
            >
              <svg xmlns="http://www.w3.org/2000/svg" className="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor" strokeWidth={1.75}>
                <path strokeLinecap="round" strokeLinejoin="round" d="M3 3h2l.4 2M7 13h10l4-8H5.4M7 13L5.4 5M7 13l-2.293 2.293c-.63.63-.184 1.707.707 1.707H17m0 0a2 2 0 100 4 2 2 0 000-4zm-8 2a2 2 0 11-4 0 2 2 0 014 0z" />
              </svg>
              {cartCount > 0 && (
                <span className="absolute -top-0.5 -right-0.5 min-w-[1.1rem] h-[1.1rem] bg-indigo-600 text-white text-[0.6rem] font-bold rounded-full flex items-center justify-center px-0.5 leading-none">
                  {cartCount > 99 ? '99+' : cartCount}
                </span>
              )}
            </button>

            <UserMenu transparent={transparent} />

            <span
              className={`mx-0.5 hidden h-5 w-px md:block ${transparent ? 'bg-ivory/25' : 'bg-ink/10'}`}
              aria-hidden="true"
            />

            <div className="hidden md:block">
              <LanguageSwitch tone={transparent ? 'dark' : 'light'} />
            </div>

            <div className="hidden xl:block">
              <CallButton
                source="header"
                variant={transparent ? 'outlineLight' : 'outline'}
                size="sm"
                label={displayPhone()}
                copyOnClick
              />
            </div>

            <div className="hidden md:block">
              <WhatsAppButton
                source="header"
                context={t('wa.contexts.general')}
                label={t('common.whatsapp')}
                size="sm"
                iconOnly={!isXl}
              />
            </div>

            <button
              type="button"
              onClick={() => openQuote('header')}
              className={`hidden rounded-full px-3 text-[0.8125rem] font-medium transition-colors 2xl:inline-block ${
                transparent ? 'text-ivory/75 hover:text-ivory' : 'text-ink/65 hover:text-ink'
              }`}
            >
              {t('common.requestQuote')}
            </button>

            <button
              type="button"
              className={`grid h-11 w-11 place-items-center rounded-full border transition-colors xl:hidden ${
                transparent ? 'border-ivory/25 text-ivory' : 'border-ink/15 text-ink'
              }`}
              onClick={() => setMenuOpen(true)}
              aria-label={t('common.menu')}
              aria-expanded={menuOpen}
              aria-controls="mobile-menu"
            >
              <MenuIcon />
            </button>
          </div>
        </Container>
      </header>

      <AnimatePresence>
        {menuOpen ? (
          <motion.div
            id="mobile-menu"
            className="fixed inset-0 z-[60] flex flex-col bg-ivory xl:hidden"
            initial={{ opacity: 0, clipPath: 'inset(0 0 100% 0)' }}
            animate={{ opacity: 1, clipPath: 'inset(0 0 0% 0)' }}
            exit={{ opacity: 0, clipPath: 'inset(0 0 100% 0)' }}
            transition={{ duration: 0.5, ease: [0.22, 1, 0.36, 1] }}
          >
            <div className="flex h-[var(--header-h)] items-center justify-between px-5">
              <Logo compact />
              <button
                type="button"
                onClick={() => setMenuOpen(false)}
                aria-label={t('common.close')}
                className="grid h-11 w-11 place-items-center rounded-full border border-ink/15 text-ink"
              >
                <CloseIcon />
              </button>
            </div>

            <nav
              className="flex flex-1 flex-col justify-start overflow-y-auto px-6 py-5"
              aria-label={t('common.menu')}
            >
              <span className="eyebrow block text-ink/50">{t('nav.quick')}</span>
              <div className="mt-1 grid gap-0.5">
                {primaryNav.map((item, index) => (
                  <motion.div
                    key={item.key}
                    initial={{ opacity: 0, y: 12 }}
                    animate={{ opacity: 1, y: 0 }}
                    transition={{ delay: 0.12 + index * 0.05, duration: 0.5, ease: [0.22, 1, 0.36, 1] }}
                  >
                    {item.to ? (
                      <NavLink
                        to={item.to}
                        onClick={() => setMenuOpen(false)}
                        className="block py-2 font-display text-[1.5rem] leading-tight text-ink"
                      >
                        {t(item.key)}
                      </NavLink>
                    ) : (
                      <SectionLink
                        id={item.id}
                        onClick={() => setMenuOpen(false)}
                        className="block py-2 font-display text-[1.5rem] leading-tight text-ink"
                      >
                        {t(item.key)}
                      </SectionLink>
                    )}
                  </motion.div>
                ))}
              </div>

              <div className="mt-5 border-t border-ink/10 pt-4">
                <span className="eyebrow block text-ink/50">{t('nav.explore')}</span>
                <div className="mt-2 grid grid-cols-2 gap-x-4 gap-y-1">
                  {moreNav.map((item) =>
                    item.to ? (
                      <NavLink
                        key={item.key}
                        to={item.to}
                        onClick={() => setMenuOpen(false)}
                        className="py-1.5 text-[0.9375rem] text-ink/75 transition hover:text-ink"
                      >
                        {t(item.key)}
                      </NavLink>
                    ) : (
                      <SectionLink
                        key={item.key}
                        id={item.id}
                        onClick={() => setMenuOpen(false)}
                        className="py-1.5 text-[0.9375rem] text-ink/75 transition hover:text-ink"
                      >
                        {t(item.key)}
                      </SectionLink>
                    )
                  )}
                </div>
              </div>

              {categories.length > 0 && (
                <div className="mt-4 border-t border-ink/10 pt-4">
                  <span className="eyebrow block text-ink/50">{t('nav.products')}</span>
                  <div className="mt-2 flex flex-wrap gap-x-5 gap-y-2">
                    {categories.map((category) => (
                      <NavLink
                        key={category.id || category.slug}
                        to={category.slug ? paths.category(category.slug) : paths.products}
                        onClick={() => setMenuOpen(false)}
                        className="py-1 text-sm text-ink/75 transition hover:text-ink"
                      >
                        {localizedName(category, lang)}
                      </NavLink>
                    ))}
                  </div>
                </div>
              )}
            </nav>

            <div className="border-t border-ink/10 px-5 pb-[max(1.5rem,env(safe-area-inset-bottom))] pt-5">
              <div className="mb-4 flex items-center justify-between gap-3">
                <OpenNowBadge />
                <LanguageSwitch />
              </div>
              <div className="grid gap-2.5">
                <a
                  href={buildWhatsAppLink({
                    context: t('wa.contexts.general'),
                    lang,
                    page: t('wa.pages.home'),
                  })}
                  target="_blank"
                  rel="noopener noreferrer"
                  onClick={() => track('whatsapp_click', { source: 'mobile_menu', lang })}
                  className="flex min-h-[3.25rem] items-center justify-center gap-2.5 rounded-full bg-green font-medium text-ivory"
                >
                  <WhatsAppIcon className="h-5 w-5" />
                  {t('common.whatsappUs')}
                </a>
                <a
                  href={buildTelLink()}
                  onClick={() => track('call_click', { source: 'mobile_menu' })}
                  className="flex min-h-[3.25rem] items-center justify-center gap-2.5 rounded-full border border-ink/20 font-medium text-ink"
                >
                  <PhoneIcon className="h-[1.15rem] w-[1.15rem]" />
                  {displayPhone()}
                </a>
                <button
                  type="button"
                  onClick={() => {
                    setMenuOpen(false)
                    openQuote('mobile_menu')
                  }}
                  className="pt-2 text-start text-small text-ink/65"
                >
                  {t('quote.open')} →
                </button>
              </div>
            </div>
          </motion.div>
        ) : null}
      </AnimatePresence>
    </>
  )
}
