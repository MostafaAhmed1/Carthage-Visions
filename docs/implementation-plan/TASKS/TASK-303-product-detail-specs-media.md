# TASK-303: Dynamic Product Detail Page, Specifications & Media Viewer

**Task ID:** `TASK-303`  
**Phase:** Phase 3: Dynamic Product Discovery, Search & Catalog  
**Priority:** Critical  
**Estimated Complexity:** Large  
**Dependencies:** `TASK-302`  

---

## 1. Objective
Redesign the product detail page to consume live product data from `/api/Product/{id}`, featuring a rich multi-image gallery with zoom, video player (HTML5 + embedded YouTube), category specification tables, live stock indicators, quantity selector, "Add to Cart", "Buy Now", and wishlist toggles.

> [!IMPORTANT]
> **Product URL Routing (ADR-008):** The detail page route is `/products/:productParam` where `productParam` may be either:
> - A bare `Guid` ID (e.g. from a direct link).
> - A slug-prefixed ID: `hikvision-4mp-dome--3fa85f64-...` (the slug is cosmetic; always extract the ID from after `--` or treat the entire param as an ID if no `--` is present).
> ```javascript
> const { productParam } = useParams()
> const id = productParam.includes('--') ? productParam.split('--').pop() : productParam
> ```
> See `src/lib/slugify.js` created in `TASK-101` and ADR-008 in `DECISIONS.md`.

---

## 2. Description & Required Work

1. **API Integration & Query Hook:**
   - Create `src/hooks/useProductDetailQuery.js`:
     - Query key: `['products', 'detail', id]`.
     - Fetch: `GET /api/Product/{id}`.
     - Returns `ProductDto`: `Id`, `Name`, `Description`, `BasePrice`, `DiscountedPrice`, `StockQuantity`, `IsAvailable`, `CategoryName`, `Images`, `Videos`, `Specifications`.
2. **Rich Multimedia Gallery (`src/components/catalog/ProductMediaViewer.jsx`):**
   - Main media display: High-resolution image zoom on hover, lightbox trigger on tap.
   - Use `src/components/ui/ApiImage.jsx` for all product images (do NOT use `SmartImage` for API-served paths).
   - Thumbnails strip: Displays all images and video thumbnails.
   - Video Playback:
     - HTML5 direct video player for uploaded videos (`/uploads/videos/...`).
     - Embedded responsive YouTube player for external video links (`YouTubeVideoUrls`).
     - Visual badge distinguishing video items from photos.
3. **Purchasing Action Block:**
   - Real-time stock status badge:
     - If `stockQuantity > 5`: "In Stock (Ships in 24h)".
     - If `1 <= stockQuantity <= 5`: "Only X left in stock — order soon".
     - If `stockQuantity <= 0` or `!isAvailable`: "Currently Out of Stock" (disables add to cart).
   - Price display:
     - Base price struck through if `discountedPrice` exists; discounted price highlighted in bold.
     - Calculated savings badge ("Save OMR X / X%").
   - Quantity selector: Increment/decrement buttons with min 1 and max `stockQuantity`.
   - Primary CTA: **"Add to Cart"** (dispatches to cart store and opens drawer).
   - Secondary CTA: **"Buy Now"** (adds to cart and navigates straight to `/checkout`).
   - Wishlist toggle button: Heart icon saving product to customer wishlist.
   - Retain Tertiary CTA: **"Consult on WhatsApp"** with message pre-filled with product title and link.
4. **Dynamic Specifications Table (`src/components/catalog/ProductSpecifications.jsx`):**
   - Render specifications dynamically from `product.specifications` array (`{ name, value, unit }`).
   - Group by category specification templates where applicable.
   - Clean, readable tabular layout matching brand typography.
5. **Related Products Strip:**
   - Fetch related products from `/api/Product/category/{categoryId}` (excluding current product).
   - Render in carousel or 4-column grid.

---

## 3. Relevant Files & Paths
- `src/api/products.js`
- `src/hooks/useProductDetailQuery.js`
- `src/pages/ProductDetail.jsx`
- `src/components/catalog/ProductMediaViewer.jsx`
- `src/components/catalog/ProductSpecifications.jsx`
- `src/components/catalog/ProductStickyBar.jsx`
- `src/components/catalog/ProductGallery.jsx`
- `src/components/ui/ApiImage.jsx` *(created in TASK-101 — use for all API product images)*
- `src/lib/slugify.js` *(created in TASK-101 — for URL extraction logic)*
- `src/utils/currency.js`

---

## 4. Expected Outcome & Acceptance Criteria
- [ ] Product details, images, and videos load dynamically by ID from the API.
- [ ] Quantity selector respects maximum available inventory.
- [ ] "Add to Cart" successfully increments cart count and displays visual confirmation.
- [ ] Dynamic specifications table renders all attributes configured in the Admin Dashboard.
- [ ] Out-of-stock items disable purchase buttons and offer a "Notify Me / Inquire on WhatsApp" action.

---

## 5. Verification Requirements
- Create a product with multiple images, a YouTube video URL, and custom specifications in the Admin Dashboard; verify all elements display correctly on the detail page.
- Test responsive sticky mobile bottom bar containing Price and "Add to Cart".
