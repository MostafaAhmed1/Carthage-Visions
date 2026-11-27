# TASK-701: Live Contact Form Integration with Backend Email Service

**Task ID:** `TASK-701`  
**Phase:** Phase 7: Engagement, Contact Form & Dual-Conversion Experience  
**Priority:** Medium  
**Estimated Complexity:** Small  
**Dependencies:** `TASK-101`, `TASK-103`  

---

## 1. Objective
Transform the static Contact page (`/contact`) by integrating a fully functional customer inquiry contact form wired to backend endpoint `POST /api/Email/contact`, complete with client-side validation, rate-limiting cooldown handling (`ContactFormPolicy`), and bilingual success feedback.

---

## 2. Description & Required Work

1. **API Integration (`src/api/email.js`):**
   - Connect to `POST /api/Email/contact`:
     - Payload (`ContactEmailDto`):
       ```json
       {
         "name": "string",
         "email": "string",
         "phone": "string",
         "subject": "string",
         "message": "string"
       }
       ```
     - Backend delivers notification to shop administrator via FluentEmail / SMTP.
2. **Contact Form UI (`src/components/contact/ContactForm.jsx`):**
   - Inputs: Full Name, Email, Phone Number, Subject (dropdown or text), Message textarea.
   - Form state management: values, errors, isSubmitting, isSubmitted.
   - Validation: Required fields, valid email format, minimum message length (10 chars).
   - Rate-Limit Feedback:
     - The backend applies `[EnableRateLimiting("ContactFormPolicy")]` (max 3 messages per 10 minutes).
     - When receiving HTTP 429, catch and display a polite, informative toast/banner:
       "You have submitted multiple messages recently. Please wait a few minutes or reach out directly via WhatsApp for urgent assistance."
   - Retain adjacent Contact Info column: Showroom address, phone number, opening hours, Google Maps directions button, and WhatsApp fast-track button.

---

## 3. Relevant Files & Paths
- `src/api/email.js`
- `src/pages/Contact.jsx`
- `src/components/contact/ContactForm.jsx`
- `src/i18n/locales/{ar,en}.js`

---

## 4. Expected Outcome & Acceptance Criteria
- [ ] Customers can send inquiries directly from the website without leaving the page.
- [ ] Submitting the form delivers an email via the backend FluentEmail service.
- [ ] Rate-limit responses (HTTP 429) are handled gracefully without breaking UI flow.
- [ ] Form displays clear field errors and disables submit button while transmitting.

---

## 5. Verification Requirements
- Submit a valid message through the form and verify a 200 response from `/api/Email/contact`.
- Trigger rate limiting with 4 consecutive submissions and confirm cooldown message appears.
