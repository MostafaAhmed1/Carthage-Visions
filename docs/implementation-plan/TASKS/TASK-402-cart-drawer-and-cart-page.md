# TASK-402: Cart Slide-over Drawer & Dedicated Cart Review Page

**Task ID:** `TASK-402`  
**Phase:** Phase 4: Shopping Cart & Wishlist System  
**Priority:** High  
**Estimated Complexity:** Large  
**Dependencies:** `TASK-401`, `TASK-303`  

---

## 1. Objective
Build an interactive, animated slide-over mini-cart drawer and a dedicated full-page shopping cart (`/cart`) with itemized breakdowns, quantity controls, coupon code entry, free shipping progress indicators, and prominent checkout entry points.

---

## 2. Description & Required Work

1. **Slide-Over Mini-Cart Drawer (`src/components/cart/CartDrawer.jsx`):**
   - Renders as a side sheet (slides from right in LTR, left in RTL) using Framer Motion.
   - Triggered automatically when adding an item or tapping the header Cart badge button.
   - Header: "Your Cart (X items)" with close button.
   - Body: Scrollable list of cart items (`CartItemRow.jsx`):
     - Product thumbnail, title (linked to product detail), unit price.
     - Quantity stepper `[- 1 +]` and trash removal button.
     - Live subtotal per item.
   - Empty State: Elegant empty shopping bag illustration, message, and "Browse Products" CTA button.
   - Footer:
     - Subtotal, shipping note ("Shipping calculated at checkout").
     - Primary button: **"Proceed to Checkout"** (links to `/checkout`).
     - Secondary button: **"View Full Cart"** (links to `/cart`).
2. **Dedicated Cart Page (`src/pages/Cart.jsx`):**
   - Two-column layout on desktop:
     - Left Column (8 cols): Table/list of cart items with full details, clear cart action, and "Continue Shopping" link.
     - Right Column (4 cols): Order summary card:
       - Subtotal, estimated shipping, discount row (if applied).
       - Promo/Coupon Code input field with apply button.
       - Total Amount in bold luxury type.
       - "Proceed to Checkout" primary CTA button.
       - Trust & Security badges (SSL encryption, official warranty, return guarantee).
3. **Header Cart Trigger:**
   - Update `src/components/layout/Header.jsx`:
     - Add Cart Icon with animated badge counter displaying `totalItemsCount`.
     - Tapping toggles `cartStore.toggleDrawer()`.

---

## 3. Relevant Files & Paths
- `src/components/cart/CartDrawer.jsx`
- `src/components/cart/CartItemRow.jsx`
- `src/components/cart/CartSummary.jsx`
- `src/pages/Cart.jsx`
- `src/components/layout/Header.jsx`
- `src/i18n/locales/{ar,en}.js`
- `src/App.jsx`

---

## 4. Expected Outcome & Acceptance Criteria
- [ ] Cart drawer opens smoothly from the side upon adding an item or clicking the header icon.
- [ ] Quantity adjustments within the drawer/page recalculate prices immediately.
- [ ] Removing an item animates out smoothly with an undo option or confirmation toast.
- [ ] The full `/cart` page provides a comprehensive order review before committing to checkout.
- [ ] Responsive across mobile, tablet, and desktop with natural RTL mirroring.

---

## 5. Verification Requirements
- Test drawer toggle on both Arabic (RTL) and English (LTR) locales.
- Add multiple items, modify quantities, and confirm subtotals match unit price multiplied by quantity.
