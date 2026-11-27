# TASK-501: Checkout Flow, Address Selector & Order Creation

**Task ID:** `TASK-501`  
**Phase:** Phase 5: Multi-Method Checkout & Payment Gateway Integration  
**Priority:** Critical  
**Estimated Complexity:** Large  
**Dependencies:** `TASK-402`, `TASK-203`  

---

## 1. Objective
Design and implement a streamlined, conversion-focused multi-step checkout workflow at `/checkout`, handling shipping address selection/creation, order item summary review, discount code application, payment method selection, and order creation via `POST /api/orders`.

---

## 2. Description & Required Work

1. **Route & Checkout Protection:**
   - Create `src/pages/Checkout.jsx` wrapped in `ProtectedRoute`. Unauthenticated users attempting checkout are redirected to `/auth/login` with state returning to `/checkout`.
   - Prevent empty cart access: if cart is empty, redirect to `/products`.
2. **Checkout Steps / Accordion:**
   - **Step 1: Shipping Address:**
     - Fetch user's saved addresses via `GET /api/Users/{id}`.
     - Display address selection cards with default pre-selected.
     - "Add New Address" option with inline form modal to create an address via `POST /api/Users/{userId}/addresses` on the fly.
     - **Important:** Ensure `Country` is explicitly sent as `"Oman"` (or `import.meta.env.VITE_DEFAULT_COUNTRY`) to override the backend's hardcoded default of `"مصر"`.
     - Selected address ID saved in checkout state (`shippingAddressId`).
   - **Step 2: Payment Method Selection:**
     - Render selectable payment method cards with descriptive icons and badges:
       1. **Direct Bank / Wallet Transfer (`PaymentMethod = 1`):** Bank account & digital wallet transfer with proof upload. Note: "Transfer via banking app or mobile wallet and upload transfer receipt".
       2. **Cash on Delivery (`PaymentMethod = 4`):** Note: "Pay upon receiving your equipment or installation handover".
       3. **Online Card Payment (`PaymentMethod = 5`):** Visa, MasterCard, Mada, OmanNet logos. Note: "Secure 3D-Secure payment via AmwalPay".

     > [!IMPORTANT]
     > **Backend PaymentMethod Enum Mapping:**
     > - `DirectTransfer = 1`
     > - `CashOnDelivery = 4`
     > - `AmwalPay = 5`
     > Note that values are non-sequential in backend `PaymentMethod.cs`. Ensure exact numeric integer values are sent.
   - **Step 3: Order Review & Item Summary:**
     - Collapsible order review showing product thumbnails, quantities, unit prices.
     - Subtotal, shipping fee, discount code input with validation.
     - Final Total Amount.
     - Terms of Service and Privacy Policy agreement checkbox.
3. **Order Submission Logic:**
   - Primary action: **"Place Order"** button.
   - Construct payload for `POST /api/orders`:
     ```json
     {
       "userId": "guid",
       "shippingAddressId": "guid",
       "orderItems": [
         { "productId": "guid", "quantity": 1, "unitPrice": 45.00 }
       ],
       "discountCode": "optional_string",
       "paymentMethod": 4 // Enum: DirectTransfer = 1, CashOnDelivery = 4, AmwalPay = 5
     }
     ```
   - On successful order creation:
     - Clear the shopping cart (`useCartStore.getState().clearCart()`).
     - Branch to appropriate payment handler:
       - If `CashOnDelivery`: Navigate to `/account/orders/{orderId}` with success celebration.
       - If `AmwalPay`: Hand off to `TASK-502` payment request handler.
       - If `DirectTransfer`: Hand off to `TASK-503` wallet proof submission screen.

---

## 3. Relevant Files & Paths
- `src/api/orders.js`
- `src/pages/Checkout.jsx`
- `src/components/checkout/AddressSelector.jsx`
- `src/components/checkout/PaymentMethodSelector.jsx`
- `src/components/checkout/OrderReviewSummary.jsx`
- `src/components/auth/ProtectedRoute.jsx`
- `src/i18n/locales/{ar,en}.js`
- `src/App.jsx`

---

## 4. Expected Outcome & Acceptance Criteria
- [ ] Customers can choose from saved addresses or add a new delivery address seamlessly.
- [ ] Payment methods (Cash on Delivery, AmwalPay, Direct Transfer) are clearly presented with visual trust badges.
- [ ] Submitting the checkout calls `POST /api/orders` and creates a valid order with status `Pending`.
- [ ] The user's shopping cart is emptied upon successful order placement.
- [ ] Cash on Delivery orders redirect immediately to the order receipt page.

---

## 5. Verification Requirements
- Complete a test checkout with Cash on Delivery; verify database entry in `Orders` and `OrderItems` tables with `PaymentMethod == 4`.
- Attempt checkout without selecting an address and confirm validation halts submission.
