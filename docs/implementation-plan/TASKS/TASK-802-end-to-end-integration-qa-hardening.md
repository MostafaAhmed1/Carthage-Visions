# TASK-802: End-to-End E-Commerce QA, Error Boundary Hardening & Smoke Test Suite

**Task ID:** `TASK-802`  
**Phase:** Phase 8: Production Polish, Performance, SEO & Quality Assurance  
**Priority:** Critical  
**Estimated Complexity:** Large  
**Dependencies:** All preceding tasks (`TASK-101` through `TASK-801`)  

---

## 1. Objective
Perform exhaustive end-to-end testing across customer browsing, cart management, user authentication, checkout workflows, and order tracking, hardening React Error Boundaries, tuning bundle performance, and updating the repository QA scripts for continuous validation.

---

## 2. Description & Required Work

1. **Error Boundary & Graceful Degradation Hardening:**
   - Enhance `src/components/layout/ErrorBoundary.jsx`:
     - Catch uncaught render errors or network failures in nested routes.
     - Display an on-brand calm recovery screen with "Reload Page", "Return to Home", and "Report Issue on WhatsApp" actions.
   - Add granular component-level error boundaries around dynamic widgets (e.g., AmwalPay return verification, dynamic specifications table, video player).
2. **Quality Assurance Scripts Update:**
   - Update `scripts/ssr-smoke.mjs` to include new routes (`/cart`, `/checkout`, `/auth/login`, `/auth/register`, `/account/*`, `/payment-result`) ensuring all render cleanly without SSR or provider exceptions.
   - Update `scripts/check-links.mjs` to validate internal routes and WhatsApp payload formats.
3. **End-to-End User Journey Verification:**
   - **Journey 1 (Guest Shopper):** Browse products -> Filter by price -> View product detail -> Add to cart -> View cart -> Click checkout -> Prompted to log in -> Registers new account -> Cart retained -> Completes checkout via Cash on Delivery -> Views order receipt.
   - **Journey 2 (Returning Customer with Card):** Logs in -> Adds item to cart -> Proceeds to checkout -> Chooses saved address -> Selects AmwalPay -> Submits order -> Redirected to AmwalPay -> Returns to `/payment-result` -> Verified -> Views order in Account Orders.
   - **Journey 3 (Direct Transfer Customer):** Places order with Direct Transfer -> Sees bank accounts -> Uploads receipt image -> Proof submitted -> Logs into Blazor Admin Dashboard -> Approves proof -> Refreshes customer order page -> Status updates to `Processing`.
   - **Journey 4 (Consultative Lead):** Browses camera system -> Adds 3 cameras to cart -> Clicks "Inquire on WhatsApp" -> WhatsApp opens with pre-populated message including exact models and quantities.
4. **Bundle & Performance Optimization:**
   - Run `npm run build` and inspect Rollup chunk sizes.
   - Ensure dynamic imports (`React.lazy`) isolate heavyweight dependencies (Three.js, Framer Motion, QR/barcode scanners if any).
   - Verify Lighthouse scores: Performance > 90, Accessibility > 95, Best Practices > 95, SEO > 95.

---

## 3. Relevant Files & Paths
- `src/components/layout/ErrorBoundary.jsx`
- `scripts/ssr-smoke.mjs`
- `scripts/check-links.mjs`
- `vite.config.js`
- `package.json`

---

## 4. Expected Outcome & Acceptance Criteria
- [ ] All 4 end-to-end journeys succeed without runtime errors or broken states.
- [ ] `npm run qa` executes and passes all test checks: lint, i18n, links, analytics, build, and ssr-smoke.
- [ ] No unhandled Promise rejections or console errors occur during payment, cart, or auth operations.
- [ ] Production build succeeds with optimal chunking and minimal bundle footprint.

---

## 5. Verification Requirements
- Execute full QA pipeline: `npm run qa` and verify zero errors.
- Test the application across Chrome, Safari/iOS, Firefox, and Edge in both desktop and mobile viewports.
