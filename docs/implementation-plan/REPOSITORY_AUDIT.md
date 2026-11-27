# Repository Audit & Baseline Assessment

**Audit Date:** 2026-11-17  
**Auditor:** Senior Software Architect, E-Commerce Product Engineer & UI/UX Expert  
**Target Codebase:** `d:\development\Carthage-visions`  
**Backend Infrastructure:** `backend` (Clean Architecture .NET Web API & Blazor Admin Dashboard)

---

## 1. Executive Summary

A comprehensive architectural and functional audit was conducted across the frontend repository (`Carthage-visions`) and the companion backend infrastructure (`E-Commerce`).

The frontend currently functions as a high-end, editorial brochure and lead-generation site for a security camera installation service in Barka, Oman. Its current conversion flow is strictly off-platform via WhatsApp direct messaging and telephone calls. The design system, typography, animations, RTL/LTR Arabic-English parity, and code structure are of exceptional quality. However, **zero e-commerce capabilities currently exist**: there is no data-fetching layer, no state management, no user authentication, no cart, no checkout, no payment gateway, and no dynamic catalog consumption.

The existing backend (`ECommerceApp.API` in `backend`) provides a production-grade ASP.NET Core Clean Architecture API with SQL Server persistence, JWT authentication, a complete product catalog with specifications and multimedia, cart management, order processing, AmwalPay payment integration, direct bank/wallet transfer verification, and an active Blazor Admin Dashboard (`ECommerceApp.WebSite`).

The frontend can be transformed into a world-class, conversion-optimized E-Commerce web application by creating a modern network and state layer that consumes the backend API while preserving the luxury brand identity and dual-conversion approach (instant WhatsApp consultation alongside self-service e-commerce checkout).

---

## 2. Frontend Repository Audit (`Carthage-visions`)

### 2.1 Technology Stack & Architecture

| Layer | Technologies & Libraries | Version | Audit Observation |
|---|---|---|---|
| **Build & Tooling** | Vite, PostCSS, Autoprefixer, ESLint, Prettier | Vite 5.4.2 | Fast build, modern ESM module structure, split chunks defined for Three.js, motion, and GSAP. |
| **Framework** | React, React DOM, React Router DOM | React 18.3.1, Router 6.26.2 | Standard SPA with lazy page loading via `React.lazy` and `Suspense`. |
| **Styling & Design System** | Tailwind CSS, custom CSS variables | Tailwind 3.4.10 | Bespoke luxury aesthetic: `ink`, `ivory`, `sand`, `brass`, `terracotta`. Fluid typography and responsive design tokens. |
| **Animation & UX** | Framer Motion, GSAP, Lenis | Framer Motion 11.5.4, GSAP 3.12.5, Lenis 1.1.9 | High visual polish: page transitions, scroll-triggered reveals, smooth inertial scrolling. |
| **3D Rendering** | Three.js, @react-three/fiber, @react-three/drei | Three.js 0.169.0 | Display-only hero 3D camera model, conditionally loaded on desktop. |
| **Localization (i18n)** | i18next, react-i18next, i18next-browser-languagedetector | i18next 23.15.1 | Arabic (default, RTL) and English (LTR). 561 verified keys with 100% parity between locales. |
| **SEO & Meta** | react-helmet-async | 2.0.5 | BreadcrumbList, Product, CollectionPage, and FAQPage JSON-LD schemas. |
| **Network & Data** | None | — | **Missing entirely.** No HTTP client (Axios/Fetch wrapper), no TanStack Query, no API configuration. |
| **State Management** | React Context (`quoteContext.jsx`) | — | Only handles the WhatsApp quote builder modal state. No store for auth, cart, or user session. |

### 2.2 Page Inventory & Route Analysis

| Route | File Path | Current Status | E-Commerce Evolution Required |
|---|---|---|---|
| `/` | `src/pages/Home.jsx` | Fully designed static landing page with Hero, Solutions, Products, TrustStrip, FAQ, CTAs. | Connect featured products to API; add quick "Add to Cart" and wishlist badges. |
| `/products` | `src/pages/Products.jsx` | Static family filter chips displaying local categories from `src/data/products.js`. | Transform into dynamic catalog browse page; fetch categories and paginated products from API. |
| `/products/:category` | `src/pages/ProductCategory.jsx` | Static list of products filtered from local JS file. No sorting, search, or pagination. | Connect to `/api/Product/category/{id}` and `/api/Product/filter`; add price range slider, stock filter, sorting. |
| `/products/:category/:slug` | `src/pages/ProductDetail.jsx` | Static detail page with gallery, specifications, price, WhatsApp & Call buttons. | Add dynamic API data fetching, real stock status, quantity picker, "Add to Cart", "Buy Now", Wishlist toggle, video tab. |
| `/packages` | `src/pages/Packages.jsx` | Static bundle packages with WhatsApp quote CTAs. | Retain as service bundles or map to bundle products in catalog. |
| `/brands` | `src/pages/Brands.jsx` | Static placeholder brand marks. | Display real partner brands and link to brand-specific product filters. |
| `/solutions`, `/solutions/:slug` | `src/pages/Solutions.jsx`, `SolutionDetail.jsx` | Static industry/space use cases (Villas, Retail, Farms). | Retain as editorial discovery; add recommended products linked to live catalog. |
| `/services`, `/site-survey`, `/support` | `src/pages/*.jsx` | Static informational and booking-intent pages. | Retain high-trust service offerings. |
| `/projects`, `/projects/:slug` | `src/pages/Projects.jsx` | Case studies portfolio with image lightboxes. | Retain for social proof. |
| `/blog`, `/blog/:slug` | `src/pages/Blog.jsx`, `BlogPost.jsx` | Bilingual security guide articles. | Retain for SEO authority. |
| `/contact` | `src/pages/Contact.jsx` | Static address, phone, and WhatsApp action. | Integrate real contact form wired to backend `/api/Email/contact`. |
| `/cart` | **Missing** | Does not exist. | Create comprehensive Cart page and slide-over mini-cart drawer. |
| `/checkout` | **Missing** | Does not exist. | Create multi-step checkout with address selection, order summary, and payment gateways. |
| `/payment-result` | **Missing** | Does not exist. | Create payment return verification page handling AmwalPay transaction status and receipt. |
| `/auth/login`, `/auth/register` | **Missing** | Does not exist. | Create dedicated authentication flows with JWT token handling and guest cart merge. |
| `/auth/forgot-password`, `/auth/reset-password` | **Missing** | Does not exist. | Create password recovery flow wired to backend code/token verification endpoints. |
| `/account/*` | **Missing** | Does not exist. | Create customer portal: Profile, Saved Addresses, Order History, Order Details, Wishlist. |

### 2.3 UI/UX Quality & Visual Design

- **Strengths:**
  - Premium editorial art direction with subtle sand/ivory textures, brass accents, and crisp typography.
  - Native RTL support with bi-directional layout switching, mirrored icons, and Arabic typography (`Amiri`, `IBM Plex Sans Arabic`).
  - Fluid typography scale (`clamp(...)`) eliminating jarring breakpoint snaps.
  - Accessible contrast ratios, focus rings, and reduced motion fallbacks (`MotionConfig reducedMotion="user"`).
- **Gaps for Production E-Commerce:**
  - No visual cues for stock availability ("In Stock", "Only 2 left", "Out of Stock").
  - No interactive feedback for cart actions (badge counts, slide-in drawer, toast notifications).
  - No product image zoom, lightbox, or video playback capabilities for customer reassurance.
  - No multi-currency or localized currency formatting utility (currently static text strings).

---

## 3. Backend & Dashboard Infrastructure Audit (`backend`)

### 3.1 Architecture Overview

The backend is built with ASP.NET Core Clean Architecture divided into four solution projects:
1. `ECommerceApp.Domain`: Core entities, domain enums, repository contracts.
2. `ECommerceApp.Application`: DTOs, service interfaces, business logic, mapping profiles.
3. `ECommerceApp.Infrastructure`: EF Core `ApplicationDbContext`, SQL Server repositories, image processing, AmwalPay HTTP integration, email service.
4. `ECommerceApp.API`: RESTful API controllers, JWT authentication, rate limiting, OpenAPI/Swagger.
5. `ECommerceApp.WebSite`: Blazor WebAssembly/Server application acting as the **Admin Dashboard** and reference client.

### 3.2 Database Entities & Data Structures

- **`User`:** `Id` (Guid), `Email`, `PhoneNumber`, `PasswordHash`, `FirstName`, `Role` (`Customer` = 0, `Admin` = 1), `Addresses`, `Orders`, `Wishlist`, `RefreshTokens`.
- **`Address`:** `Id`, `UserId`, `Country`, `Governorate`, `City`, `Street`, `PostalCode`, `Description`, `Phone`, `IsDefault`.
- **`Category`:** `Id`, `Name`, `Description`, `ImageId` (Image relation), `ParentCategoryId` (hierarchical tree), `SubCategories`, `Products`, `SpecificationTemplates`.
- **`CategorySpecificationTemplate`:** Dynamic custom specification schema per category (e.g., Resolution, Night Vision, Field of View).
- **`Product`:** `Id`, `Name`, `Description`, `BasePrice`, `DiscountedPrice`, `StockQuantity`, `IsAvailable`, `CategoryId`, `Images` (list of Image entities), `Videos` (list of Video entities), `Specifications` (key-value pairs mapped to category templates).
- **`Cart` & `CartItem`:** User-bound cart entity with `Items`, `Quantity`, `BasePrice`, `DiscountedUnitPrice`, and computed `Subtotal`.
- **`Order` & `OrderItem`:** `Id`, `OrderNumber`, `UserId`, `Status` (`Pending`, `Processing`, `Shipped`, `Delivered`, `Cancelled`, `PaymentFailed`), `TotalAmount`, `DiscountAmount`, `ShippingAddressId`, `PaymentDetails`.
- **`Payment`:** `Id`, `OrderId`, `TransactionId`, `Amount`, `Status` (`Pending`, `Processing`, `Completed`, `Failed`, `Refunded`, `Cancelled`), `Method` (`DirectTransfer` = 1, `CashOnDelivery` = 4, `AmwalPay` = 5), `Currency`, `ProcessedAt`, `ErrorMessage`.
- **`DirectTransferProof` & `DirectTransferWallet`:** Bank/wallet transfer receipts uploaded by customers with image proof, transaction amount, customer notes, and admin verification status (`IsApproved`, `AdminNotes`).
- **`Wishlist` & `WishlistItem`:** User wishlist storing favorite product references.

### 3.3 Available API Endpoints & Contract Mapping

```
Authentication (/api/Auth)
├── POST /api/Auth/register               → Register new user (CreateUserDto) -> AuthResponseDto (Token, RefreshToken, User)
├── POST /api/Auth/login                  → Authenticate user (LoginDto) -> AuthResponseDto
├── POST /api/Auth/refresh-token          → Refresh expired JWT using refresh token string
├── POST /api/Auth/revoke-token           → Invalidate refresh token [Authorize]
├── POST /api/Auth/forgot-password        → Send reset code via email (rate-limited)
├── POST /api/Auth/verify-reset-code      → Validate 6-digit code
├── POST /api/Auth/reset-password         → Reset password with verified code
└── POST /api/Auth/reset-password-with-token → Reset password with link token

Products (/api/Product)
├── GET  /api/Product                     → PaginatedList<ProductDto> (pageIndex, pageSize)
├── GET  /api/Product/{id}                → ProductDto with Images, Videos, Specifications
├── GET  /api/Product/category/{id}       → Paginated products by category ID
├── GET  /api/Product/search              → Paginated full-text search by term
└── GET  /api/Product/filter              → Filter by minPrice, maxPrice, inStock, hasDiscount, categoryIds, sortBy, ascending

Categories (/api/Category)
├── GET  /api/Category                    → All categories with image URLs
├── GET  /api/Category/{id}               → Single category details
├── GET  /api/Category/main               → Root-level categories
├── GET  /api/Category/mainWithProducts/{n} → Main categories with featured products
└── GET  /api/Category/sub/{parentId}     → Subcategories by parent ID

Cart (/api/Cart) [Authorize]
├── GET    /api/Cart                      → Get user's active cart with computed subtotals
├── POST   /api/Cart/items                → Add item { productId, quantity }
├── PUT    /api/Cart/items/{cartItemId}   → Update item quantity
├── DELETE /api/Cart/items/{cartItemId}   → Remove single item
├── DELETE /api/Cart                      → Clear entire cart
└── GET    /api/Cart/products/{productId} → Check if product is in cart

Orders (/api/orders) [Authorize]
├── POST   /api/orders                    → Create order { userId, shippingAddressId, orderItems, paymentMethod, discountCode }
├── GET    /api/orders/{orderId}          → Get order details and payment status
├── GET    /api/orders/user/{userId}      → List all orders for user
└── PUT    /api/orders/{id}/cancel        → Cancel pending order

Payments (/api/payments)
├── POST /api/payments/request            → Request AmwalPay checkout URL for order { cartId: orderId, amount, description }
├── POST /api/payments/verify/{tranRef}   → Verify payment transaction status [Authorize]
├── POST /api/payments/callback           → Webhook callback from AmwalPay server [AllowAnonymous]
└── POST /api/payments/return             → AmwalPay browser redirect destination [AllowAnonymous]

Direct Transfer (/api/DirectTransfer)
├── GET  /api/DirectTransfer/wallets/active → Active bank accounts & digital wallets (public)
├── POST /api/DirectTransfer/submit        → Multipart upload of transfer receipt image [Authorize]
└── GET  /api/DirectTransfer/order/{orderId} → Retrieve proof status for specific order [Authorize]

Wishlist (/api/wishlists) [Authorize]
├── GET    /api/wishlists/user/{userId}                         → Get user wishlist
├── POST   /api/wishlists/user/{userId}/products/{productId}    → Add product to wishlist
├── DELETE /api/wishlists/user/{userId}/products/{productId}    → Remove product from wishlist
└── GET    /api/wishlists/user/{userId}/products/{productId}    → Check if in wishlist

User Profile & Addresses (/api/Users) [Authorize]
├── GET    /api/Users/{id}                                      → User profile with addresses
├── PUT    /api/Users/{id}                                      → Update user details
├── POST   /api/Users/{userId}/addresses                        → Add shipping address
├── DELETE /api/Users/{userId}/addresses/{addressId}            → Delete address
├── PUT    /api/Users/{userId}/addresses/{addressId}/default    → Set default address
└── POST   /api/Users/{userId}/change-password                  → Change password

Email (/api/Email)
└── POST /api/Email/contact               → Send contact form message (rate-limited via ContactFormPolicy)
```

### 3.4 Admin Dashboard Scope (`ECommerceApp.WebSite`)

Inspection of `backend/ECommerceApp.WebSite` revealed an existing, operational Blazor Admin Dashboard covering:
1. Category Management (create, edit, upload category image, reorder).
2. Category Specification Templates (define custom spec schemas per category).
3. Product Management (CRUD, multiple images with server-side WebP conversion, videos, specifications, stock, discounts).
4. Order Management (view all customer orders, filter, change order status).
5. Payment & Transfer Proof Verification (review customer bank receipts, approve/reject transfers with notes).
6. User Management (list users, view roles, edit details).
7. Reports & Analytics (monthly revenue, order volume, dashboard statistics).
8. Image Cleanup (purge orphaned media).

**Architectural Takeaway:** The frontend web application does NOT need administrative controls or back-office interfaces. It must focus entirely on delivering a conversion-optimized customer shopping experience.

---

## 4. Key Gaps, Technical Debt & Blockers

1. **No Data Layer in Frontend:** The frontend has zero networking code. We must install and configure Axios and TanStack Query with structured API client modules.
2. **Missing State Management:** Need lightweight client stores (Zustand) for:
   - Authentication (JWT tokens, user profile, login/logout).
   - Shopping Cart (guest cart in `localStorage` + sync with server upon login).
   - Wishlist (guest cache + server sync).
   - Toast/Notification system.
3. **CORS Configuration:** In `appsettings.Development.json`, CORS is configured for `http://localhost:5174` (the Blazor client). When running the React frontend on `http://localhost:5173`, CORS errors will occur unless the API configuration is updated or Vite is configured with a dev server proxy.
4. **Different Response Wrappers:** In `ECommerceApp.API`, some endpoints return raw data (e.g. `ProductController` returns `PaginatedList<ProductDto>`), while others return wrapped `Result<T>` objects (e.g. `OrdersController`, `DirectTransferController`, `WishlistsController`). The frontend network client must normalize responses seamlessly.
5. **Static Media vs Uploaded Media:** In the current frontend, images are local static paths. In the API, uploaded images reside under `/uploads/...` on the API server. An image URL helper must prepend `VITE_API_BASE_URL` when an absolute URL is not present.
6. **Currency & Localization:** Backend currently defaults to `EGP` while frontend mock data shows `OMR`. The application must support flexible, localized currency formatting configured via environment variables.
