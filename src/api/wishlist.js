import client from './client'

// Exact backend routes from WishlistsController: /api/Wishlists/user/{userId}/products/{productId}
export const wishlistApi = {
  getUserWishlist: (userId) => client.get(`/Wishlists/user/${userId}`),
  addProduct: (userId, productId) =>
    client.post(`/Wishlists/user/${userId}/products/${productId}`),
  removeProduct: (userId, productId) =>
    client.delete(`/Wishlists/user/${userId}/products/${productId}`),
  isInWishlist: (userId, productId) =>
    client.get(`/Wishlists/user/${userId}/products/${productId}`),
  clearWishlist: (userId) => client.delete(`/Wishlists/user/${userId}`),
}

export default wishlistApi
