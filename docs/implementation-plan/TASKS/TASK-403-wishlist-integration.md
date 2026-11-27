# TASK-403: Customer Wishlist Store, Badges & Dedicated Wishlist View

**Task ID:** `TASK-403`  
**Phase:** Phase 4: Shopping Cart & Wishlist System  
**Priority:** Medium  
**Estimated Complexity:** Medium  
**Dependencies:** `TASK-201`, `TASK-303`  

---

## 1. Objective
Implement the customer wishlist feature, allowing shoppers to save favorite products, view wishlist status indicators across product cards, manage their saved items on a dedicated Wishlist page (`/account/wishlist`), and move items directly from wishlist to cart, integrating with `/api/wishlists/*` endpoints.

---

## 2. Description & Required Work

1. **API Integration & Store Synchronization (`src/stores/wishlistStore.js`):**
   - Connect to `/api/wishlists`:
     - Fetch: `GET /api/wishlists/user/{userId}` -> populates store with `WishlistDto`.
     - Add: `POST /api/wishlists/user/{userId}/products/{productId}`.
     - Remove: `DELETE /api/wishlists/user/{userId}/products/{productId}`.
     - Check: `GET /api/wishlists/user/{userId}/products/{productId}`.
     - Clear: `DELETE /api/wishlists/user/{userId}`.
   - **Important:** `WishlistsController` requires `userId` explicitly in the **URL path** (it is NOT extracted from JWT claims server-side). The frontend must read the authenticated user's ID from `useAuthStore.getState().user.id` and inject it into every wishlist API call.
   - For guests: Store favorited product IDs in `localStorage` (`cv_guest_wishlist`). Upon login, synchronize with the backend.
2. **Wishlist UI Components:**
   - **Wishlist Button (`src/components/ui/WishlistButton.jsx`):**
     - Heart icon with micro-interaction animation (scale pulse and fill on active).
     - Embedded in `ProductCard` (top corner) and `ProductDetail` (beside Add to Cart).
     - Clicking toggles state optimistically with toast confirmation.
   - **Wishlist Page (`src/pages/account/Wishlist.jsx`):**
     - Grid of saved product cards.
     - Card actions:
       - **"Move to Cart"**: Adds product to cart and removes from wishlist.
       - **"Remove"**: Removes item from wishlist.
     - Empty state with "Explore Products" recommendation.
3. **Header Linkage:**
   - Add a Wishlist heart icon with item counter to Header and Customer Account menu.

---

## 3. Relevant Files & Paths
- `src/api/wishlist.js`
- `src/stores/wishlistStore.js`
- `src/components/ui/WishlistButton.jsx`
- `src/pages/account/Wishlist.jsx`
- `src/components/catalog/ProductCard.jsx`
- `src/components/layout/Header.jsx`
- `src/i18n/locales/{ar,en}.js`

---

## 4. Expected Outcome & Acceptance Criteria
- [ ] Clicking the wishlist heart on any card saves or removes the product instantly.
- [ ] Authenticated users have their wishlist persisted in the database table `WishlistItems`.
- [ ] The wishlist page lists all saved items and allows one-click "Move to Cart".
- [ ] Responsive grid layout with consistent brand card styling.

---

## 5. Verification Requirements
- Toggle wishlist status on a product, navigate to `/account/wishlist`, and verify presence.
- Click "Move to Cart" and verify the item appears in the cart while disappearing from the wishlist.
