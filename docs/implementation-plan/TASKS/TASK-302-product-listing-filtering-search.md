# TASK-302: Product Listing, Faceted Filters, Search & Pagination

**Task ID:** `TASK-302`  
**Phase:** Phase 3: Dynamic Product Discovery, Search & Catalog  
**Priority:** Critical  
**Estimated Complexity:** Large  
**Dependencies:** `TASK-301`  

---

## 1. Objective
Transform the product catalogue pages into a high-performance, conversion-oriented listing experience with server-side pagination, debounced full-text search, faceted filtering (price range, in-stock, category selection), and multi-criteria sorting synchronized with browser URL query parameters.

---

## 2. Description & Required Work

1. **API Integration & Query Hook:**
   - Create `src/hooks/useProductsQuery.js`:
     - Query key: `['products', 'list', { pageIndex, pageSize, searchTerm, minPrice, maxPrice, inStock, hasDiscount, categoryIds, sortBy, ascending }]`.
     - Wired to `GET /api/Product/filter` (or `GET /api/Product/search` when search term is active).
     - Returns `PaginatedList<ProductDto>`: `{ items, pageIndex, totalPages, totalCount, hasPreviousPage, hasNextPage }`.
2. **URL State Synchronization:**
   - Use `useSearchParams()` from `react-router-dom` to mirror all active filters:
     `?q=camera&cat=guid1,guid2&min=50&max=300&inStock=true&sort=price&asc=false&page=1`
   - Enables direct sharing of filtered results, bookmarking, and native browser Back/Forward navigation.
3. **Faceted Filter Sidebar & Drawer (`src/components/catalog/ProductFilters.jsx`):**
   - Desktop: Sticky sidebar with collapsible accordion filter groups.
   - Mobile: Slide-up filter drawer with sticky "Show X Results" apply button and badge counter.
   - Filter controls:
     - Categories multi-select checkboxes.
     - Dual-thumb price range slider (or min/max numeric inputs).
     - "In Stock Only" toggle switch.
     - "On Sale / Discounted" toggle switch.
     - "Clear All Filters" reset button.
4. **Search Bar with Debounce (`src/components/catalog/ProductSearch.jsx`):**
   - Clean search input in catalogue header with instant clear (X) button.
   - 400ms debounce before updating URL and querying API.
5. **Sort Dropdown:**
   - Options: "Newest Arrivals", "Price: Low to High", "Price: High to Low", "Alphabetical".
6. **Product Card Enhancements (`src/components/catalog/ProductCard.jsx`):**
   - Display real product image using `src/components/ui/ApiImage.jsx` with `resolveImageUrl(product.images[0]?.filePath)`. Do NOT use `SmartImage` for API image URLs.
   - **Product URL Strategy (see ADR-008 in `DECISIONS.md`):** Link to product detail using the ID-based URL pattern:
     ```javascript
     import { slugify } from '../../lib/slugify'
     // Product card href:
     const href = `/products/${slugify(product.name)}--${product.id}`
     ```
   - Display original price and discounted price with percentage badge (e.g., "Save 15%").
   - Stock status badge: "In Stock" (green), "Low Stock" (amber, if stock < 5), "Out of Stock" (red).
   - Quick action: "Add to Cart" button directly on hover / touch, plus Wishlist heart icon.
   - Retain secondary WhatsApp button linking to pre-filled inquiry.
7. **Pagination Controls:**
   - Accessible pagination footer: Previous, page number buttons, Next, and "Showing X–Y of Z products".

---

## 3. Relevant Files & Paths
- `src/api/products.js`
- `src/hooks/useProductsQuery.js`
- `src/pages/Products.jsx`
- `src/pages/ProductCategory.jsx`
- `src/components/catalog/ProductCard.jsx`
- `src/components/catalog/ProductFilters.jsx`
- `src/components/catalog/ProductSearch.jsx`
- `src/components/ui/Skeleton.jsx`
- `src/components/ui/ApiImage.jsx` *(created in TASK-101 — use for API images)*
- `src/lib/slugify.js` *(created in TASK-101 — for product card href construction)*
- `src/utils/media.js`

---

## 4. Expected Outcome & Acceptance Criteria
- [ ] Products load dynamically from backend database with smooth skeleton transitions.
- [ ] Searching by keyword filters products accurately and debounces input without lag.
- [ ] Faceted filters (price, stock, category) update results and URL query parameters cleanly.
- [ ] Changing pages scrolls smoothly to the top of the product grid.
- [ ] Empty state renders when no products match filters, offering a single-tap "Reset Filters" action.

---

## 5. Verification Requirements
- Apply multiple filters (e.g., price range + category), copy the browser URL, paste into an incognito window, and verify exact filter restoration.
- Test pagination across multiple pages and verify item counts match backend totals.
