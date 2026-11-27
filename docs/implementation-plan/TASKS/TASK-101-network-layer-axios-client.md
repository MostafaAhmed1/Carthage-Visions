# TASK-101: Network Layer, Axios Client & API Client Modules

**Task ID:** `TASK-101`  
**Phase:** Phase 1: Foundation, Network Layer & State Infrastructure  
**Priority:** Critical  
**Estimated Complexity:** Medium  
**Dependencies:** None  

---

## 1. Objective
Establish the foundational HTTP communication layer by implementing a robust Axios client configured with environment variables, base URL proxies, JWT authentication headers, silent token refresh interception, and typed/modular endpoint client functions matching the backend API contracts.

---

## 2. Description & Required Work

1. **Install Networking Packages:**
   - Add `axios` to dependencies.
2. **Environment Configuration:**
   - Create `.env.example` and update `.env` with all required variables:
     ```env
     VITE_API_BASE_URL=/api
     VITE_IMAGE_BASE_URL=http://localhost:5080
     VITE_CURRENCY=OMR
     VITE_DEFAULT_LOCALE=ar
     VITE_DEFAULT_COUNTRY=Oman
     VITE_WHATSAPP_NUMBER=96872500802
     ```
   - Update `vite.config.js` to configure a local development proxy forwarding `/api` and `/uploads` to `http://localhost:5080` (or `http://localhost:5080`) with `changeOrigin: true` and `secure: false` (to accept local self-signed SSL certificates).
3. **Core Axios Instance (`src/api/client.js`):**
   - Create Axios instance with 15s timeout, standard headers (`Accept: application/json`, `Content-Type: application/json`).
   - Request Interceptor: Extract JWT token from storage and attach `Authorization: Bearer <token>`.
   - Response Interceptor:
     - Detect `401 Unauthorized` responses.
     - Implement a retry queue to refresh tokens via `/api/Auth/refresh-token` using the stored refresh token.
     - If refresh fails, emit logout event and clear stored credentials.
     - Unwrap backend `Result<T>` wrappers: if `{ success: true, data: ... }` is returned, return `data`; if `{ success: false, message: ... }`, reject with a descriptive error.
4. **Modular API Services:**
   Create dedicated service modules under `src/api/`:
   - `src/api/auth.js`: `login`, `register`, `refreshToken`, `revokeToken`, `forgotPassword`, `verifyResetCode`, `resetPassword`, `resetPasswordWithToken`.
   - `src/api/products.js`: `getAll(params)`, `getById(id)`, `getByCategory(id, params)`, `search(term, params)`, `getFilters(params)`.
   - `src/api/categories.js`: `getAll()`, `getById(id)`, `getMain()`, `getMainWithProducts(count)`, `getSubCategories(parentId)`.
   - `src/api/cart.js`: `getCart()`, `addItem(dto)`, `updateItem(id, dto)`, `removeItem(id)`, `clearCart()`, `isInCart(productId)`.
   - `src/api/orders.js`: `createOrder(dto)`, `getOrder(id)`, `getUserOrders(userId)`, `cancelOrder(id)`.
   - `src/api/payments.js`: `requestPayment(dto)`, `verifyPayment(tranRef)`.
   - `src/api/directTransfer.js`: `getActiveWallets()`, `submitProof(formData)`, `getProofByOrderId(orderId)`.
   - `src/api/wishlist.js`: `getUserWishlist(userId)`, `addProduct(userId, productId)`, `removeProduct(userId, productId)`, `isInWishlist(userId, productId)`, `clearWishlist(userId)`.
   - `src/api/users.js`: `getUser(id)`, `updateUser(id, dto)`, `addAddress(userId, dto)`, `removeAddress(userId, addressId)`, `setDefaultAddress(userId, addressId)`, `changePassword(userId, dto)`.
   - `src/api/email.js`: `sendContact(dto)`.
5. **Utility Modules (`src/utils/`):**
   Create the following utility files:
   - **`src/utils/currency.js`** — Currency formatting using `Intl.NumberFormat`. Reads `import.meta.env.VITE_CURRENCY`. **Important:** `src/lib/format.js` already exists with `formatDate`, `formatNumber`, and `localizeDigits`. The new `currency.js` should import and re-use `localizeDigits` from `src/lib/format.js` to avoid duplication.
     ```javascript
     import { localizeDigits } from '../lib/format'
     export function formatPrice(amount, lang = 'ar') { ... }
     ```
   - **`src/utils/media.js`** — `resolveImageUrl(path, fallback)` resolves relative backend upload paths to absolute URLs using `VITE_IMAGE_BASE_URL`. Handles both relative paths (`/uploads/...`) and already-absolute `https://` URLs.
   - **`src/utils/validation.js`** — Shared form validation helpers (email regex, password strength regex matching backend pattern `^(?=.*[a-z])(?=.*[A-Z])(?=.*[^\w\d\s])(?=.*[\d]).{6,}$`, phone number format, required field checks).
   - **`src/lib/slugify.js`** — Pure utility converting product names to URL-safe strings for cosmetic URL display (see ADR-008 in `DECISIONS.md`).
6. **ApiImage Component (`src/components/ui/ApiImage.jsx`):**
   - Create a new `ApiImage` component for rendering API-served images using `resolveImageUrl()`.
   - The existing `SmartImage` component handles only local static AVIF/WebP assets from `src/config/media.js` — do NOT modify it for remote URLs.
   - `ApiImage` should support `src` (relative or absolute URL), `alt`, `className`, loading state/skeleton, and a `fallback` prop.
7. **App.jsx Provider Preservation:**
   - When adding new providers in `src/App.jsx` (e.g., `QueryClientProvider`, `ToastProvider`), preserve the existing `<QuoteProvider>` wrapper. The existing `QuoteProvider` from `src/lib/quoteContext.jsx` manages the WhatsApp quote builder and must remain in the tree.
   - Recommended nesting order:
     ```jsx
     <HelmetProvider>
       <QueryClientProvider client={queryClient}>
         <QuoteProvider>  {/* existing — do not remove */}
           {/* new providers here */}
           <Layout>...</Layout>
         </QuoteProvider>
       </QueryClientProvider>
     </HelmetProvider>
     ```

---

## 3. Relevant Files & Paths
- `package.json`
- `vite.config.js`
- `.env.example`
- `src/App.jsx` *(preserve `<QuoteProvider>` — do NOT remove)*
- `src/api/client.js`
- `src/api/auth.js`
- `src/api/products.js`
- `src/api/categories.js`
- `src/api/cart.js`
- `src/api/orders.js`
- `src/api/payments.js`
- `src/api/directTransfer.js`
- `src/api/wishlist.js`
- `src/api/users.js`
- `src/api/email.js`
- `src/utils/currency.js`
- `src/utils/media.js`
- `src/utils/validation.js`
- `src/lib/slugify.js`
- `src/lib/format.js` *(read-only reference — extend via import)*
- `src/components/ui/ApiImage.jsx`

---

## 4. Expected Outcome & Acceptance Criteria
- [ ] `axios` installed and properly bundled.
- [ ] Vite dev proxy routes `/api/*` and `/uploads/*` to the running backend API without CORS or SSL errors.
- [ ] `src/api/client.js` attaches JWT bearer tokens automatically on protected requests.
- [ ] 401 handling automatically queues concurrent requests during token refresh and retries without breaking customer sessions.
- [ ] All 10 API modules map 1:1 to verified backend routes in `ECommerceApp.API/Controllers/`.
- [ ] `src/utils/currency.js`, `src/utils/media.js`, `src/utils/validation.js`, and `src/lib/slugify.js` are created and exported.
- [ ] `src/components/ui/ApiImage.jsx` renders remote API image URLs with loading state and fallback.
- [ ] `src/App.jsx` retains `<QuoteProvider>` in its provider hierarchy.
- [ ] `.env.example` lists all 6 required variables: `VITE_API_BASE_URL`, `VITE_IMAGE_BASE_URL`, `VITE_CURRENCY`, `VITE_DEFAULT_LOCALE`, `VITE_DEFAULT_COUNTRY`, `VITE_WHATSAPP_NUMBER`.

---

## 5. Verification Requirements
- Trigger an API call to `/api/Category/main` through the client and verify a successful 200 response.
- Test 401 token refresh queue with simulated expired token.
- Ensure build succeeds: `npm run build`.
