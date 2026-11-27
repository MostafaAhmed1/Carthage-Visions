# TASK-202: Password Reset & Verification Flows

**Task ID:** `TASK-202`  
**Phase:** Phase 2: Authentication & Customer Account Management  
**Priority:** High  
**Estimated Complexity:** Medium  
**Dependencies:** `TASK-201`  

---

## 1. Objective
Implement the self-service password recovery flow allowing users to request a password reset, receive an email with a 6-digit code or reset link, verify the code, and set a new password, integrating with backend endpoints protected by ASP.NET Core rate limiting.

---

## 2. Description & Required Work

1. **API Integration:**
   - Connect `src/api/auth.js` to:
     - `POST /api/Auth/forgot-password`: payload `{ email }` -> initiates reset code via email.
     - `POST /api/Auth/verify-reset-code`: payload `{ email, code }` -> verifies valid code.
     - `POST /api/Auth/reset-password`: payload `{ email, code, newPassword, confirmPassword }` -> updates password.
     - `POST /api/Auth/reset-password-with-token`: payload `{ token, newPassword, confirmPassword }` -> resets password when opening email link with token.
2. **UI Implementation (`src/pages/auth/ForgotPassword.jsx` & `ResetPassword.jsx`):**
   - **Step 1 (Request):** Customer inputs registered email address. Shows rate-limit warning if triggered (`ContactFormPolicy` / `PasswordResetPolicy` 429 response handled gracefully).
   - **Step 2 (Code Entry):** 6-digit pin code input with auto-focus advance, countdown timer for resend (60 seconds), and code verification button.
   - **Step 3 (New Password):** New password and confirm password inputs with real-time complexity validation.
   - **Token Route (`/auth/reset-password?token=...&email=...`):** Directly opens Step 3 if user clicked the email link.
3. **i18n & Feedback:**
   - Add translation keys in `src/i18n/locales/{ar,en}.js` for all recovery steps, error alerts, and success messages.
   - On successful reset, toast notification appears and redirects user to `/auth/login`.

---

## 3. Relevant Files & Paths
- `src/api/auth.js`
- `src/pages/auth/ForgotPassword.jsx`
- `src/pages/auth/ResetPassword.jsx`
- `src/i18n/locales/{ar,en}.js`
- `src/App.jsx`

---

## 4. Expected Outcome & Acceptance Criteria
- [ ] Customers can initiate password reset from the login page.
- [ ] Entering the 6-digit code verifies against `/api/Auth/verify-reset-code`.
- [ ] Direct token links from emails bypass code entry and allow direct password reset.
- [ ] Rate limiting (HTTP 429) displays a calm, bilingual cooldown message rather than a generic error.
- [ ] Password update successfully invalidates previous credentials and allows login with new password.

---

## 5. Verification Requirements
- Submit forgot password for a test account; verify API request and successful response.
- Test 6-digit verification and new password setting.
- Test rate-limit trigger with multiple rapid submissions.
