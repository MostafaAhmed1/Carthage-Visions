/**
 * Render smoke test: renders every route to HTML in Node so runtime errors,
 * missing providers, broken translations and bad SEO data surface without a
 * browser.
 *
 *   node scripts/ssr-smoke.mjs            # both languages, all routes
 *   node scripts/ssr-smoke.mjs en         # one language
 */
import { createServer } from 'vite'
import { writeFile } from 'node:fs/promises'
import os from 'node:os'
import path from 'node:path'
import React from 'react'
import { renderToString } from 'react-dom/server'
import { MemoryRouter, Routes, Route } from 'react-router-dom'
import { I18nextProvider } from 'react-i18next'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { HelmetProvider } from './helmet-stub.js'

// React Router calls useLayoutEffect on the server. The smoke harness renders
// to a string only, so map it to useEffect instead of emitting SSR warnings.
React.useLayoutEffect = React.useEffect

const queryClient = new QueryClient({
  defaultOptions: {
    // Render smoke must stay offline and deterministic: no live API calls from
    // React Query, and therefore no open sockets keeping Node alive after the
    // assertions finish (N7 is enforced separately by the contract gates).
    queries: { retry: false, enabled: false },
  },
})

const vite = await createServer({
  server: { middlewareMode: true },
  appType: 'custom',
  logLevel: 'error',
  resolve: { alias: { 'react-helmet-async': '/scripts/helmet-stub.js' } },
})

const load = (path) => vite.ssrLoadModule(path)

const i18n = (await load('/src/i18n/index.js')).default
const { buildWhatsAppLink } = await load('/src/lib/whatsapp.js')
const { NUMBERING_SYSTEM } = await load('/src/lib/format.js')
const { QuoteProvider } = await load('/src/lib/quoteContext.jsx')
const Layout = (await load('/src/components/layout/Layout.jsx')).default

const pages = {
  home: (await load('/src/pages/Home.jsx')).default,
  solutions: (await load('/src/pages/Solutions.jsx')).default,
  solution: (await load('/src/pages/SolutionDetail.jsx')).default,
  services: (await load('/src/pages/Services.jsx')).default,
  survey: (await load('/src/pages/SiteSurvey.jsx')).default,
  support: (await load('/src/pages/Support.jsx')).default,
  projects: (await load('/src/pages/Projects.jsx')).default,
  project: (await load('/src/pages/ProjectDetail.jsx')).default,
  about: (await load('/src/pages/About.jsx')).default,
  blog: (await load('/src/pages/Blog.jsx')).default,
  post: (await load('/src/pages/BlogPost.jsx')).default,
  faq: (await load('/src/pages/Faq.jsx')).default,
  contact: (await load('/src/pages/Contact.jsx')).default,
  privacy: (await load('/src/pages/Privacy.jsx')).default,
  terms: (await load('/src/pages/Terms.jsx')).default,
  notFound: (await load('/src/pages/NotFound.jsx')).default,
  products: (await load('/src/pages/Products.jsx')).default,
  category: (await load('/src/pages/ProductCategory.jsx')).default,
  detail: (await load('/src/pages/ProductDetail.jsx')).default,
  packages: (await load('/src/pages/Packages.jsx')).default,
  offer: (await load('/src/pages/Offer.jsx')).default,
  brands: (await load('/src/pages/Brands.jsx')).default,
  cart: (await load('/src/pages/Cart.jsx')).default,
  checkout: (await load('/src/pages/Checkout.jsx')).default,
  login: (await load('/src/pages/auth/Login.jsx')).default,
  register: (await load('/src/pages/auth/Register.jsx')).default,
  forgotPassword: (await load('/src/pages/auth/ForgotPassword.jsx')).default,
  resetPassword: (await load('/src/pages/auth/ResetPassword.jsx')).default,
  account: (await load('/src/pages/account/AccountLayout.jsx')).default,
  profile: (await load('/src/pages/account/Profile.jsx')).default,
  addresses: (await load('/src/pages/account/Addresses.jsx')).default,
  orders: (await load('/src/pages/account/Orders.jsx')).default,
  order: (await load('/src/pages/account/OrderDetail.jsx')).default,
  wishlist: (await load('/src/pages/account/Wishlist.jsx')).default,
  paymentResult: (await load('/src/pages/PaymentResult.jsx')).default,
}

const cases = [
  { name: 'home', Page: pages.home, path: '/', expect: ['id="products"', 'id="how"', 'id="faq"'] },
  {
    name: 'products',
    Page: pages.products,
    path: '/products',
    expect: ['role="radiogroup"', 'animate-pulse'],
  },
  {
    name: 'category',
    Page: pages.category,
    path: '/products/cctv',
    route: '/products/:legacyParam',
    params: { legacyParam: 'cctv' },
    expect: ['animate-pulse'],
  },
  {
    name: 'detail',
    Page: pages.detail,
    path: '/products/cctv/dome-indoor-4mp',
    route: '/products/:categorySlug/:productSlug',
    params: { categorySlug: 'cctv', productSlug: 'dome-indoor-4mp' },
    expect: ['animate-pulse'],
  },
  {
    name: 'packages',
    Page: pages.packages,
    path: '/packages',
    expect: ['shop-secure', 'premium-estate'],
    expectFor: { ar: 'ر.ع', en: 'OMR' },
  },
  { name: 'brands', Page: pages.brands, path: '/brands', expect: ['Mirqab', 'Sahil'] },
  {
    name: 'solutions',
    Page: pages.solutions,
    path: '/solutions',
    expect: ['/solutions/homes-villas', '/solutions/warehouses-sites', 'wa.me'],
  },
  {
    name: 'solution',
    Page: pages.solution,
    path: '/solutions/homes-villas',
    route: '/solutions/:slug',
    params: { slug: 'homes-villas' },
    expect: ['/packages#villa-essential', '/projects/villa-al-khoud', 'wa.me'],
  },
  { name: 'services', Page: pages.services, path: '/services', expect: ['wa.me', '/site-survey'] },
  {
    name: 'survey',
    Page: pages.survey,
    path: '/site-survey',
    expect: ['wa.me', 'tel:', 'bottom-0'],
    expectFor: { ar: 'معاينة مجانية', en: 'Free site survey' },
  },
  {
    name: 'support',
    Page: pages.support,
    path: '/support',
    expect: ['wa.me'],
    expectFor: { ar: 'أساسي', en: 'Essential' },
  },
  {
    name: 'projects',
    Page: pages.projects,
    path: '/projects',
    expect: ['/projects/villa-al-khoud', 'role="radiogroup"'],
  },
  {
    name: 'project',
    Page: pages.project,
    path: '/projects/villa-al-khoud',
    route: '/projects/:slug',
    params: { slug: 'villa-al-khoud' },
    expect: ['/solutions/homes-villas', '/packages#villa-essential', 'wa.me'],
  },
  {
    name: 'about',
    Page: pages.about,
    path: '/about',
    expect: ['wa.me', 'tel:'],
    expectFor: { ar: 'قصتنا', en: 'Our story' },
  },
  {
    name: 'blog',
    Page: pages.blog,
    path: '/blog',
    expect: ['/blog/choosing-cameras-for-a-villa', '/blog/night-vision-explained', 'role="search"'],
  },
  {
    name: 'post',
    Page: pages.post,
    path: '/blog/night-vision-explained',
    route: '/blog/:slug',
    params: { slug: 'night-vision-explained' },
    expect: ['wa.me', 'tel:', '/blog/remote-viewing-safely'],
    expectFor: { ar: 'قراءة', en: 'min read' },
  },
  {
    name: 'faq',
    Page: pages.faq,
    path: '/faq',
    expect: ['aria-expanded', 'role="search"', 'wa.me'],
  },
  {
    name: 'offer',
    Page: pages.offer,
    path: '/offer',
    expect: ['id="offer-picks"', 'id="offer-order"'],
    expectFor: { ar: 'اطلب الآن', en: 'Order now' },
  },
  {
    name: 'contact',
    Page: pages.contact,
    path: '/contact',
    expect: ['tel:', 'wa.me', 'maps.google.com/maps?q='],
    expectFor: { ar: 'مفتوح الآن', en: 'Open now' },
  },
  {
    name: 'privacy',
    Page: pages.privacy,
    path: '/privacy',
    expect: ['tel:'],
    expectFor: { ar: 'الخصوصية', en: 'Privacy' },
  },
  {
    name: 'terms',
    Page: pages.terms,
    path: '/terms',
    expect: ['wa.me'],
    expectFor: { ar: 'الشروط', en: 'Terms' },
  },
  {
    name: 'detail-404',
    Page: pages.detail,
    path: '/products/cctv/does-not-exist',
    route: '/products/:categorySlug/:productSlug',
    params: { categorySlug: 'cctv', productSlug: 'does-not-exist' },
    expect: ['animate-pulse'],
    noThrow: true,
  },
  {
    name: 'cart',
    Page: pages.cart,
    path: '/cart',
    expect: ['aria-live'],
    expectFor: { ar: 'سلتك فارغة', en: 'Your cart is empty' },
  },
  {
    name: 'checkout',
    Page: pages.checkout,
    path: '/checkout',
    expect: ['animate-pulse'],
  },
  {
    name: 'auth-login',
    Page: pages.login,
    path: '/auth/login',
    expect: ['<form'],
    expectFor: { ar: 'تسجيل الدخول', en: 'Sign In' },
  },
  {
    name: 'auth-register',
    Page: pages.register,
    path: '/auth/register',
    expect: ['<form'],
    expectFor: { ar: 'إنشاء حساب جديد', en: 'Create an Account' },
  },
  {
    name: 'auth-forgot-password',
    Page: pages.forgotPassword,
    path: '/auth/forgot-password',
    expect: ['<form'],
    expectFor: { ar: 'استعادة كلمة المرور', en: 'Reset Password' },
  },
  {
    name: 'auth-reset-password',
    Page: pages.resetPassword,
    path: '/auth/reset-password?token=smoke&email=test@example.test',
    expect: ['<form'],
    expectFor: { ar: 'تعيين كلمة مرور جديدة', en: 'Set New Password' },
  },
  {
    name: 'account',
    Page: pages.account,
    path: '/account',
    expect: ['/account/profile', '/account/orders'],
    expectFor: { ar: 'الملف الشخصي والأمان', en: 'Profile &amp; Security' },
  },
  {
    name: 'account-profile',
    Page: pages.profile,
    path: '/account/profile',
    expect: ['<form'],
  },
  {
    name: 'account-addresses',
    Page: pages.addresses,
    path: '/account/addresses',
    expect: ['animate-pulse'],
  },
  {
    name: 'account-orders',
    Page: pages.orders,
    path: '/account/orders',
    expect: ['animate-pulse'],
  },
  {
    name: 'account-order',
    Page: pages.order,
    path: '/account/orders/11111111-1111-1111-1111-111111111111',
    route: '/account/orders/:orderId',
    params: { orderId: '11111111-1111-1111-1111-111111111111' },
    expect: ['animate-pulse'],
  },
  {
    name: 'account-wishlist',
    Page: pages.wishlist,
    path: '/account/wishlist',
    expect: ['animate-pulse'],
  },
  {
    name: 'payment-result',
    Page: pages.paymentResult,
    path: '/payment-result?tran_ref=smoke-ref',
    expect: ['animate-pulse'],
    expectFor: { ar: 'جارٍ تأكيد الدفع', en: 'Confirming your payment' },
  },
]

const languages = process.argv[2] ? [process.argv[2]] : ['ar', 'en']
let failures = 0

for (const lang of languages) {
  await i18n.changeLanguage(lang)
  for (const test of cases) {
    let html = ''
    let error = null
    try {
      html = renderToString(
        React.createElement(
          HelmetProvider,
          null,
          React.createElement(
            QueryClientProvider,
            { client: queryClient },
            React.createElement(
              I18nextProvider,
              { i18n },
              React.createElement(
                QuoteProvider,
                null,
                React.createElement(
                  MemoryRouter,
                  { initialEntries: [test.path] },
                  React.createElement(
                    Layout,
                    null,
                    React.createElement(
                      Routes,
                      null,
                      React.createElement(Route, {
                        path: test.route ?? '*',
                        element: React.createElement(test.Page),
                      }),
                    ),
                  ),
                ),
              ),
            ),
          ),
        ),
      )
    } catch (e) {
      error = e
    }

    const expected = test.expectFor ? [...test.expect, test.expectFor[lang]] : test.expect
    const checks = expected.map((needle) => [needle, html.includes(needle)])
    const ok = !error && checks.every(([, pass]) => pass)
    if (!ok) failures += 1
    console.log(`${ok ? '✓' : '✗'} [${lang}] ${test.name}`)
    if (error) console.log('   threw:', error.message)
    for (const [needle, pass] of checks) if (!pass) console.log(`   missing: ${needle}`)
    await writeFile(path.join(os.tmpdir(), `cv-${lang}-${test.name}.html`), html)
  }

  // The detail page needs live product data, so assert the WhatsApp prefill
  // deterministically instead of depending on an unavailable backend.
  const decoded = (link) => decodeURIComponent(link.split('?text=')[1] || '')
  const fmt = (value) => new Intl.NumberFormat(lang === 'ar' ? 'ar-OM' : 'en-OM', { numberingSystem: NUMBERING_SYSTEM }).format(value)
  const productUrl = 'https://example.test/products/cctv/dome-indoor-4mp'

  const waLink = buildWhatsAppLink({ rawText: productUrl, lang, page: 'smoke' })
  const hasProductUrl = waLink.includes(encodeURIComponent(productUrl))
  console.log(`${hasProductUrl ? '✓' : '✗'} [${lang}] whatsapp prefilled with product URL`)
  if (!hasProductUrl) failures += 1

  // Structured payloads must carry model + live price + category + URL, and a
  // two-item cart must carry exact quantities and the server-derived total.
  const productText = decoded(
    buildWhatsAppLink({
      product: {
        name: lang === 'ar' ? 'كاميرا قبّة 4 ميجابكسل' : '4MP dome camera',
        price: 42,
        category: lang === 'ar' ? 'الكاميرات' : 'Cameras',
        url: productUrl,
      },
      lang,
      page: 'smoke',
    })
  )
  const productOk =
    productText.includes(fmt(42)) &&
    productText.includes(productUrl) &&
    (lang === 'ar'
      ? productText.includes('السعر') && productText.includes('التصنيف')
      : productText.includes('Price') && productText.includes('Category'))
  console.log(`${productOk ? '✓' : '✗'} [${lang}] whatsapp product inquiry is complete`)
  if (!productOk) {
    console.log('    ', productText.replace(/\n/g, ' | '))
    failures += 1
  }

  const cartText = decoded(
    buildWhatsAppLink({
      cart: {
        items: [
          { name: lang === 'ar' ? 'كاميرا قبّة' : 'Dome camera', quantity: 4, price: 20 },
          { name: lang === 'ar' ? 'جهاز تسجيل' : 'Recorder', quantity: 1, price: 200 },
        ],
        total: 220,
      },
      lang,
      page: 'smoke',
    })
  )
  const cartOk =
    cartText.includes(fmt(220)) &&
    cartText.includes(lang === 'ar' ? 'عدد 4' : 'x4') &&
    cartText.includes(lang === 'ar' ? 'محتويات سلتي' : 'my cart')
  console.log(`${cartOk ? '✓' : '✗'} [${lang}] whatsapp cart inquiry is complete`)
  if (!cartOk) failures += 1
}

await vite.close()
console.log(failures ? `\n${failures} check(s) failed.` : '\nAll routes rendered cleanly.')
// Explicit exit: Vite's dev server watchers can keep the event loop alive even
// after close(), which would hang CI despite a successful render pass.
process.exit(failures ? 1 : 0)
