# Proposed Architecture & Integration Strategy

**Project:** Carthage Visions — Production E-Commerce Transformation  
**Document Version:** 1.0  
**Target Frontend:** React 18, Vite, Tailwind CSS, TanStack Query, Zustand  
**Backend Target:** ASP.NET Core Clean Architecture API (`backend`)

---

## 1. High-Level System Architecture

```mermaid
flowchart TD
    subgraph Client ["Client Browser (Carthage Visions Frontend)"]
        UI["React 18 SPA (Vite + Tailwind + Framer Motion)"]
        Zustand["Client Stores (Auth, Cart, Wishlist, Toast)"]
        QueryCache["TanStack Query Cache (Products, Categories, Orders)"]
        AxiosClient["Axios API Client (JWT Interceptor & Refresh Queue)"]
    end

    subgraph Backend ["Existing Backend (.NET Clean Architecture)"]
        API["ASP.NET Core Web API (Port 5080 / 7180)"]
        DB[("SQL Server (CarthageVisionsDb)")]
        Storage["Server File System (/wwwroot/uploads)"]
        Mailer["SMTP FluentEmail Service"]
    end

    subgraph Admin ["Existing Administration"]
        Dashboard["Blazor Admin Dashboard (Port 5154)"]
    end

    subgraph ThirdParty ["External Gateways"]
        AmwalPay["AmwalPay Payment Gateway"]
        WhatsApp["WhatsApp Business API / Deep Link"]
    end

    UI <--> Zustand
    UI <--> QueryCache
    QueryCache <--> AxiosClient
    Zustand <--> AxiosClient

    AxiosClient -- "HTTPS / JSON + JWT" --> API
    Dashboard -- "Admin Operations" --> API
    API <--> DB
    API <--> Storage
    API --> Mailer
    API <--> AmwalPay

    UI -. "Instant Inquiries" .-> WhatsApp
    UI -- "Hosted Payment Redirect" --> AmwalPay
    AmwalPay -- "Webhook Callback" --> API
    AmwalPay -- "Browser Return URL" --> UI
```

---

## 2. Frontend State Management Architecture

A hybrid state management strategy is adopted to maintain optimal separation between server cache and client state:

```mermaid
flowchart LR
    subgraph ServerState ["Server State (TanStack Query v5)"]
        P["Products & Filter Queries"]
        C["Category Hierarchy"]
        O["User Orders & Details"]
        W["Wallets & Specifications"]
    end

    subgraph ClientState ["Client State (Zustand Stores)"]
        AS["Auth Store (Token, User Profile, Status)"]
        CS["Cart Store (Guest Cart, Merge Logic, Drawer State)"]
        WS["Wishlist Store (Saved IDs, Sync Status)"]
        TS["Toast & UI Store (Notifications, Modals)"]
    end

    ServerState -. "Automatic Caching & Invalidation" .-> UIComponents["React Components"]
    ClientState -. "Reactive Subscriptions" .-> UIComponents
```

### 2.1 State Division

1. **TanStack Query (React Query):**
   - Handles all asynchronous server data fetching, caching, deduplication, and garbage collection.
   - Cache keys follow a structured pattern:
     - `['products', 'list', filters]`
     - `['products', 'detail', id]`
     - `['categories', 'tree']`
     - `['orders', 'user', userId]`
     - `['orders', 'detail', orderId]`
     - `['wallets', 'active']`
   - Cache invalidation occurs on mutations (e.g., placing an order invalidates `['orders']` and `['cart']`).

2. **Zustand Client Stores:**
   - **`useAuthStore`:** Stores JWT access token, refresh token, decoded user object, and authentication state. Persisted in `localStorage`.
   - **`useCartStore`:** Manages active cart items, quantity adjustments, guest cart storage in `localStorage`, cart flyout toggle, and checkout step state.
   - **`useWishlistStore`:** Manages favorited product IDs for instant UI toggle; syncs with backend when authenticated.
   - **`useToastStore`:** Manages transient toast alerts (success, error, warning) with auto-dismiss timers.

---

## 3. Network & API Integration Layer

### 3.1 Axios Client Configuration

An Axios instance is established with centralized configuration:

- **Base URL:** Sourced from `import.meta.env.VITE_API_BASE_URL` (defaults to `/api` in development via Vite proxy, or full backend URL in production).
- **Request Interceptor:** Automatically injects `Authorization: Bearer <token>` from `useAuthStore` into outgoing requests when available.
- **Response Interceptor & Silent Token Refresh:**
  - Catches `401 Unauthorized` responses.
  - Queues pending requests while issuing a refresh request to `/api/Auth/refresh-token` with the stored refresh token.
  - On refresh success: updates the stored tokens and replays queued requests.
  - On refresh failure: clears auth state, redirects to `/auth/login`, and notifies the user.
- **Response Normalizer:** Seamlessly unwraps both raw response payloads (e.g. `PaginatedList<T>`) and backend `Result<T>` structures:
  ```typescript
  if (response.data && typeof response.data === 'object' && 'success' in response.data) {
    if (!response.data.success) {
      throw new Error(response.data.message || 'Operation failed');
    }
    return response.data.data;
  }
  return response.data;
  ```

### 3.2 Media & Static Asset Resolution

Backend images are saved to `/wwwroot/uploads` and returned as relative paths (e.g. `/uploads/products/image.webp`) or full URLs. The frontend provides a media resolver utility:

```javascript
export function resolveImageUrl(path, fallback = '/images/placeholder.jpg') {
  if (!path) return fallback;
  if (path.startsWith('http://') || path.startsWith('https://')) return path;
  const baseUrl = import.meta.env.VITE_IMAGE_BASE_URL || import.meta.env.VITE_API_BASE_URL || '';
  return `${baseUrl.replace(/\/$/, '')}/${path.replace(/^\//, '')}`;
}
```

---

## 4. End-to-End E-Commerce Workflows

### 4.1 Guest Cart & Server Cart Synchronization

```mermaid
sequenceDiagram
    autonumber
    actor Customer as Guest User
    participant Browser as LocalStorage
    participant CartStore as Zustand Cart Store
    participant API as ASP.NET Core API
    actor User as Authenticated User

    Customer->>CartStore: Add item to cart
    CartStore->>Browser: Persist guest cart in localStorage
    Note over Customer,Browser: User browses and adds multiple items as guest
    Customer->>UI: Logs in with credentials
    UI->>API: POST /api/Auth/login
    API-->>UI: AuthResponseDto (Token + RefreshToken + User)
    UI->>CartStore: Trigger mergeGuestCart()
    loop For each guest item
        CartStore->>API: POST /api/Cart/items { productId, quantity }
    end
    CartStore->>API: GET /api/Cart
    API-->>CartStore: Updated Server Cart
    CartStore->>Browser: Clear guest cart in localStorage
```

### 4.2 Multi-Method Checkout Workflow

```mermaid
sequenceDiagram
    autonumber
    actor Customer as Customer
    participant Checkout as Checkout UI
    participant API as ASP.NET Core API
    participant AmwalPay as AmwalPay Gateway
    participant Bank as Bank/Wallet Transfer

    Customer->>Checkout: Selects/Creates Shipping Address
    Customer->>Checkout: Selects Payment Method

    alt Payment Method == CashOnDelivery (COD)
        Checkout->>API: POST /api/orders { paymentMethod: CashOnDelivery }
        API-->>Checkout: Order Created (Status: Pending)
        Checkout->>Customer: Order Confirmation & Invoice
    else Payment Method == AmwalPay
        Checkout->>API: POST /api/orders { paymentMethod: AmwalPay }
        API-->>Checkout: Order Created (Status: Pending)
        Checkout->>API: POST /api/payments/request { cartId: orderId, amount }
        API-->>Checkout: { redirectUrl: "https://test.amwalpg.com:14443/..." }
        Checkout->>AmwalPay: Browser Redirect to Hosted Payment Page
        AmwalPay->>Customer: Completes Card / 3D-Secure
        AmwalPay-->>API: Webhook: POST /api/payments/callback
        AmwalPay->>Checkout: Redirect to /payment-result?tranRef=orderId
        Checkout->>API: POST /api/payments/verify/{tranRef}
        API-->>Checkout: Payment Completed
        Checkout->>Customer: Order Success Screen
    else Payment Method == DirectTransfer
        Checkout->>API: GET /api/DirectTransfer/wallets/active
        API-->>Checkout: List of Active Wallets & Bank Accounts
        Checkout->>Customer: Display transfer instructions & account details
        Customer->>Bank: Performs external transfer / payment
        Customer->>Checkout: Uploads receipt screenshot + notes
        Checkout->>API: POST /api/DirectTransfer/submit (multipart form data)
        API-->>Checkout: Proof Submitted (Status: Pending Verification)
        Checkout->>Customer: Order Placed (Pending Admin Approval)
    end
```

---

## 5. Dual Conversion Strategy (WhatsApp + E-Commerce Synergy)

Carthage Visions has a proven, high-conversion consultation flow via WhatsApp and phone calls. The transformation must **not discard** this advantage; instead, it creates a powerful dual-conversion experience:

1. **Self-Service E-Commerce Flow:**
   - Instant "Add to Cart" and "Buy Now".
   - Transparent price calculation, shipping address capture, and direct AmwalPay / Bank Transfer checkout.
   - Ideal for confident customers purchasing standard security equipment, accessories, and replacement parts.
2. **Consultative WhatsApp Flow:**
   - Every product card, product detail, and cart review page retains a secondary "Ask a Specialist on WhatsApp" button.
   - WhatsApp messages are dynamically pre-filled with the exact product title, SKU, price, and current cart summary.
   - Ideal for large villa installations, complex IP/PTZ setups, and custom commercial configurations requiring engineering advice.

---

## 6. Directory Structure & Organization

```
src/
├── api/                           # Network layer & API client modules
│   ├── client.js                  # Axios instance, interceptors, error normalizer
│   ├── auth.js                    # Auth endpoints (login, register, refresh, reset)
│   ├── products.js                # Products & search endpoints
│   ├── categories.js              # Categories & specification templates
│   ├── cart.js                    # Server cart endpoints
│   ├── orders.js                  # Orders & order cancellation endpoints
│   ├── payments.js                # AmwalPay payment request & verification
│   ├── directTransfer.js          # Direct transfer proof submission & active wallets
│   ├── wishlist.js                # Wishlist endpoints
│   ├── users.js                   # Profile & address management
│   └── email.js                   # Contact form submission
├── components/
│   ├── auth/                      # Login, Register, ForgotPassword modals/forms
│   ├── cart/                      # CartDrawer, CartItemRow, CartSummary
│   ├── catalog/                   # ProductCard, ProductGrid, SpecTable, MediaViewer
│   ├── checkout/                  # AddressSelector, PaymentMethodPicker, ProofUpload
│   ├── layout/                    # Header (with Cart & Account triggers), Footer, Nav
│   ├── orders/                    # OrderCard, OrderTimeline, OrderInvoiceModal
│   └── ui/                        # Toast, Modal, Dropdown, Rating, PriceTag, Badge
├── hooks/                         # Custom React hooks & TanStack Query hooks
│   ├── useAuth.js                 # Auth helpers & permission checks
│   ├── useCart.js                 # Cart operations & guest sync
│   ├── useProductsQuery.js        # TanStack query hooks for catalog
│   └── useWishlist.js             # Wishlist operations
├── stores/                        # Zustand client state stores
│   ├── authStore.js               # User auth, JWT token, role
│   ├── cartStore.js               # Cart items, drawer open/close, guest persistence
│   ├── wishlistStore.js           # Favorited product IDs
│   └── toastStore.js              # System notifications & alerts
├── pages/
│   ├── Products.jsx               # Dynamic catalog with search & filters
│   ├── ProductDetail.jsx          # Dynamic product detail with cart & media
│   ├── Cart.jsx                   # Full cart view & order review
│   ├── Checkout.jsx               # Multi-step checkout
│   ├── PaymentResult.jsx          # AmwalPay return & transaction verification
│   ├── Contact.jsx                # Contact page with live API contact form
│   ├── account/                   # Customer Account Portal
│   │   ├── Profile.jsx            # Customer details & password change
│   │   ├── Addresses.jsx          # Saved addresses manager
│   │   ├── Orders.jsx             # Order history & status tracking
│   │   └── Wishlist.jsx           # Saved products
│   └── auth/                      # Dedicated Auth pages
│       ├── Login.jsx
│       ├── Register.jsx
│       └── ForgotPassword.jsx
└── utils/                         # Helper utilities
    ├── currency.js                # Localized price formatting (EGP/OMR)
    ├── media.js                   # API image/video URL resolution
    └── validation.js              # Form validation schemas
```

---

## 7. Security & Resiliency Guidelines

- **Token Storage:** Access tokens and refresh tokens are stored in `localStorage` under namespaced keys. Upon 401 response, automatic rotation is attempted before session termination. See ADR-001 in `DECISIONS.md` for XSS risk acknowledgment and mitigations.
- **XSS & Injection Protection:** User input in forms (addresses, contact forms, search queries) is validated and sanitized before transmission. No `dangerouslySetInnerHTML` is used with untrusted data.
- **File Upload Protection:** The Direct Transfer proof upload enforces MIME type checks (`image/jpeg`, `image/png`, `image/webp`) and size limits (< 5MB) on the client before submission to `/api/DirectTransfer/submit`.
- **CORS Handling:** Vite dev server is configured with a proxy `/api` pointing to `http://localhost:5080` (or `http://localhost:5080`) to bypass browser CORS origin restrictions during development.

---

## 8. Environment Variables Reference

All required environment variables for the project. Create `.env` from `.env.example`:

```env
# API & Media
VITE_API_BASE_URL=/api
VITE_IMAGE_BASE_URL=http://localhost:5080

# Localization & Currency
VITE_CURRENCY=OMR
VITE_DEFAULT_LOCALE=ar
VITE_DEFAULT_COUNTRY=Oman

# Contact & Communications
VITE_WHATSAPP_NUMBER=96872500802

# Optional: AmwalPay client-side key (if any client SDK is used)
# VITE_AMWALPAY_CLIENT_KEY=
```

> [!NOTE]
> `VITE_DEFAULT_COUNTRY` is used to override the backend `Address` entity's hardcoded `Country = "مصر"` default. The frontend address form must always send this value when creating new addresses (see ADR Assumption #5 in `DECISIONS.md`).

---

## 9. Existing Utilities to Extend (Not Replace)

The following files already exist in the codebase and must be **extended**, not replaced, when adding e-commerce utilities:

| Existing File | Existing Content | Extension Required |
|---|---|---|
| `src/lib/format.js` | `formatDate(iso, lang)`, `formatNumber(value, lang)`, `formatMinutes(...)`, `localizeDigits(...)` | Add `formatPrice(amount, lang)` for currency formatting, or create `src/utils/currency.js` that re-exports `formatDate`/`formatNumber` from `src/lib/format.js` to avoid duplication. |
| `src/lib/quoteContext.jsx` | WhatsApp quote builder, `QuoteProvider`, `QuoteContext` | Must be preserved as-is. All new contexts/providers wrap **inside** `<QuoteProvider>` or alongside it in `src/App.jsx`. Do not remove or refactor. |
| `src/i18n/locales/ar.js` | 561 existing Arabic keys | Append new e-commerce key namespaces (`auth.*`, `cart.*`, `checkout.*`, `account.*`, `orders.*`). Never create new locale files. |
| `src/i18n/locales/en.js` | 561 existing English keys | Same — append only. |
| `src/components/catalog/SmartImage.jsx` | Handles local AVIF/WebP static assets from `src/config/media.js` | For API-served images (remote URLs), create a sibling `src/components/ui/ApiImage.jsx` that uses `resolveImageUrl()` from `src/utils/media.js`. Do not modify `SmartImage` for remote URLs. |
