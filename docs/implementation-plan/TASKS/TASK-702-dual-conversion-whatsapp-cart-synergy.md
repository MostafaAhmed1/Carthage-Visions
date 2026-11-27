# TASK-702: Dual Conversion Integration (Cart Pre-fill & Dynamic WhatsApp Inquiries)

**Task ID:** `TASK-702`  
**Phase:** Phase 7: Engagement, Contact Form & Dual-Conversion Experience  
**Priority:** High  
**Estimated Complexity:** Medium  
**Dependencies:** `TASK-402`, `TASK-303`  

---

## 1. Objective
Harmonize the high-converting WhatsApp consultation channel with self-service e-commerce purchasing by dynamically pre-filling WhatsApp inquiry messages with exact product models, SKU specifications, and cart breakdowns, ensuring zero loss of existing lead generation while providing modern online ordering.

---

## 2. Description & Required Work

1. **Dynamic WhatsApp Message Builder (`src/lib/whatsapp.js`):**
   - Enhance `buildWhatsAppLink` to support multi-context payloads:
     - **Product Inquiry:** Product title, price, URL, and category.
     - **Cart Review Inquiry:** When a customer has items in cart and wants custom installation advice, generate a message summarizing their chosen cameras/recorders:
       ```
       مرحباً قرطاج فيجن، أرغب باستشارة فنية حول محتويات سلتي:
       • كاميرا قبّة داخلية 4 ميجابكسل (عدد 4)
       • جهاز تسجيل NVR 8 قنوات (عدد 1)
       الإجمالي التقريبي: 220 ر.ع.
       هل هذه التشكيلة مناسبة لفيلا من طابقين؟
       ```
2. **UI Touchpoints for WhatsApp Synergy:**
   - **Product Detail Page:** Secondary button "Discuss this model with an Engineer on WhatsApp" placed alongside "Add to Cart".
   - **Cart Drawer & Cart Page:** Subtle consultation banner: "Need professional installation for these items? Inquire on WhatsApp for installation quotes."
   - **Empty States:** When search or filter returns no results, the empty state displays "Can't find a specific camera or accessory? Chat with our team on WhatsApp".
   - **Floating WhatsApp Button (`src/components/cta/FloatingWhatsApp.jsx`):**
     - Retain floating WhatsApp widget across all pages.
     - Intelligently pass current route context so conversations start with relevant context.

---

## 3. Relevant Files & Paths
- `src/lib/whatsapp.js`
- `src/components/cta/WhatsAppButton.jsx`
- `src/components/cta/FloatingWhatsApp.jsx`
- `src/components/cart/CartDrawer.jsx`
- `src/pages/ProductDetail.jsx`
- `src/i18n/locales/{ar,en}.js`

---

## 4. Expected Outcome & Acceptance Criteria
- [ ] WhatsApp CTAs remain prominent and context-aware without encroaching on primary e-commerce purchase flows.
- [ ] Customers can initiate WhatsApp chats with their current cart contents pre-formatted in one tap.
- [ ] Technical installations and high-ticket inquiries can be seamlessly escalated to WhatsApp specialists.
- [ ] Bilingual support: WhatsApp messages are generated in Arabic or English according to active user language.

---

## 5. Verification Requirements
- Add 2 items to the cart, click the WhatsApp cart inquiry button, and verify the opened WhatsApp link contains formatted product names and quantities.
- Test language switching and confirm Arabic and English templates render properly.
