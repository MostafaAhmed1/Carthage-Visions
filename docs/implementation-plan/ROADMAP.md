# Transformation Roadmap & Execution Plan

**Project:** Carthage Visions — Production E-Commerce Transformation  
**Total Phases:** 8  
**Total Tasks:** 21  
**Execution Methodology:** Incremental, atomic task execution suitable for autonomous AI coding agents  

---

## 1. Roadmap Overview & Execution Flow

```mermaid
flowchart TD
    P1["Phase 1: Foundation, Network Layer & State Infrastructure"] --> P2["Phase 2: Authentication & Customer Account Management"]
    P1 --> P3["Phase 3: Dynamic Product Discovery, Search & Catalog"]
    P2 --> P4["Phase 4: Shopping Cart & Wishlist System"]
    P3 --> P4
    P4 --> P5["Phase 5: Multi-Method Checkout & Payment Gateways"]
    P5 --> P6["Phase 6: Customer Order Management & Tracking"]
    P1 --> P7["Phase 7: Engagement, Contact Form & Dual-Conversion"]
    P6 --> P8["Phase 8: Production Polish, SEO & QA Hardening"]
    P7 --> P8
```

---

## 2. Phase Breakdown & Task Matrix

### Phase 1: Foundation, Network Layer & State Infrastructure
*Objective: Build the API communication layer, client state stores, environment configuration, and notification feedback loop.*

| Task ID | Title | Priority | Complexity | Dependencies | Status |
|---|---|---|---|---|---|
| `TASK-101` | Network Layer, Axios Client & API Client Modules | Critical | Medium | None | Ready |
| `TASK-102` | State Management Setup (Zustand & TanStack Query) | Critical | Medium | `TASK-101` | Pending |
| `TASK-103` | Global Toast Notification & Modal System | High | Small | `TASK-102` | Pending |

---

### Phase 2: Authentication & Customer Account Management
*Objective: Implement customer authentication (register, login, token refresh, forgot/reset password) and customer account management (profile, saved addresses, password update).*

| Task ID | Title | Priority | Complexity | Dependencies | Status |
|---|---|---|---|---|---|
| `TASK-201` | Customer Authentication Flows (Login, Register & JWT Session) | Critical | Medium | `TASK-102`, `TASK-103` | Pending |
| `TASK-202` | Password Reset & Verification Flows | High | Medium | `TASK-201` | Pending |
| `TASK-203` | Customer Portal: Profile, Address Book & Security Settings | High | Large | `TASK-201` | Pending |

---

### Phase 3: Dynamic Product Discovery, Search & Catalog
*Objective: Replace static mock files with live API consumption for category hierarchies, paginated product listings, faceted search, filtering, and rich product detail pages.*

| Task ID | Title | Priority | Complexity | Dependencies | Status |
|---|---|---|---|---|---|
| `TASK-301` | Category Hierarchy & Dynamic Navigation Integration | High | Medium | `TASK-102` | Pending |
| `TASK-302` | Product Listing, Faceted Filters, Search & Pagination | Critical | Large | `TASK-301` | Pending |
| `TASK-303` | Dynamic Product Detail Page, Specifications & Media Viewer | Critical | Large | `TASK-302` | Pending |

---

### Phase 4: Shopping Cart & Wishlist System
*Objective: Deliver a frictionless shopping cart experience with guest localStorage persistence, automatic server merge upon login, stock validation, and customer wishlist.*

| Task ID | Title | Priority | Complexity | Dependencies | Status |
|---|---|---|---|---|---|
| `TASK-401` | Cart State Store, Guest Persistence & Server Synchronization | Critical | Medium | `TASK-102`, `TASK-201` | Pending |
| `TASK-402` | Cart Slide-over Drawer & Dedicated Cart Review Page | High | Large | `TASK-401`, `TASK-303` | Pending |
| `TASK-403` | Customer Wishlist Store, Badges & Dedicated Wishlist View | Medium | Medium | `TASK-201`, `TASK-303` | Pending |

---

### Phase 5: Multi-Method Checkout & Payment Gateway Integration
*Objective: Implement a robust, multi-step checkout supporting Cash on Delivery, AmwalPay online card payment redirect and verification, and Direct Bank/Wallet Transfer with proof upload.*

| Task ID | Title | Priority | Complexity | Dependencies | Status |
|---|---|---|---|---|---|
| `TASK-501` | Checkout Flow, Address Selector & Order Creation | Critical | Large | `TASK-402`, `TASK-203` | Pending |
| `TASK-502` | AmwalPay Payment Gateway Redirect & Verification (`/payment-result`) | Critical | Large | `TASK-501` | Pending |
| `TASK-503` | Direct Transfer / Wallet Payment & Proof Image Upload | High | Medium | `TASK-501` | Pending |

---

### Phase 6: Customer Order Management & Order Tracking
*Objective: Empower customers to review past orders, inspect itemized invoices, monitor delivery status timelines, and retry pending payments.*

| Task ID | Title | Priority | Complexity | Dependencies | Status |
|---|---|---|---|---|---|
| `TASK-601` | Customer Order History & Real-Time Status Tracking | High | Medium | `TASK-501` | Pending |
| `TASK-602` | Order Details View, Invoice Breakdown & Payment Retry Flow | High | Medium | `TASK-601`, `TASK-502` | Pending |

---

### Phase 7: Engagement, Contact Form & Dual-Conversion Experience
*Objective: Modernize customer communication by connecting the contact form to `/api/Email/contact` with rate-limiting feedback, while harmonizing WhatsApp consultation with self-service cart purchases.*

| Task ID | Title | Priority | Complexity | Dependencies | Status |
|---|---|---|---|---|---|
| `TASK-701` | Live Contact Form Integration with Backend Email Service | Medium | Small | `TASK-101`, `TASK-103` | Pending |
| `TASK-702` | Dual Conversion Integration (Cart Pre-fill & Dynamic WhatsApp Inquiries) | High | Medium | `TASK-402`, `TASK-303` | Pending |

---

### Phase 8: Production Polish, Performance, SEO & Quality Assurance
*Objective: Finalize production readiness with dynamic JSON-LD structured data for products, accessibility compliance, asset caching, end-to-end integration verification, and automated QA.*

| Task ID | Title | Priority | Complexity | Dependencies | Status |
|---|---|---|---|---|---|
| `TASK-801` | Dynamic SEO Structured Data, Metadata & i18n Dictionary Parity | High | Medium | `TASK-303`, `TASK-501` | Pending |
| `TASK-802` | End-to-End E-Commerce QA, Error Boundary Hardening & Smoke Test Suite | Critical | Large | All preceding tasks | Pending |

---

## 3. Critical Path & Recommended Execution Sequence

1. **Step 1 (Infrastructure):** Execute `TASK-101`, `TASK-102`, `TASK-103` to create the client communication and state foundation.
2. **Step 2 (Auth Core):** Execute `TASK-201`, `TASK-202`, `TASK-203` so user identities, JWT tokens, and address management are established.
3. **Step 3 (Catalog):** Execute `TASK-301`, `TASK-302`, `TASK-303` to turn the static showcase into a dynamic, API-driven store.
4. **Step 4 (Cart & Wishlist):** Execute `TASK-401`, `TASK-402`, `TASK-403` to enable item selection, guest storage, and cart management.
5. **Step 5 (Checkout & Payments):** Execute `TASK-501`, `TASK-502`, `TASK-503` to complete order placement and AmwalPay / Bank Transfer payments.
6. **Step 6 (Post-Purchase & Support):** Execute `TASK-601`, `TASK-602`, `TASK-701`, `TASK-702` for order tracking, invoice details, email contact, and WhatsApp synergy.
7. **Step 7 (Final Hardening):** Execute `TASK-801`, `TASK-802` for SEO schemas, accessibility, performance optimization, and automated verification.
