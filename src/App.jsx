import { lazy, Suspense, useEffect, useState } from 'react'
import { Navigate, Route, Routes, useLocation, useParams } from 'react-router-dom'
import { AnimatePresence, MotionConfig } from 'framer-motion'
import { HelmetProvider } from 'react-helmet-async'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { useTranslation } from 'react-i18next'
import Layout from './components/layout/Layout'
import ErrorBoundary from './components/layout/ErrorBoundary'
import PageTransition from './components/layout/PageTransition'
import { PageSkeleton, DetailSkeleton } from './components/ui/Skeleton'
import { QuoteProvider } from './lib/quoteContext'
import { initAnalytics, pageview } from './lib/analytics'
import { readConsent, CONSENT_EVENT } from './lib/consent'
import { getAttribution, captureAttribution } from './lib/attribution'
import analyticsApi from './api/analytics'
import contactApi from './api/contact'
import { setRuntimeContact } from './lib/contact'
import { PAGE_META_EVENT } from './lib/pageMeta'
import shop from './config/shop'
import i18n from './i18n'

const Home = lazy(() => import('./pages/Home'))
const Products = lazy(() => import('./pages/Products'))
const ProductCategory = lazy(() => import('./pages/ProductCategory'))
const ProductDetail = lazy(() => import('./pages/ProductDetail'))
const Packages = lazy(() => import('./pages/Packages'))
const Brands = lazy(() => import('./pages/Brands'))
const Solutions = lazy(() => import('./pages/Solutions'))
const SolutionDetail = lazy(() => import('./pages/SolutionDetail'))
const Services = lazy(() => import('./pages/Services'))
const SiteSurvey = lazy(() => import('./pages/SiteSurvey'))
const Offer = lazy(() => import('./pages/Offer'))
const Support = lazy(() => import('./pages/Support'))
const Projects = lazy(() => import('./pages/Projects'))
const ProjectDetail = lazy(() => import('./pages/ProjectDetail'))
const About = lazy(() => import('./pages/About'))
const Blog = lazy(() => import('./pages/Blog'))
const BlogPost = lazy(() => import('./pages/BlogPost'))
const Faq = lazy(() => import('./pages/Faq'))
const Contact = lazy(() => import('./pages/Contact'))
const Privacy = lazy(() => import('./pages/Privacy'))
const Terms = lazy(() => import('./pages/Terms'))
const NotFound = lazy(() => import('./pages/NotFound'))

const Login = lazy(() => import('./pages/auth/Login'))
const Register = lazy(() => import('./pages/auth/Register'))
const ForgotPassword = lazy(() => import('./pages/auth/ForgotPassword'))
const ResetPassword = lazy(() => import('./pages/auth/ResetPassword'))

const AccountLayout = lazy(() => import('./pages/account/AccountLayout'))
const Profile = lazy(() => import('./pages/account/Profile'))
const Addresses = lazy(() => import('./pages/account/Addresses'))
const OrdersPlaceholder = lazy(() => import('./pages/account/Orders'))
const OrderDetail = lazy(() => import('./pages/account/OrderDetail'))
const WishlistPlaceholder = lazy(() => import('./pages/account/Wishlist'))

const Cart = lazy(() => import('./pages/Cart'))
const Checkout = lazy(() => import('./pages/Checkout'))
const PaymentResult = lazy(() => import('./pages/PaymentResult'))
const DirectTransfer = lazy(() => import('./pages/DirectTransfer'))

import ProtectedRoute from './components/auth/ProtectedRoute'
import CartDrawer from './components/cart/CartDrawer'
import { useProductDetailQuery } from './hooks/useProductDetailQuery'
import { paths } from './lib/paths'

function LegacyProductRedirect({ identifier }) {
  const { data: product, isLoading, isError } = useProductDetailQuery(identifier)

  if (isLoading) return <DetailSkeleton />
  if (isError || !product?.slug || !product?.categorySlug) {
    return <Navigate to={paths.products} replace />
  }
  return <Navigate to={paths.product(product.categorySlug, product.slug)} replace />
}

function LegacyCatalogRoute() {
  const { legacyParam = '' } = useParams()
  if (legacyParam.includes('--')) {
    return page(<LegacyProductRedirect identifier={legacyParam.split('--').pop()} />, <DetailSkeleton />)
  }
  return page(<ProductCategory />)
}

function LegacyProductRoute() {
  const { slug = '' } = useParams()
  return page(<LegacyProductRedirect identifier={slug} />, <DetailSkeleton />)
}

function RouteChangeTracker() {
  const location = useLocation()
  const { i18n } = useTranslation()

  useEffect(() => {
    // AnimatePresence mode="wait" mounts the new page after the old one exits,
    // so document.title is still the previous page's for a while. Seo announces
    // the title it is about to apply; fall back to the live title only if no
    // page announced one.
    const path = location.pathname
    const lang = i18n.language
    let done = false
    let fallback

    const fire = (title) => {
      if (done) return
      done = true
      window.removeEventListener(PAGE_META_EVENT, onPageMeta)
      window.clearTimeout(fallback)
      pageview(path, title || document.title, lang)
    }

    const onPageMeta = (event) => {
      if (event.detail?.title) fire(event.detail.title)
    }

    window.addEventListener(PAGE_META_EVENT, onPageMeta)
    fallback = window.setTimeout(() => fire(document.title), 1500)

    return () => {
      window.removeEventListener(PAGE_META_EVENT, onPageMeta)
      window.clearTimeout(fallback)
    }
  }, [location.pathname, i18n.language])

  return null
}

const page = (element, fallback = <PageSkeleton />) => (
  <PageTransition>
    <Suspense fallback={fallback}>{element}</Suspense>
  </PageTransition>
)

const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      staleTime: 5 * 60 * 1000, // 5 minutes
      gcTime: 15 * 60 * 1000, // 15 minutes
      retry: 1,
      refetchOnWindowFocus: false,
    },
    mutations: {
      retry: 0,
    },
  },
})

export default function App() {
  const location = useLocation()
  const { i18n } = useTranslation()
  const [consent, setConsent] = useState(() => readConsent())

  // First-touch attribution for Meta/Google (UTMs, click ids). No cookies set.
  useEffect(() => {
    captureAttribution()
  }, [])

  // Owner contact channels are public (no cookies, no PII): load once per
  // visit so dashboard edits apply without code changes. Empty fields hide.
  useEffect(() => {
    let cancelled = false
    contactApi
      .getPublic()
      .then((pub) => {
        if (!cancelled) setRuntimeContact(pub && typeof pub === 'object' ? pub : null)
      })
      .catch(() => {
        if (!cancelled) setRuntimeContact(null)
      })
    return () => {
      cancelled = true
    }
  }, [])

  // Analytics only ever loads after an explicit "accept" in the banner.
  // Runtime identifiers come from /api/Analytics/public (owner-editable per
  // client/activity); shop.js stays as the offline fallback. Secrets never
  // reach the browser — the CAPI token lives only on the server.
  useEffect(() => {
    if (consent !== 'accepted') return
    let cancelled = false
    analyticsApi
      .getPublic()
      .then((pub) => (pub && typeof pub === 'object' ? pub : {}))
      .catch(() => ({}))
      .then((pub) => {
        if (cancelled) return
        const enabled = pub.analyticsEnabled ?? pub.AnalyticsEnabled ?? true
        if (enabled === false) return
        const ga4Id =
          pub.ga4MeasurementId ?? pub.Ga4MeasurementId ?? shop.analytics.ga4Id ?? ''
        const metaPixelId =
          pub.metaPixelId ?? pub.MetaPixelId ?? shop.analytics.metaPixelId ?? ''
        const googleAdsId =
          pub.googleAdsConversionId ?? pub.GoogleAdsConversionId ?? ''
        if (!ga4Id && !metaPixelId && !googleAdsId) return
        initAnalytics({ ga4Id, metaPixelId, googleAdsId })
      })
    return () => {
      cancelled = true
    }
  }, [consent])

  useEffect(() => {
    const onChange = (event) => setConsent(event.detail)
    window.addEventListener(CONSENT_EVENT, onChange)
    return () => window.removeEventListener(CONSENT_EVENT, onChange)
  }, [])

  return (
    <HelmetProvider>
      <QueryClientProvider client={queryClient}>
        <MotionConfig reducedMotion="user">
          <QuoteProvider>
          <RouteChangeTracker />
          <Layout>
            <CartDrawer />
            <ErrorBoundary source="route" resetKeys={[location.pathname]}>
            <AnimatePresence mode="wait" initial={false}>
              <Routes location={location} key={location.pathname}>
                <Route path="/" element={page(<Home />)} />
                <Route path="/products" element={page(<Products />)} />
                <Route path="/products/:legacyParam" element={<LegacyCatalogRoute />} />
                <Route
                  path="/products/:categorySlug/:productSlug"
                  element={page(<ProductDetail />, <DetailSkeleton />)}
                />
                <Route
                  path="/product/:slug"
                  element={<LegacyProductRoute />}
                />
                <Route path="/solutions" element={page(<Solutions />)} />
                <Route path="/solutions/:slug" element={page(<SolutionDetail />, <DetailSkeleton />)} />
                <Route path="/services" element={page(<Services />)} />
                <Route path="/site-survey" element={page(<SiteSurvey />)} />
                <Route path="/offer" element={page(<Offer />)} />
                <Route path="/support" element={page(<Support />)} />
                <Route path="/projects" element={page(<Projects />)} />
                <Route path="/projects/:slug" element={page(<ProjectDetail />, <DetailSkeleton />)} />
                <Route path="/packages" element={page(<Packages />)} />
                <Route path="/brands" element={page(<Brands />)} />
                <Route path="/about" element={page(<About />)} />
                <Route path="/blog" element={page(<Blog />)} />
                <Route path="/blog/:slug" element={page(<BlogPost />, <DetailSkeleton />)} />
                <Route path="/faq" element={page(<Faq />)} />
                <Route path="/contact" element={page(<Contact />)} />
                <Route path="/privacy" element={page(<Privacy />)} />
                <Route path="/terms" element={page(<Terms />)} />

                {/* Authentication Routes */}
                <Route path="/auth/login" element={page(<Login />)} />
                <Route path="/auth/register" element={page(<Register />)} />
                <Route path="/auth/forgot-password" element={page(<ForgotPassword />)} />
                <Route path="/auth/reset-password" element={page(<ResetPassword />)} />

                {/* Cart & Checkout */}
                <Route path="/cart" element={page(<Cart />)} />
                <Route
                  path="/checkout"
                  element={
                    <ProtectedRoute>
                      {page(<Checkout />)}
                    </ProtectedRoute>
                  }
                />
                <Route
                  path="/checkout/direct-transfer/:orderId"
                  element={
                    <ProtectedRoute>
                      {page(<DirectTransfer />, <DetailSkeleton />)}
                    </ProtectedRoute>
                  }
                />
                <Route
                  path="/payment-result"
                  element={
                    <ProtectedRoute>
                      {page(<PaymentResult />)}
                    </ProtectedRoute>
                  }
                />

                {/* Protected Customer Account Portal */}
                <Route
                  path="/account"
                  element={
                    <ProtectedRoute>
                      {page(<AccountLayout />)}
                    </ProtectedRoute>
                  }
                >
                  <Route index element={<Profile />} />
                  <Route path="profile" element={<Profile />} />
                  <Route path="addresses" element={<Addresses />} />
                  <Route path="orders" element={<OrdersPlaceholder />} />
                  <Route path="orders/:orderId" element={page(<OrderDetail />, <DetailSkeleton />)} />
                  <Route path="wishlist" element={<WishlistPlaceholder />} />
                </Route>

                <Route path="*" element={page(<NotFound />)} />
              </Routes>
            </AnimatePresence>
            </ErrorBoundary>
          </Layout>
        </QuoteProvider>
      </MotionConfig>
    </QueryClientProvider>
  </HelmetProvider>
  )
}
