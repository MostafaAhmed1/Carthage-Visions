/**
 * ASP.NET serializes enums as numbers unless JsonStringEnumConverter is enabled.
 * These maps mirror backend/ECommerceApp.Domain/Enums exactly, and pass through
 * string values so the UI keeps working if the backend switches to string enums.
 */
const ORDER_STATUS = ['Pending', 'Processing', 'Shipped', 'Delivered', 'Cancelled', 'PaymentFailed']

const PAYMENT_STATUS = ['Pending', 'Processing', 'Completed', 'Failed', 'Refunded', 'Cancelled']

const PAYMENT_METHOD = {
  1: 'DirectTransfer',
  4: 'CashOnDelivery',
  5: 'AmwalPay',
  6: 'CreditCard',
  7: 'DebitCard',
  8: 'PayPal',
  9: 'BankTransfer',
}

const nameOf = (value, table) => {
  if (value === null || value === undefined) return ''
  if (typeof value === 'number') return table[value] || ''
  return String(value)
}

export const orderStatusName = (value) => nameOf(value, ORDER_STATUS)
export const paymentStatusName = (value) => nameOf(value, PAYMENT_STATUS)
export const paymentMethodName = (value) => nameOf(value, PAYMENT_METHOD)

export const isDirectTransfer = (method) => paymentMethodName(method) === 'DirectTransfer'
export const isAmwalPay = (method) => paymentMethodName(method) === 'AmwalPay'
