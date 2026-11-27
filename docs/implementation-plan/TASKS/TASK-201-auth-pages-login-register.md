# TASK-201: Customer Authentication Flows (Login, Register & JWT Session)

**Task ID:** `TASK-201`  
**Phase:** Phase 2: Authentication & Customer Account Management  
**Priority:** Critical  
**Estimated Complexity:** Medium  
**Dependencies:** `TASK-102`, `TASK-103`  

---

## 1. Objective
Build the customer authentication pages (`/auth/login`, `/auth/register`) and modal trigger, integrating with backend endpoints `/api/Auth/login` and `/api/Auth/register`, securely managing JWT access and refresh tokens, and triggering automatic guest cart synchronization upon sign-in.

---

## 2. Description & Required Work

1. **API Integration:**
   - Connect `src/api/auth.js` to:
     - `POST /api/Auth/login`: payload `{ email, password }` -> returns `{ token, refreshToken, user }`.
     - `POST /api/Auth/register`: payload `{ firstName, email, password, confirmPassword, phoneNumber }` -> returns `{ token, refreshToken, user }`.
2. **UI Pages & Components:**
   - Create `src/pages/auth/Login.jsx`:
     - Clean, focused layout with brand typography and subtle ivory/sand background.
     - Inputs: Email address, Password (with show/hide eye toggle), "Remember me" checkbox, "Forgot password?" link.
     - Validation: Email regex, required fields, backend error banner.
     - Submit state: Button spinner and disabled state during submission.
     - Post-login: Redirect to intended return URL (`location.state?.from`) or `/account`.
   - Create `src/pages/auth/Register.jsx`:
     - Inputs: First Name, Email, Phone Number, Password, Confirm Password, Terms acceptance checkbox.
     - Password strength hints (min 6 chars, uppercase, lowercase, number, special char matching backend regex: `^(?=.*[a-z])(?=.*[A-Z])(?=.*[^\w\d\s])(?=.*[\d]).{6,}$`).
     - Post-registration: Auto-login and welcome notification.
3. **Session & Cart Merge Hook:**
   - Upon successful login or registration, store tokens via `useAuthStore.getState().setAuth(...)`.
   - Dispatch event or call `useCartStore.getState().mergeGuestCart()` (implemented in Phase 4) so guest items are not lost.
4. **Header Integration:**
   - Update `src/components/layout/Header.jsx`:
     - Replace static phone button or add an Account icon button.
     - If guest: clicking navigates to `/auth/login` or opens Auth modal.
     - If authenticated: shows customer first name with dropdown menu ("My Account", "My Orders", "Wishlist", "Sign Out").
5. **Route Protection:**
   - Create `src/components/auth/ProtectedRoute.jsx` to guard `/account/*` and `/checkout` routes, redirecting unauthenticated visitors to `/auth/login` while preserving return state.
   - Ensure the return URL is captured in `location.state.from` so after login the user is redirected back to their intended page (e.g. `/checkout` redirects to login → after login returns to `/checkout`).
6. **Sign Out & Token Revocation:**
   - On logout (dropdown "Sign Out"), call `POST /api/Auth/revoke-token` with the stored refresh token before clearing local credentials.
   - This invalidates the refresh token server-side, preventing token reuse.
   - On revoke success or failure (network error), clear `localStorage` keys (`cv_auth_token`, `cv_refresh_token`) and redirect to `/`.
   - Acceptance: `useAuthStore.getState().logout()` must call `revokeToken(refreshToken)` before clearing state.

---

## 3. Relevant Files & Paths
- `src/api/auth.js`
- `src/pages/auth/Login.jsx`
- `src/pages/auth/Register.jsx`
- `src/components/auth/ProtectedRoute.jsx`
- `src/components/layout/Header.jsx`
- `src/stores/authStore.js`
- `src/i18n/locales/{ar,en}.js`
- `src/App.jsx`

---

## 4. Expected Outcome & Acceptance Criteria
- [ ] Customers can register with valid credentials and receive JWT + Refresh Token.
- [ ] Registered customers can log in, retain session in `localStorage`, and navigate protected routes.
- [ ] Header displays customer status dynamically (Guest vs Authenticated dropdown).
- [ ] Password validation conforms to backend regex and gives bilingual error messages.
- [ ] Expired tokens refresh silently without interrupting customer navigation.
- [ ] Logout calls `POST /api/Auth/revoke-token` before clearing local credentials.
- [ ] After login, the user is redirected to their originally intended page (e.g. `/checkout`) via `location.state.from`.

---

## 5. Verification Requirements
- Register a test customer via the UI and verify user creation in the database.
- Log out and log in again with credentials; confirm JWT is sent in subsequent request headers.
- Verify redirect to `/auth/login` when accessing protected `/account` while logged out.
