# TASK-602: Order Details View, Invoice Breakdown & Payment Retry Flow

**Task ID:** `TASK-602`  
**Phase:** Phase 6: Customer Order Management & Order Tracking  
**Priority:** High  
**Estimated Complexity:** Medium  
**Dependencies:** `TASK-601`, `TASK-502`  

---

## 1. Objective
Build the comprehensive Order Details view (`/account/orders/:orderId`), displaying a visual delivery progress timeline, itemized tax invoice breakdown, customer delivery address, payment receipt details, and one-click payment retry for pending or failed transactions.

---

## 2. Description & Required Work

1. **API Integration & Query Hook:**
   - Query key: `['orders', 'detail', orderId]`.
   - Fetch: `GET /api/orders/{orderId}`.
   - If direct transfer order, also query `GET /api/DirectTransfer/order/{orderId}` to display proof submission status and admin verification notes.
   - **Note on Payment History:** Do not invoke `GET /api/payments/user/{userId}` as it is a stub. All payment details must be extracted directly from `OrderDto.PaymentDetails` and `OrderDto.PaymentStatus`.
2. **Order Details View (`src/pages/account/OrderDetail.jsx`):**
   - **Header:** Order Number, creation timestamp, print invoice button.
   - **Visual Status Timeline (`src/components/orders/OrderTimeline.jsx`):**
     - Step progression: Placed -> Confirmed / Payment Verified -> Out for Delivery / Installation -> Completed.
     - Timestamp for each completed milestone.
   - **Itemized Invoice Table:**
     - Product thumbnail, name, SKU/spec, unit price, quantity, line total.
     - Subtotal, discount code applied (with savings amount), delivery fee, total.
   - **Delivery Information Card:**
     - Shipping recipient name, phone number, complete address, delivery notes.
   - **Payment Information Card:**
     - Payment Method, Transaction Reference ID, Payment Status badge.
     - If Direct Transfer: displays uploaded receipt image thumbnail, submission date, and admin feedback notes (e.g. "Approved by admin" or "Please re-upload clearer receipt").
3. **Pending Payment Retry Flow:**
   - If `order.isPaymentPending == true`:
     - Display a prominent alert banner: "Payment for this order has not been completed."
     - Action button: **"Complete Payment Now"**.
     - Tapping button triggers `POST /api/payments/request` with `cartId: orderId` and redirects to AmwalPay, allowing customers to pay for pending orders without recreating their basket.
4. **Printable Invoice Styles:**
   - Include print-specific CSS (`@media print`) so customers can print or save a clean PDF invoice receipt.

---

## 3. Relevant Files & Paths
- `src/api/orders.js`
- `src/api/payments.js`
- `src/pages/account/OrderDetail.jsx`
- `src/components/orders/OrderTimeline.jsx`
- `src/components/orders/InvoiceBreakdown.jsx`
- `src/i18n/locales/{ar,en}.js`

---

## 4. Expected Outcome & Acceptance Criteria
- [ ] Customers can view the complete itemized breakdown of any past or active order.
- [ ] Visual timeline clearly communicates current order fulfillment status.
- [ ] Customers with pending AmwalPay payments can resume and complete checkout with one click.
- [ ] Direct Transfer proof images and admin verification status are visible to the customer.
- [ ] Invoices can be cleanly printed via browser print dialog.

---

## 5. Verification Requirements
- Navigate to an order detail page, test print dialog preview, and confirm layout format.
- Click "Complete Payment Now" on a pending order and verify AmwalPay checkout URL generation.
