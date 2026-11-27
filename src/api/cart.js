import client from './client'

export const cartApi = {
  getCart: () => client.get('/Cart'),
  addItem: (dto) => client.post('/Cart/items', dto),
  updateItem: (id, dto) => client.put(`/Cart/items/${id}`, dto),
  removeItem: (id) => client.delete(`/Cart/items/${id}`),
  clearCart: () => client.delete('/Cart'),
  isInCart: (productId) => client.get(`/Cart/products/${productId}`),
  mergeGuestCart: (items) => client.post('/Cart/merge', { items }),
}

export default cartApi
