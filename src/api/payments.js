// All payment calls go through the shared client so JWT, Result<T> unwrapping,
// Arabic errors and the idempotency guard behave like every other API call.
import client, { newIdempotencyKey } from './client'

const currency = import.meta.env.VITE_CURRENCY || 'OMR'

/**
 * Backend PaymentRequest requires Currency/CallbackUrl/ReturnUrl even though it
 * uses its own configured AmwalPay URLs. We send the real origin so the contract
 * is satisfied without inventing a fake response.
 */
export function requestPayment(
  { cartId, amount, description, callbackUrl, returnUrl },
  idempotencyKey = newIdempotencyKey()
) {
  const origin = typeof window !== 'undefined' ? window.location.origin : ''
  return client.post(
    '/payments/request',
    {
      cartId: String(cartId),
      amount: Number(amount),
      description,
      currency,
      callbackUrl: callbackUrl || `${origin}/api/payments/callback`,
      returnUrl: returnUrl || `${origin}/api/payments/return`,
    },
    { idempotencyKey }
  )
}

/** Verification only queries state; it never starts a new charge (N2). */
export function verifyPayment(transactionRef) {
  return client.post(`/payments/verify/${encodeURIComponent(transactionRef)}`)
}

export default { requestPayment, verifyPayment }
