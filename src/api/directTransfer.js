import client from './client'

/** Exact DirectTransferController routes. `proofImage` is a separate IFormFile. */
export const directTransferApi = {
  getActiveWallets: () => client.get('/DirectTransfer/wallets/active'),
  // Axios must set the multipart boundary itself; a manual Content-Type breaks it.
  submitProof: (formData) => client.post('/DirectTransfer/submit', formData),
  getProofByOrderId: (orderId) => client.get(`/DirectTransfer/order/${orderId}`),
}

export default directTransferApi
