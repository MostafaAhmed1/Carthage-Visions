# TASK-203: Customer Portal: Profile, Address Book & Security Settings

**Task ID:** `TASK-203`  
**Phase:** Phase 2: Authentication & Customer Account Management  
**Priority:** High  
**Estimated Complexity:** Large  
**Dependencies:** `TASK-201`  

---

## 1. Objective
Build the customer account portal (`/account/*`) enabling customers to update personal profile details, manage their multi-address shipping book (add, edit, remove, set default), and change their account password, integrating with `/api/Users/*` endpoints.

---

## 2. Description & Required Work

1. **Account Layout & Navigation (`src/pages/account/AccountLayout.jsx`):**
   - Sub-navigation sidebar / tabs:
     - Profile & Personal Details (`/account/profile`)
     - Shipping Addresses (`/account/addresses`)
     - Order History (`/account/orders` — placeholder until Phase 6)
     - Wishlist (`/account/wishlist` — placeholder until Phase 4)
     - Sign Out (action)
   - Responsive tab bar for mobile viewports.
2. **Profile & Security View (`src/pages/account/Profile.jsx`):**
   - Fetch customer profile via `GET /api/Users/{id}`.
   - Profile Form: First Name, Phone Number, Email (read-only or editable). Update via `PUT /api/Users/{id}`.
   - Password Change Form: Current Password, New Password, Confirm New Password. Wired to `POST /api/Users/{userId}/change-password`.
3. **Address Book Management (`src/pages/account/Addresses.jsx`):**
   - List customer saved addresses returned from `GET /api/Users/{id}` (or address query).
   - Display address cards with indicators for Default Shipping Address.
   - Address Form Modal / Inline Form:
     - Fields: Country (`Oman` / `Egypt` / configurable), Governorate (`Al Batinah South`, `Muscat`, etc.), City, Street Address, Postal Code (optional), Phone Number, Delivery Instructions/Description, IsDefault checkbox.
     - **Important:** The backend `Address` entity has `Country = "مصر"` (Egypt) as a hardcoded default. The form's Country field must default to `import.meta.env.VITE_DEFAULT_COUNTRY` (default: `"Oman"`). The frontend must always explicitly send `Country` in the payload — never rely on the backend default.
   - Actions:
     - Add Address: `POST /api/Users/{userId}/addresses` (payload `AddressDto`).
     - Remove Address: `DELETE /api/Users/{userId}/addresses/{addressId}` with confirmation prompt.
     - Set Default Address: `PUT /api/Users/{userId}/addresses/{addressId}/default`.

---

## 3. Relevant Files & Paths
- `src/api/users.js`
- `src/pages/account/AccountLayout.jsx`
- `src/pages/account/Profile.jsx`
- `src/pages/account/Addresses.jsx`
- `src/components/account/AddressCard.jsx`
- `src/components/account/AddressModal.jsx`
- `src/i18n/locales/{ar,en}.js`
- `src/App.jsx`

---

## 4. Expected Outcome & Acceptance Criteria
- [ ] Customers can view and update their profile details.
- [ ] Customers can add multiple delivery addresses and toggle a default address.
- [ ] Address deletion removes the card with optimistic or immediate cache invalidation.
- [ ] Password change verifies current password before updating and displays bilingual feedback.
- [ ] Portal is fully responsive on mobile, tablet, and desktop with RTL alignment.

---

## 5. Verification Requirements
- Create an address via the UI, refresh the page, and verify persistence.
- Set an address as default and verify the backend reflects `IsDefault == true`.
- Attempt changing password with an incorrect current password and verify 400 error handling.
