# TASK-502: AmwalPay Payment Gateway Redirect & Verification (/payment-result)

**Task ID:** `TASK-502`  
**Phase:** Phase 5: Multi-Method Checkout & Payment Gateway Integration  
**Priority:** Critical  
**Estimated Complexity:** Large  
**Dependencies:** `TASK-501`  

---

## 1. Objective
Implement the AmwalPay payment gateway integration flow, requesting a hosted payment page redirect URL from `/api/payments/request` upon order creation, handling customer redirection to AmwalPay 3D-Secure, and creating the `/payment-result` landing page to verify transaction status via `/api/payments/verify/{transactionRef}`.

---

## 2. Description & Required Work

1. **AmwalPay Initiation Flow (`src/api/payments.js`):**
   - When customer selects AmwalPay and submits checkout:
     1. Create the order via `POST /api/orders` -> receive `orderId` and `totalAmount`.
     2. Call `POST /api/payments/request` with payload:
        ```json
        {
          "cartId": "orderId",
          "amount": 120.00,
          "description": "Order #ORD-12345 - Carthage Visions"
        }
        ```
     3. Backend returns `{ redirectUrl: "https://test.amwalpg.com:14443/..." }`.
     4. Display loading overlay: "Redirecting to secure payment gateway..." and perform browser redirect: `window.location.href = redirectUrl`.
2. **AmwalPay Callback & Return Architecture:**
   - AmwalPay notifies the backend via webhook: `POST /api/payments/callback` (already implemented in backend).
   - Upon customer completion, AmwalPay returns to backend `POST /api/payments/return`, which redirects browser to:
     `{WebsiteBaseUrl}/payment-result?tranRef={orderId}`.
3. **Payment Result Page (`src/pages/PaymentResult.jsx`):**
   - Parse `tranRef` query parameter from URL.
   - Polling / Verification:
     - Call `POST /api/payments/verify/{tranRef}`.
     - Handle polling with retry logic (up to 4 attempts with 1s delay) while backend processes webhook.
   - States:
     - **Verifying:** Loading spinner with "Confirming payment with your bank...".
     - **Success (PaymentStatus == Completed):**
       - Congratulatory badge, transaction ID, order number, amount paid, and payment timestamp.
       - Buttons: "View Order Details" (`/account/orders/{orderId}`) and "Continue Shopping".
     - **Failed / Cancelled (PaymentStatus == Failed):**
       - Error explanation banner (e.g. "Card declined or cancelled by user").
       - Buttons: "Try Again / Pay Now" (re-initiates payment for the pending order) and "Change Payment Method".

---

## 3. Relevant Files & Paths
- `src/api/payments.js`
- `src/pages/PaymentResult.jsx`
- `src/components/checkout/PaymentMethodSelector.jsx`
- `src/i18n/locales/{ar,en}.js`
- `src/App.jsx`

---

## 4. Expected Outcome & Acceptance Criteria
- [ ] Selecting AmwalPay during checkout obtains a valid redirect URL and transitions the customer to AmwalPay.
- [ ] Returning from AmwalPay to `/payment-result?tranRef=...` verifies the transaction against `/api/payments/verify/{transactionRef}`.
- [ ] Successful payments update the UI to confirmed state with invoice details.
- [ ] Failed payments display error feedback and provide an instant one-click retry path without creating duplicate orders.

---

## 5. Verification Requirements
- Simulate or execute AmwalPay payment request; verify response contains valid `redirectUrl`.
- Test `/payment-result?tranRef={validOrderId}` and verify payment verification displays success card.
