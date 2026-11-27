# TASK-103: Global Toast Notification & Modal System

**Task ID:** `TASK-103`  
**Phase:** Phase 1: Foundation, Network Layer & State Infrastructure  
**Priority:** High  
**Estimated Complexity:** Small  
**Dependencies:** `TASK-102`  

---

## 1. Objective
Design and implement an accessible, elegant toast notification and modal feedback system matching Carthage Visions' luxury architectural aesthetic (`ivory`, `ink`, `sand`, `brass`, `terracotta`), providing real-time feedback for cart mutations, auth events, payment notices, and error alerts in both Arabic (RTL) and English (LTR).

---

## 2. Description & Required Work

1. **Toast Store (`src/stores/toastStore.js`):**
   - State: `toasts` array of `{ id, type: 'success' | 'error' | 'info' | 'warning', title, message, duration }`.
   - Actions: `addToast(toast)`, `removeToast(id)`, `clearToasts()`.
   - Helper methods: `toast.success(msg, title)`, `toast.error(msg, title)`, `toast.info(msg, title)`.
2. **Toast Container & Components (`src/components/ui/Toast.jsx`):**
   - Animated stack rendered via Framer Motion `AnimatePresence`.
   - Fixed positioning: top-right in LTR, top-left in RTL (or floating center bottom on mobile).
   - Styled with subtle borders (`border-ink/10`), ivory cards, micro brass accents, and status icons (Check, AlertCircle, Info, X).
   - Auto-dismiss with progress bar or timeout (default 4 seconds).
   - Dismissible via close button or swipe gesture.
3. **App Integration:**
   - Mount `<ToastContainer />` inside `src/components/layout/Layout.jsx`.
   - Wire Axios error handler from `TASK-101` to automatically dispatch `toast.error(errorMessage)` when network requests fail.

---

## 3. Relevant Files & Paths
- `src/stores/toastStore.js`
- `src/components/ui/Toast.jsx`
- `src/components/layout/Layout.jsx`
- `src/api/client.js`

---

## 4. Expected Outcome & Acceptance Criteria
- [ ] Any component can invoke `useToast().success('Added to cart')` or `toast.error('Invalid credentials')`.
- [ ] Notifications animate in and out smoothly with Framer Motion without blocking page interaction.
- [ ] Full RTL/LTR awareness: icons and text alignment adjust dynamically based on active language.
- [ ] Accessible `role="status"` or `role="alert"` announcements for screen readers.

---

## 5. Verification Requirements
- Trigger a toast programmatically in both Arabic and English; verify correct alignment, styling, and auto-dismissal.
- Confirm keyboard dismissibility and screen reader accessibility.
