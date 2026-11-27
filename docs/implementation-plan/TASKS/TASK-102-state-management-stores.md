# TASK-102: State Management Setup (Zustand & TanStack Query)

**Task ID:** `TASK-102`  
**Phase:** Phase 1: Foundation, Network Layer & State Infrastructure  
**Priority:** Critical  
**Estimated Complexity:** Medium  
**Dependencies:** `TASK-101`  

---

## 1. Objective
Install and configure TanStack Query v5 for asynchronous server state caching and Zustand for lightweight, reactive client stores (Authentication, Cart, Wishlist), establishing clean separation of concerns and reactivity across the entire application.

---

## 2. Description & Required Work

1. **Install Dependencies:**
   - Add `@tanstack/react-query` and `zustand` to dependencies.
2. **TanStack Query Provider Setup:**
   - Create a configured `QueryClient` with standard options:
     - `staleTime`: 5 minutes for catalogue/category data, 0 for cart/orders.
     - `gcTime`: 15 minutes.
     - `retry`: 1 retry for queries, 0 for mutations.
     - `refetchOnWindowFocus`: false.
   - Wrap the component tree in `src/App.jsx` with `<QueryClientProvider client={queryClient}>`.
3. **Core Zustand Stores:**
   - **`src/stores/authStore.js`:**
     - State: `user` (decoded user object), `token` (JWT), `refreshToken`, `isAuthenticated`, `isLoading`.
     - Actions: `setAuth({ token, refreshToken, user })`, `logout()`, `updateUser(partialUser)`.
     - Persistence: Sync with `localStorage` under key `cv_auth_session`.
   - **`src/stores/cartStore.js`:**
     - State: `items` (array of `{ productId, product, quantity, unitPrice }`), `isDrawerOpen`, `isLoading`.
     - Actions: `openDrawer()`, `closeDrawer()`, `toggleDrawer()`, `setItems(items)`, `clearCart()`.
     - Persistence: Guest cart stored in `localStorage` under `cv_guest_cart`.
   - **`src/stores/wishlistStore.js`:**
     - State: `itemIds` (Set/Array of product Guids), `isLoading`.
     - Actions: `toggleWishlist(productId)`, `setWishlist(ids)`, `clearWishlist()`.
     - Persistence: Stored in `localStorage` under `cv_wishlist`.

---

## 3. Relevant Files & Paths
- `package.json`
- `src/App.jsx`
- `src/main.jsx`
- `src/stores/authStore.js`
- `src/stores/cartStore.js`
- `src/stores/wishlistStore.js`

---

## 4. Expected Outcome & Acceptance Criteria
- [ ] `@tanstack/react-query` and `zustand` installed and bundled without conflicts.
- [ ] `QueryClientProvider` initialized in `App.jsx` without impacting existing `HelmetProvider` or `QuoteProvider`.
- [ ] Auth, Cart, and Wishlist stores export clean selector hooks (`useAuthStore`, `useCartStore`, `useWishlistStore`).
- [ ] Stored state seamlessly rehydrates on initial page refresh from `localStorage`.

---

## 5. Verification Requirements
- Mount a test component subscribing to `useAuthStore` and verify reactive updates when calling `setAuth`.
- Verify that `localStorage.getItem('cv_guest_cart')` retains state across page reloads.
- Run `npm run lint` and `npm run build` to confirm zero compilation errors.
