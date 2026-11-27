# Carthage Visions — E-Commerce Transformation Roadmap

Welcome to the implementation and transformation roadmap for **Carthage Visions (قرطاج فيجن)**.

This documentation suite provides a complete, production-grade roadmap to transform the existing React frontend into a high-end, conversion-focused E-Commerce web application that consumes the existing ASP.NET Core Web API (`backend/ECommerceApp.API`) and integrates with the operational Blazor Admin Dashboard (`backend/ECommerceApp.WebSite`).

---

## 1. Project Vision

Carthage Visions is a premium security camera installation and technology equipment provider based in Barka, Oman. The website possesses an editorial luxury design aesthetic, smooth motion choreography, and bilingual Arabic (RTL) / English (LTR) typography.

**Transformation Goal:**
Transition the application from a static brochure website with WhatsApp-only CTAs into an elite, end-to-end E-Commerce platform featuring:
- Live dynamic catalog, category trees, and faceted search/filtering.
- Rich product detail experiences with dynamic specifications, multiple images, and video players.
- Customer authentication, profile management, and saved address books.
- Persistent shopping cart with guest storage and automatic server merge upon login.
- Wishlist management and interactive feedback.
- Multi-method checkout supporting:
  1. **AmwalPay** (Credit/Debit cards via secure 3D-Secure hosted redirect and verification).
  2. **Direct Bank / Mobile Wallet Transfer** (with payment proof image upload and admin verification).
  3. **Cash on Delivery (COD)**.
- Customer order history with live delivery timelines, printable invoices, and pending payment retries.
- A **Dual Conversion Model** combining self-service online checkout with dynamic, pre-filled WhatsApp consultation inquiries.

---

## 2. Roadmap Document Navigation

The planning suite is organized into the following structured files:

| File | Purpose |
|---|---|
| [`REPOSITORY_AUDIT.md`](./REPOSITORY_AUDIT.md) | Exhaustive findings from inspecting `Carthage-visions` and the backend `E-Commerce` API & Blazor Dashboard. |
| [`ARCHITECTURE.md`](./ARCHITECTURE.md) | Technical architecture, data flow diagrams, state management strategy, network layer design, and directory structure. |
| [`ROADMAP.md`](./ROADMAP.md) | 8 implementation phases, critical path analysis, task matrix, and dependency graphs. |
| [`PROGRESS.md`](./PROGRESS.md) | **Single source of truth for task progress.** Master status table with completed, in-progress, and next tasks. |
| [`DECISIONS.md`](./DECISIONS.md) | Architectural Decision Records (ADRs), technical trade-offs, assumptions, and key design choices. |
| [`TASKS/`](./TASKS/) | Dedicated markdown task files for each of the 21 atomic tasks across all 8 phases. |

---

## 3. Implementation Phases Summary

- **Phase 1: Foundation, Network Layer & State Infrastructure** (`TASK-101` to `TASK-103`)
  - Axios client, Vite proxy, JWT interceptors, TanStack Query, Zustand stores, and Toast notifications.
- **Phase 2: Authentication & Customer Account Management** (`TASK-201` to `TASK-203`)
  - Customer login, registration, password recovery code/token flows, profile update, and address book manager.
- **Phase 3: Dynamic Product Discovery, Search & Catalog** (`TASK-301` to `TASK-303`)
  - Dynamic category hierarchy, faceted filter sidebar, debounced search, and media-rich product detail pages.
- **Phase 4: Shopping Cart & Wishlist System** (`TASK-401` to `TASK-403`)
  - Guest cart with localStorage persistence, post-login server merge, slide-over cart drawer, cart review page, and wishlist.
- **Phase 5: Multi-Method Checkout & Payment Gateway Integration** (`TASK-501` to `TASK-503`)
  - Checkout flow, address selector, Cash on Delivery, AmwalPay gateway redirect & verification, and Direct Transfer receipt upload.
- **Phase 6: Customer Order Management & Order Tracking** (`TASK-601` to `TASK-602`)
  - Customer order history, fulfillment status timeline, itemized tax invoice, and payment retry flow.
- **Phase 7: Engagement, Contact Form & Dual-Conversion Experience** (`TASK-701` to `TASK-702`)
  - Live contact form wired to backend email service with rate limiting, and WhatsApp pre-filled inquiry synergy.
- **Phase 8: Production Polish, Performance, SEO & Quality Assurance** (`TASK-801` to `TASK-802`)
  - Dynamic JSON-LD Product schemas, complete i18n dictionary parity, error boundary hardening, and end-to-end smoke testing.

---

## 4. Instructions for AI Coding Agents

This roadmap is designed for autonomous, incremental execution by AI agents that may stop and resume across sessions.

### Step-by-Step Task Execution Protocol:

1. **Check Status First:**
   - Open [`PROGRESS.md`](./PROGRESS.md) and read the **Next Recommended Task**.
2. **Read the Task Specification:**
   - Open the corresponding file in `docs/implementation-plan/TASKS/TASK-XXX-...md`.
   - Review the Objective, Required Work, Relevant Files, Dependencies, and Acceptance Criteria.
3. **Execute the Task:**
   - Implement the work strictly within the scope of that task.
   - Do not refactor unrelated files or execute subsequent tasks prematurely.
4. **Verify Implementation:**
   - Follow the **Verification Requirements** outlined in the task file.
   - Run relevant validation scripts (`npm run lint`, `npm run check:i18n`, `npm run build`, or targeted component tests).
5. **Update Progress:**
   - In [`PROGRESS.md`](./PROGRESS.md), mark the task as completed:
     Change `[ ] NOT STARTED` or `[/] IN PROGRESS` to `[X] COMPLETED`.
   - Record the completion timestamp.
   - Update the **Next Recommended Task** to the next pending task in sequence.
   - Recalculate completion metrics.

---

## 5. Architectural Guardrails & Quality Standards

- **Zero Breaking Changes to Visual Design:** All new components must strictly utilize existing Tailwind tokens (`ink`, `ivory`, `sand`, `brass`, `terracotta`) and typography (`Cormorant Garamond`, `Manrope`, `Amiri`, `IBM Plex Sans Arabic`).
- **Strict Bilingual RTL/LTR Parity:** Every UI string must reside in `src/i18n/locales/{ar,en}.js`. Never hardcode raw copy inside components.
- **No Direct Backend Alteration:** The frontend must adapt to the existing backend API contracts and schemas documented in [`REPOSITORY_AUDIT.md`](./REPOSITORY_AUDIT.md).
- **Graceful Error Handling:** Never leave the user on a blank screen or unhandled network failure. Provide informative toasts, fallback empty states, and retry buttons.
