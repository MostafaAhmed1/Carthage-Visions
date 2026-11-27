# TASK-401: Cart State Store, Guest Persistence & Server Synchronization

**Task ID:** `TASK-401`  
**Phase:** Phase 4: Shopping Cart & Wishlist System  
**Priority:** Critical  
**Estimated Complexity:** Medium  
**Dependencies:** `TASK-102`, `TASK-201`  

---

## 1. Objective
Implement the complete shopping cart state machine supporting offline/guest browsing persisted in `localStorage`, automatic synchronization with the ASP.NET Core `/api/Cart` API upon authentication, stock conflict resolution, and cart item quantity mutations.

---

## 2. Description & Required Work

1. **Cart Store Logic (`src/stores/cartStore.js`):**
   - **Guest Mode (Unauthenticated):**
     - Items stored as array of `{ productId, productName, productImage, unitPrice, quantity, subtotal }`.
     - `addItem(product, quantity = 1)`: If already in cart, increment quantity up to stock limit; else append new item.
     - `updateQuantity(productId, quantity)`: Clamp between 1 and max stock; if 0, prompt removal.
     - `removeItem(productId)`: Remove from local array.
     - `clearCart()`: Empty array and remove key from `localStorage`.
     - Computed properties: `totalItemsCount`, `subtotalAmount`, `estimatedTax`, `totalAmount`.
   - **Authenticated Mode:**
     - When `isAuthenticated == true`, delegates mutations directly to API endpoints:
       - Fetch: `GET /api/Cart` -> updates store with server-computed cart.
       - Add: `POST /api/Cart/items` with `{ productId, quantity }`.
       - Update: `PUT /api/Cart/items/{cartItemId}` with `{ cartItemId, quantity }`.
       - Remove: `DELETE /api/Cart/items/{cartItemId}`.
       - Clear: `DELETE /api/Cart`.
2. **Guest Cart to Server Merge (`mergeGuestCart`):**
   - When a user logs in (or registers) with items in their guest cart:
     1. Retrieve guest items from `cv_guest_cart`.
     2. Sequentially or concurrently dispatch `POST /api/Cart/items` for each guest item.
     3. Call `GET /api/Cart` to obtain the merged cart from the server.
     4. Clear `cv_guest_cart` from `localStorage`.
     5. Display a toast notification: "Your saved cart items have been synced to your account."
3. **Cart Hook (`src/hooks/useCart.js`):**
   - Provide a clean consumer hook abstracting guest vs authenticated mode for all UI components.

---

## 3. Relevant Files & Paths
- `src/stores/cartStore.js`
- `src/hooks/useCart.js`
- `src/api/cart.js`
- `src/stores/authStore.js`
- `src/components/layout/Header.jsx`

---

## 4. Expected Outcome & Acceptance Criteria
- [ ] Guest users can add items to cart, refresh the browser, and retain all items.
- [ ] Logging in automatically merges guest cart items into the customer's server cart.
- [ ] Cart item count badge in header updates reactively across all routes.
- [ ] Quantity modifications update subtotals instantly with zero lag.
- [ ] Server cart reflects in the database table `CartItems`.

---

## 5. Verification Requirements
- Add 2 items as a guest, log in with an existing user account that already had 1 item, and verify the resulting cart has all 3 items.
- Verify `DELETE /api/Cart` empties both server database records and frontend state.
