# Architectural Decisions & Technical Records (ADRs)

**Project:** Carthage Visions — Production E-Commerce Transformation  
**Document Version:** 1.0  
**Status:** Approved & Baselined  

---

## ADR-001: State Management Selection (Zustand + TanStack Query)

### Context
Carthage Visions is a React 18 single-page application currently relying only on basic React Context for a quote modal. Transforming it into an E-Commerce application introduces complex state requirements: server data caching (products, categories, orders), transient client state (modals, drawers, toasts), and persistent client state (authentication tokens, guest cart, wishlist).

### Decision
Adopt a hybrid approach:
- **TanStack Query (React Query v5):** For all server-side asynchronous data fetching, automatic caching, garbage collection, and mutation invalidation.
- **Zustand:** For local and persistent client stores (`authStore`, `cartStore`, `wishlistStore`, `toastStore`).

### Rationale
- Redux Toolkit introduces heavy boilerplate and unnecessary bundle weight.
- Pure React Context suffers from re-rendering performance bottlenecks when cart items or toasts update frequently.
- Zustand is ultra-lightweight (< 3KB), supports clean middleware for `localStorage` persistence, and allows state access outside of React components (e.g. inside Axios interceptors).

### Security Note — Token Storage in localStorage
JWT access tokens and refresh tokens are stored in `localStorage` (keys: `cv_auth_token`, `cv_refresh_token`). This carries an XSS risk relative to `httpOnly` cookies. However, `httpOnly` cookies are not viable here because:
1. The existing ASP.NET Core API does not set cookies — it returns tokens in the response body.
2. The frontend is a pure SPA with no server-side session mechanism.

**Mitigations in place:**
- No `dangerouslySetInnerHTML` with untrusted data anywhere in the codebase.
- All user inputs (forms, search, addresses) are validated and sanitized before use.
- Tokens are cleared immediately on `401` refresh failure and on explicit logout (revoke-token call).
- Access tokens are short-lived (backend TTL); refresh tokens provide the only long-lived surface.

---

## ADR-002: Guest Cart Strategy & Server Cart Synchronization

### Context
Customers frequently browse products and add items to their cart before authenticating. Requiring an account before adding an item increases bounce rates and reduces conversions. However, the existing ASP.NET Core `/api/Cart` controller requires `[Authorize]`.

### Decision
Implement a client-side guest cart with automatic post-login synchronization:
1. When unauthenticated, cart items are managed in the Zustand `cartStore` and persisted in browser `localStorage` (`cv_guest_cart`).
2. When the user logs in or registers, the frontend triggers `mergeGuestCart()`, dispatching `POST /api/Cart/items` for each guest item.
3. The server's consolidated cart is fetched (`GET /api/Cart`), updating the store, and the local guest cart is cleared.

### Rationale
Provides a modern consumer experience with zero loss of cart contents when transitioning from visitor to authenticated customer.

---

## ADR-003: Dual Conversion Strategy (WhatsApp Consultation + Self-Service E-Commerce)

### Context
Carthage Visions currently converts 100% of its visitors through direct WhatsApp chats and phone calls. Many customers in the Gulf and Middle East regions purchasing security camera systems expect human engineering advice, site survey coordination, and custom quotes.

### Decision
Do not replace WhatsApp with a traditional shopping cart; instead, establish a **Dual Conversion Funnel**:
- **Flow A (Standard E-Commerce):** For customers purchasing ready-to-install packages, standalone cameras, accessories, or replacement drives: "Add to Cart" -> "Checkout" -> AmwalPay / Bank Transfer / Cash on Delivery.
- **Flow B (Consultative WhatsApp):** Retain prominent "Ask a Specialist on WhatsApp" CTAs on every product card, product detail page, and cart review page, dynamically pre-populating WhatsApp messages with exact model names, quantities, and prices.

### Rationale
Maximizes overall revenue by capturing self-service digital buyers while retaining high-ticket consultative clients who prefer human validation.

---

## ADR-004: Payment Gateways Architecture

### Context
The backend `PaymentsController` and `DirectTransferController` support three payment methods:
1. AmwalPay (hosted payment gateway with callback and return redirect).
2. Direct Transfer (bank transfer / digital wallet receipt image upload).
3. Cash on Delivery (COD).

### Decision
1. **AmwalPay Flow:** Use the official hosted redirect pattern (`/api/payments/request` -> redirect to AmwalPay page -> return to `/payment-result?tranRef=...`). In `/payment-result`, verify status via `/api/payments/verify/{transactionRef}`.
2. **Direct Transfer Flow:** Display active wallet accounts from `/api/DirectTransfer/wallets/active`, place order with status `Pending`, and render a file upload form submitting to `POST /api/DirectTransfer/submit` with multipart form data.
3. **Cash on Delivery Flow:** Place order directly with `PaymentMethod: 4` (`CashOnDelivery`), bypassing payment gateways.

### Rationale
Complies strictly with existing backend controller logic without requiring modifications to backend payment handlers.

---

## ADR-005: Media Asset Resolution & Development Proxy

### Context
The backend API stores uploaded images and videos under `/wwwroot/uploads` and serves them as static files at relative URLs like `/uploads/products/xyz.webp`. In development, the frontend runs on `http://localhost:5173` while the API runs on `http://localhost:5080`.

### Decision
1. Configure Vite dev server with a proxy forwarding `/api` and `/uploads` to `http://localhost:5080` (with `secure: false`).
2. Create `src/utils/media.js` with `resolveImageUrl(path)` to automatically prepend `VITE_IMAGE_BASE_URL` or proxy path when rendering images from the API.

### Rationale
Eliminates local CORS issues and ensures images uploaded via the Blazor Admin Dashboard render immediately on the React frontend.

---

## ADR-006: Localized Currency Architecture

### Context
The backend AmwalPay configuration uses `CurrencyId: 512` (OMR, Omani Rial), matching the frontend mock copy that references `OMR`. The production store must support flexible currency formatting without hardcoding symbols in JSX.

### Decision
Implement `src/utils/currency.js` governed by `import.meta.env.VITE_CURRENCY` (defaults to `OMR`, configurable to `EGP`, `SAR`, `AED`, or `USD`). The utility uses `Intl.NumberFormat` localized to the active language:
- Arabic: `٢٥٫٠٠ ر.ع.` or `٢٥٫٠٠ ج.م.`
- English: `25.00 OMR` or `25.00 EGP`

### Rationale
Decouples UI presentation from backend default settings and enables rapid localization for any regional market.

---

## ADR-007: Preserving Luxury Brand Design System

### Context
Carthage Visions has a refined visual identity: warm ivory/sand surfaces, crisp typography (`Cormorant Garamond`, `Manrope`, `Amiri`, `IBM Plex Sans Arabic`), brass accents, and calm transition curves. Adding e-commerce components (cart drawers, badges, inputs, invoices) risks cluttering the aesthetic.

### Decision
All new e-commerce UI elements must strictly inherit the established Tailwind design tokens:
- Primary buttons: `bg-ink text-ivory hover:bg-ink-2`.
- Badges & highlights: `text-brass-deep`, `bg-sand/60`, `border-ink/10`.
- Cards: `bg-ivory border border-ink/10 rounded-card`.
- Form controls: Clean underline or subtle bordered inputs with ivory backgrounds and calm focus rings (`ring-brass/30`).
- No generic Bootstrap or generic UI kit styling.

### Rationale
Maintains the high-end editorial prestige of the brand, which is a major conversion differentiator in the security installation sector.

---

## Assumptions & Unresolved Questions

1. **Shipping Fees:** Current backend `Order` entity computes total based on order item unit prices and discount codes, but does not expose a separate shipping fee calculation endpoint.
   *Assumption:* Standard delivery is either free or bundled into equipment prices, with flat-rate or free shipping notes displayed at checkout.
2. **Guest Order Tracking:** The backend `/api/orders` endpoints are protected with `[Authorize]`.
   *Assumption:* Account registration or login is required to finalize order placement and track orders, ensuring every order is permanently attached to a verified `UserId`.
3. **Discount Codes:** The `CreateOrderDto` accepts `DiscountCode`, but coupon validation is performed server-side upon order submission.
   *Assumption:* Frontend provides a promo code input and submits it alongside order creation.
4. **Payment History Endpoint (Stub):** `GET /api/payments/user/{userId}` in `PaymentsController` returns a stub response ("will be implemented soon") and cannot be relied upon.
   *Assumption:* Payment history displayed in the customer account Order Details view (`TASK-602`) must be derived from `Order.PaymentDetails` and `Order.PaymentStatus` fields returned by `GET /api/orders/{orderId}`, not from a dedicated payment history endpoint.
5. **Address Default Country:** The backend `Address` entity has `Country = "مصر"` (Egypt) as a hardcoded default.
   *Assumption:* The frontend must explicitly override this by always sending `Country = "Oman"` (or the value of `VITE_DEFAULT_COUNTRY` env variable) when creating new addresses. The address form's Country field should default to `"Oman"` and be configurable.

---

## ADR-008: Product URL Strategy (ID-Based Routing)

### Context
The existing frontend uses `slug`-based product URLs derived from product names (e.g., `/products/cameras/hikvision-4mp-dome-camera`). The backend `ProductController` does not provide a slug field — products are exclusively identified by `Guid` IDs (e.g., `GET /api/Product/{id}`). There is no slug-to-ID lookup endpoint.

### Decision
Use the product's `Guid` ID as the primary URL parameter for routing:
- Product detail URL: `/products/:id` (e.g., `/products/3fa85f64-5717-4562-b3fc-2c963f66afa6`).
- For SEO-friendly and human-readable URLs in the address bar, append a URL-slugified product name as a cosmetic suffix: `/products/hikvision-4mp-dome-camera--3fa85f64` (ID is the routing authority; name slug is decorative only).

Create `src/lib/slugify.js` as a pure utility that converts product names to URL-safe ASCII-compatible strings. The router always extracts the **last URL segment after `--`** (or the entire param if no `--`) as the actual product ID. If the slug portion changes (e.g. due to a product rename), the ID still resolves correctly.

### Rationale
- Avoids adding backend slug fields (zero backend modification required).
- Keeps URLs recognizable and shareable without requiring a slug → ID reverse lookup.
- Maintains compatibility with TanStack Query's `['products', 'detail', id]` cache key structure.

### Impact on Tasks
- `TASK-301`: Category navigation links to `/products?categoryId={id}` — no slug required.
- `TASK-302`: Product card links use `href={/products/${slugify(product.name)}--${product.id}}`.
- `TASK-303`: Detail page reads `params.id` where the ID is extracted from the URL. Add `src/lib/slugify.js` to relevant files list.
