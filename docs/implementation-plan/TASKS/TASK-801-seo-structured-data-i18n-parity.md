# TASK-801: Dynamic SEO Structured Data, Metadata & i18n Dictionary Parity

**Task ID:** `TASK-801`  
**Phase:** Phase 8: Production Polish, Performance, SEO & Quality Assurance  
**Priority:** High  
**Estimated Complexity:** Medium  
**Dependencies:** `TASK-303`, `TASK-501`  

---

## 1. Objective
Generate dynamic JSON-LD Schema.org structured data for live products and categories, update sitemaps and open-graph meta tags, and audit Arabic and English i18n translation dictionaries to ensure 100% bilingual parity across all newly introduced e-commerce flows (Cart, Checkout, Account, Orders, Payments).

---

## 2. Description & Required Work

1. **Dynamic JSON-LD Schema Generation:**
   - Update `src/components/layout/Seo.jsx`:
     - **Product Schema:** Dynamically populate `@type: Product`, `name`, `description`, `image`, `sku`, `offers` (`@type: Offer`, `price`, `priceCurrency`, `availability: InStock / OutOfStock`, `seller: Carthage Visions`).
     - **BreadcrumbList Schema:** Root -> Category -> Product title.
     - **CollectionPage Schema:** For category and filtered listing views.
2. **i18n Dictionary Expansion:**
   - Audit and expand `src/i18n/locales/ar.js` and `src/i18n/locales/en.js`:
     - `auth.*`: Login, registration, password validation hints, forgot/reset password text, error messages.
     - `cart.*`: Drawer titles, empty state, subtotal, shipping notes, clear cart confirmation.
     - `checkout.*`: Steps, address selector, payment method descriptions, terms acceptance, order placement.
     - `orders.*`: History tabs, order cards, status badges, timelines, invoice labels, cancel order prompts.
     - `payments.*`: AmwalPay redirect notices, return messages, direct transfer instructions, proof upload labels.
     - `account.*`: Profile tabs, address book management, change password feedback.
   - Run verification script: `npm run check:i18n` to guarantee zero missing keys between AR and EN.
3. **Open Graph & Social Cards:**
   - Ensure dynamic Open Graph tags (`og:title`, `og:description`, `og:image`, `og:url`) are set for all dynamic product routes using real API image assets.

---

## 3. Relevant Files & Paths
- `src/components/layout/Seo.jsx`
- `src/i18n/locales/ar.js`
- `src/i18n/locales/en.js`
- `scripts/check-i18n.mjs`
- `src/pages/ProductDetail.jsx`
- `src/pages/Products.jsx`

---

## 4. Expected Outcome & Acceptance Criteria
- [ ] Every product detail page renders valid Google Rich Results-compliant JSON-LD Product schema.
- [ ] `npm run check:i18n` passes with zero missing keys, zero empty strings, and zero literal translation misses.
- [ ] Switching between Arabic and English updates every single UI element without untranslated leftovers.
- [ ] Social card previews render product images and localized titles properly.

---

## 5. Verification Requirements
- Validate generated JSON-LD using Google Rich Results Test or Schema Validator tool.
- Run `npm run check:i18n` and ensure exit code is 0.
