import client, { newIdempotencyKey } from './client'

export const ordersApi = {
  // One key per checkout attempt: a repeated click returns the original order.
  createOrder: (dto, idempotencyKey = newIdempotencyKey()) =>
    client.post('/orders', dto, { idempotencyKey }),
  getOrder: (id) => client.get(`/orders/${id}`),
  getUserOrders: (userId) => client.get(`/orders/user/${userId}`),
  cancelOrder: (id) => client.put(`/orders/${id}/cancel`),
}

export default ordersApi
