# TASK-601: Customer Order History & Real-Time Status Tracking

**Task ID:** `TASK-601`  
**Phase:** Phase 6: Customer Order Management & Order Tracking  
**Priority:** High  
**Estimated Complexity:** Medium  
**Dependencies:** `TASK-501`  

---

## 1. Objective
Implement the Customer Order History page at `/account/orders`, fetching all past orders for the authenticated user from `/api/orders/user/{userId}`, displaying order cards with order numbers, dates, status badges, item summaries, and quick action buttons.

---

## 2. Description & Required Work

1. **API Integration & Query Hook:**
   - Create `src/hooks/useOrdersQuery.js`:
     - Query key: `['orders', 'user', userId]`.
     - Fetch: `GET /api/orders/user/{userId}`.
     - Returns list of `OrderDto`: `{ id, orderNumber, totalAmount, status, paymentStatus, paymentMethod, orderItems, shippingAddress, createdAt }`.
   - **Note on Payments:** The standalone endpoint `GET /api/payments/user/{userId}` returns a stub ("will be implemented soon") in the backend. Payment tracking and status for orders must rely on the `OrderDto.PaymentStatus` and embedded `Order.PaymentDetails` rather than a separate payments API call.
2. **Order History View (`src/pages/account/Orders.jsx`):**
   - Filter Tabs: "All Orders", "In Progress", "Delivered", "Cancelled".
   - Order Card Component (`src/components/orders/OrderCard.jsx`):
     - Order Number (e.g. `#ORD-2026-0042`) and order date formatted in locale style.
     - Status Badge with color-coding:
       - `Pending` (amber): "Order Placed / Pending Payment"
       - `Processing` (blue): "Preparing Equipment"
       - `Shipped` (indigo): "Out for Delivery / Technician Dispatched"
       - `Delivered` (green): "Delivered & Installed"
       - `Cancelled` (red): "Cancelled"
       - `PaymentFailed` (rose): "Payment Incomplete"
     - Horizontal thumbnails of items with quantity badges (`x2`).
     - Payment Method and Total Amount formatted in currency.
     - Actions:
       - **"View Details & Invoice"** (opens modal or navigates to `/account/orders/{orderId}`).
       - **"Pay Now"** (visible if `isPaymentPending == true`).
       - **"Upload Receipt"** (visible if `paymentMethod == DirectTransfer` and proof not verified).
       - **"Cancel Order"** (visible if `status == Pending`).
3. **Order Cancellation Dialog:**
   - Confirmation dialog prompting the customer before calling `PUT /api/orders/{id}/cancel`.
   - On success, invalidates order query and updates status badge to `Cancelled`.

---

## 3. Relevant Files & Paths
- `src/api/orders.js`
- `src/hooks/useOrdersQuery.js`
- `src/pages/account/Orders.jsx`
- `src/components/orders/OrderCard.jsx`
- `src/i18n/locales/{ar,en}.js`
- `src/App.jsx`

---

## 4. Expected Outcome & Acceptance Criteria
- [ ] Customers can review their complete order history sorted by most recent first.
- [ ] Each order displays accurate status badges synchronized with Admin Dashboard updates.
- [ ] Customers can cancel pending orders with instant UI feedback.
- [ ] Empty state with "Start Shopping" button displays if customer has no orders.

---

## 5. Verification Requirements
- Create an order through checkout; navigate to `/account/orders` and confirm the new order appears.
- Cancel the order and verify the database status updates to `OrderStatus.Cancelled`.
