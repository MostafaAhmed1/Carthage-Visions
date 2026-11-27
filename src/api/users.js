import client from './client'

export const usersApi = {
  getUser: (id) => client.get(`/Users/${id}`),
  updateUser: (id, dto) => client.put(`/Users/${id}`, dto),
  addAddress: (userId, dto) => client.post(`/Users/${userId}/addresses`, dto),
  updateAddress: (userId, addressId, dto) =>
    client.put(`/Users/${userId}/addresses/${addressId}`, dto),
  removeAddress: (userId, addressId) =>
    client.delete(`/Users/${userId}/addresses/${addressId}`),
  setDefaultAddress: (userId, addressId) =>
    client.put(`/Users/${userId}/addresses/${addressId}/default`),
  changePassword: (userId, dto) => client.post(`/Users/${userId}/change-password`, dto),
}

export default usersApi
