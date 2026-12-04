/** Every route in one place, so links and SEO can never drift apart. */
export const paths = {
  home: '/',
  solutions: '/solutions',
  solution: (slug) => `/solutions/${slug}`,
  products: '/products',
  category: (categorySlug) => `/products/${categorySlug}`,
  product: (categorySlug, productSlug) => `/products/${categorySlug}/${productSlug}`,
  packages: '/packages',
  services: '/services',
  survey: '/site-survey',
  support: '/support',
  projects: '/projects',
  project: (slug) => `/projects/${slug}`,
  brands: '/brands',
  about: '/about',
  blog: '/blog',
  post: (slug) => `/blog/${slug}`,
  faq: '/faq',
  offer: '/offer',
  contact: '/contact',
  privacy: '/privacy',
  terms: '/terms',
  account: '/account',
  cart: '/cart',
  checkout: '/checkout',
  paymentResult: '/payment-result',
  directTransfer: (orderId) => `/checkout/direct-transfer/${orderId}`,
  order: (orderId) => `/account/orders/${orderId}`,
}

/** Absolute URL helper for WhatsApp messages and JSON-LD. */
export const absolute = (path, siteUrl) => `${siteUrl.replace(/\/$/, '')}${path}`

export default paths
