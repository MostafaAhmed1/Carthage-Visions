import client from './client'

/**
 * Public runtime contact channels (no secrets). The storefront merges this
 * over the shop.js fallback: before the first owner save (hasRow === false)
 * shop.js applies; afterwards the saved values apply literally, and empty
 * fields hide their links everywhere.
 */
export const contactApi = {
  getPublic: () => client.get('/Contact/public'),
}

export default contactApi
