# TASK-503: Direct Transfer / Wallet Payment & Proof Image Upload

**Task ID:** `TASK-503`  
**Phase:** Phase 5: Multi-Method Checkout & Payment Gateway Integration  
**Priority:** High  
**Estimated Complexity:** Medium  
**Dependencies:** `TASK-501`  

---

## 1. Objective
Implement the Direct Bank and Mobile Wallet transfer flow, allowing customers to view active bank accounts/wallets from `/api/DirectTransfer/wallets/active`, place an order with status `Pending`, and submit payment proof with receipt image upload and transaction notes via `POST /api/DirectTransfer/submit`.

---

## 2. Description & Required Work

1. **Active Wallets Display (`src/components/checkout/DirectTransferDetails.jsx`):**
   - Fetch active wallets via `GET /api/DirectTransfer/wallets/active`.
   - Returns list of `WalletAddressDto`: `{ id, name, address, isActive }` (e.g. Bank Muscat account, Vodafone Cash, InstaPay, Omantel Pay).
   - Display account cards with "Copy Account / IBAN" button and quick instructions.
2. **Proof Upload Modal & Form (`src/components/checkout/UploadProofModal.jsx`):**
   - Can be rendered directly after order placement or accessible later from the Order Details page.
   - Form fields:
     - **Wallet Account:** Select which account was paid into.
     - **Transfer Amount:** Numeric input pre-filled with order total.
     - **Receipt Image File Picker:** Supports image upload with live thumbnail preview. Validates file size (< 5MB) and formats (`.jpg`, `.jpeg`, `.png`, `.webp`).
     - **Customer Notes:** Optional transaction reference, sender phone number, or notes.
3. **Submission via Multipart Form Data:**
   - Construct `FormData`:
     ```javascript
     const formData = new FormData();
     formData.append('OrderId', orderId);
     formData.append('WalletId', selectedWalletId);
     formData.append('Amount', amount);
     formData.append('CustomerNotes', notes);
     formData.append('proofImage', file);
     ```
   - Submit to `POST /api/DirectTransfer/submit` with `Content-Type: multipart/form-data`.
4. **Post-Submission Feedback:**
   - Display confirmation screen: "Payment proof submitted successfully. Our team will verify your transfer and update your order status within 1-2 hours."
   - Link to Order Details page where the submitted proof status can be tracked (`GET /api/DirectTransfer/order/{orderId}`).

---

## 3. Relevant Files & Paths
- `src/api/directTransfer.js`
- `src/components/checkout/DirectTransferDetails.jsx`
- `src/components/checkout/UploadProofModal.jsx`
- `src/pages/Checkout.jsx`
- `src/i18n/locales/{ar,en}.js`

---

## 4. Expected Outcome & Acceptance Criteria
- [ ] Customers selecting Direct Transfer see active bank accounts/wallets retrieved from the database.
- [ ] Placing the order creates an order in `Pending` state and prompts for payment receipt upload.
- [ ] Uploading a proof image transmits multipart form data to `/api/DirectTransfer/submit` without serialization issues.
- [ ] Submitted proofs appear in the Blazor Admin Dashboard for approval/rejection.

---

## 5. Verification Requirements
- Submit a proof image with notes for a test order; verify receipt is saved on the backend under `wwwroot/uploads` and row created in `DirectTransferProofs`.
- Verify file format and size validations prevent uploading invalid documents.
