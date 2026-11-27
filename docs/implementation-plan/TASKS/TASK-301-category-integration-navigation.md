# TASK-301: Category Hierarchy & Dynamic Navigation Integration

**Task ID:** `TASK-301`  
**Phase:** Phase 3: Dynamic Product Discovery, Search & Catalog  
**Priority:** High  
**Estimated Complexity:** Medium  
**Dependencies:** `TASK-102`  

---

## 1. Objective
Replace static category definitions in `src/data/products.js` with live category hierarchy fetched from `/api/Category/main` and `/api/Category`, integrating them dynamically into the main header navigation, mega-menu, and mobile drawer.

---

## 2. Description & Required Work

1. **API Integration & TanStack Query Hook:**
   - Create `src/hooks/useCategoriesQuery.js`:
     - Query key: `['categories', 'tree']`.
     - Fetch: `GET /api/Category` (or `/api/Category/main` + subcategories).
     - Transform: Normalize category entity `{ id, name, description, image, subCategories }`.
     - Cache settings: `staleTime: 10 * 60 * 1000` (10 minutes).
2. **Navigation Dynamic Linkage:**
   - Update `src/components/layout/Header.jsx` and `src/components/layout/MoreMenu.jsx`:
     - Instead of hardcoded nav items, render dynamic category dropdown or mega-menu linking to `/products?categoryId={id}` (see ADR-008 in `DECISIONS.md` — categories use ID-based query params, not slugs).
     - Support subcategories in dropdown menus.
   - Update mobile navigation drawer to dynamically display collapsible category accordions.
3. **Category Overview Page (`src/pages/Products.jsx`):**
   - Update category grid to display categories loaded from the API with their uploaded thumbnail images.
   - Use `src/components/ui/ApiImage.jsx` (created in `TASK-101`) with `resolveImageUrl(cat.image?.filePath)` for category images. Do NOT use `SmartImage` for API-served paths.
   - Display category product count where available or link directly to category filtered products.
4. **Fallback Handling:**
   - Ensure that if the backend API is temporarily offline during development, a graceful fallback renders cached categories or empty state without crashing the shell.

---

## 3. Relevant Files & Paths
- `src/api/categories.js`
- `src/hooks/useCategoriesQuery.js`
- `src/components/layout/Header.jsx`
- `src/components/layout/MoreMenu.jsx`
- `src/components/catalog/CategoryCard.jsx`
- `src/components/ui/ApiImage.jsx` *(created in TASK-101 — use for API images)*
- `src/pages/Products.jsx`
- `src/utils/media.js`

---

## 4. Expected Outcome & Acceptance Criteria
- [ ] Categories displayed in header navigation and products overview are dynamically fetched from the API.
- [ ] Categories created in the Blazor Admin Dashboard automatically reflect in the frontend upon cache expiry.
- [ ] Category images uploaded through the dashboard resolve properly using `resolveImageUrl`.
- [ ] Loading skeletons render gracefully while categories load.

---

## 5. Verification Requirements
- Create or update a category in the Admin Dashboard; verify it appears in the frontend navigation.
- Inspect network tab to verify single query with proper cache retention.
