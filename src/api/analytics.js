import client from './client'

/**
 * Public runtime analytics identifiers (no secrets). The storefront fetches
 * this after cookie consent and merges it over the shop.js fallback before
 * calling initAnalytics. When the backend is unreachable the fallback stays.
 */
export const analyticsApi = {
  getPublic: () => client.get('/Analytics/public'),
}

export default analyticsApi
