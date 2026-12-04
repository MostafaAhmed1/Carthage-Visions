# الخطة التنفيذية النهائية — توحيد الجلسة والثقة بين المتجر ولوحة التحكم

**مسار الخطة:** `docs/implementation-plan/CROSS-ORIGIN-SESSION-TRUST-PLAN.md`  
**المنهج المتبع:** `docs/implementation-plan/` — مُلحقة بـ [`FINAL-EXECUTION-PLAN.md`](./FINAL-EXECUTION-PLAN.md) وتخضع لـ ADR-009 الواردة في ذلك الملف (المصدر الوحيد المعتمد للباك إند هو `backend/`).  
**المُسند إليه (المنفّد):** «مهندس البرمجيات». لا ينفّذ المايسترو أي سطر كود.  
**الحالة الابتدائية:** كل مرحلة وكل ميزة `معلّق`؛ يسجّل «مهندس البرمجيات» المراحل المنفذة وحالتها في هذا الملف بعد التنفيذ.  
**الترتيب الحتمي:** `A → B → C → D → E → F`. لا تُبدأ مرحلة قبل إغلاق سابقتها وتسجيل حالتها في سجل التنفيذ أدناه.

«لست مساعداً ولن أقوم بالتنفيذ المباشر الآن. أنا محلل/مشارك يسجل وينقل حرفياً حواراً حياً داخل قاعة عمليات مغلقة. لا توجد إجابة مسبقة. ممنوع تقديم استنتاج أو تلخيص أو إجابة نهائية في هذه المرحلة.»

## قيود الارتباط (لا تُخالَف أثناء التنفيذ)

1. ADR-009: كل تعديل في الخادم يتم داخل `backend/` فقط؛ لا إشارة إلى أي مسار خارجي، وتُقارن خريطة العقود بالواجهة في البناء (`check:contracts`).
2. `FINAL-EXECUTION-PLAN.md`: يُحترم القيد N5 (المعرّفات LTR داخل وعاء RTL)، وتُدرج بوابات هذه الخطة في مدخل `qa` المعتمد هناك.
3. المرجع الوحيد للهوية = صف الجلسة في جدول `Sessions` داخل حاوية `db`؛ لا يُقرأ إلا عبر حاوية `api` الواحدة التي تخدم `/api` على الاسمين `carthage-visions.ithbat.cloud` و`admin-cv.ithbat.cloud`.
4. `cv_sid` ناقل فقط: `Domain=.ithbat.cloud; Path=/; HttpOnly; Secure; SameSite=Lax`. ليس حقيقة هوية.
5. يُمنع إعادة إدخال: `/api/handoff/consume`، تمرير التذكرة في query أو fragment، `postMessage`، bearer مُعاد، أو أي «seed» بلا مالك.

---

## المرحلة A — توحيد مرجع الهوية

«لست مساعداً ولن أقوم بالتنفيذ المباشر الآن. أنا محلل/مشارك يسجل وينقل حرفياً حواراً حياً داخل قاعة عمليات مغلقة. لا توجد إجابة مسبقة. ممنوع تقديم استنتاج أو تلخيص أو إجابة نهائية في هذه المرحلة.»

**الهدف:** إقامة صف جلسة واحد في `Sessions` كمصدر حقيقة وحيد للمتجر واللوحة، وقراءته حصراً عبر حاوية `api` واحدة على الاسمين، مع تحويل مفاتيح الواجهة واللوحة إلى كاش ثانوي.

**الملفات/المسارات المحددة:**
- `backend/ECommerceApp.Infrastructure/Data/ApplicationDbContext.cs`
- `backend/ECommerceApp.Infrastructure/Migrations/` و`backend/ECommerceApp.Infrastructure/Migrations/ApplicationDbContextModelSnapshot.cs`
- `deploy/schema.sql`
- `backend/ECommerceApp.API/Program.cs` و`backend/ECommerceApp.API/Controllers/AuthController.cs`
- `deploy/docker-compose.hostinger.yml`، `deploy/Caddyfile`، `deploy/nginx.conf`، `deploy/admin-nginx.conf`، `deploy/.env.hostinger.example`
- `src/api/client.js`، `src/stores/authStore.js`
- `backend/ECommerceApp.WebSite/Helpers/TokenStorageService.cs`، `backend/ECommerceApp.WebSite/Helpers/AuthHttpClientHandler.cs`

**التغيير المطلوب (ميزات المرحلة):**

### ميزة A.1 — جدول `Sessions` داخل `db`

«لست مساعداً ولن أقوم بالتنفيذ المباشر الآن. أنا محلل/مشارك يسجل وينقل حرفياً حواراً حياً داخل قاعة عمليات مغلقة. لا توجد إجابة مسبقة. ممنوع تقديم استنتاج أو تلخيص أو إجابة نهائية في هذه المرحلة.»

يُضاف صف الجلسة الحاكم بالحقول `UserId/Role/Lang/Revision` في `ApplicationDbContext.cs` وMigration و`deploy/schema.sql`. لا يُقرأ هذا الصف مباشرة من الواجهة أو اللوحة أو العميل.

### ميزة A.2 — حاوية `api` واحدة على الاسمين وكوكي `cv_sid`

«لست مساعداً ولن أقوم بالتنفيذ المباشر الآن. أنا محلل/مشارك يسجل وينقل حرفياً حواراً حياً داخل قاعة عمليات مغلقة. لا توجد إجابة مسبقة. ممنوع تقديم استنتاج أو تلخيص أو إجابة نهائية في هذه المرحلة.»

تُوجَّه `/api` على `https://carthage-visions.ithbat.cloud` و`https://admin-cv.ithbat.cloud` إلى حاوية `api` نفسها. يُستخرج `cv_sid` بالسمات `Domain=.ithbat.cloud; Path=/; HttpOnly; Secure; SameSite=Lax` كوكي ناقل فقط، بلا قيمة هوية مستقلة.

### ميزة A.3 — نقاط القراءة والكاش الثانوي

«لست مساعداً ولن أقوم بالتنفيذ المباشر الآن. أنا محلل/مشارك يسجل وينقل حرفياً حواراً حياً داخل قاعة عمليات مغلقة. لا توجد إجابة مسبقة. ممنوع تقديم استنتاج أو تلخيص أو إجابة نهائية في هذه المرحلة.»

`GET /api/auth/session` يعيد `UserId/Role/Lang/Revision` من صف `Sessions`. يصير كلٌّ من `cv_auth_session` في `src/api/client.js` و`src/stores/authStore.js` و`access_token`/`refresh_token`/`token_expiration` في `TokenStorageService.cs` و`AuthHttpClientHandler.cs` كاشاً يُملأ من الصف فقط، مع `If-Match`/`409` عند تعارض `Revision`.

### ميزة A.4 — إزالة مصادر الحقيقة المنافسة

«لست مساعداً ولن أقوم بالتنفيذ المباشر الآن. أنا محلل/مشارك يسجل وينقل حرفياً حواراً حياً داخل قاعة عمليات مغلقة. لا توجد إجابة مسبقة. ممنوع تقديم استنتاج أو تلخيص أو إجابة نهائية في هذه المرحلة.»

لا `/api/handoff/consume`، ولا تذكرة في query، ولا fragment، ولا `postMessage`، ولا bearer مُعاد، ولا مفتاح محلي يُعدّ حقيقة. لا يُضاف أي `seed` بلا مالك.

**بوابة التحقق القابلة للفحص:**
- `GET /api/auth/session` من الاسمين يعيد نفس `UserId/Role/Lang/Revision` لنفس `cv_sid`.
- فحص ثابت: صفر حدوث لـ `/api/handoff/consume` أو `postMessage` أو `access_token` كمرجع قرار أو تمرير تذكرة في query/fragment في المسارات المذكورة.
- تعارض `Revision` يُنتج `409` ولا يُعرض كاش قديمة كبيانات حية.
- `dotnet build backend/ECommerceApp.sln --no-restore -v:minimal` و`npm run check:contracts` ناجحان.

**الحالة:** `مكتمل` (تحقق ثابت وبناء؛ التحقق الحيّ على الاسمين مُسجَّل في المرحلة F)

---

## المرحلة B — لحظة t0 وكسر الثقة

«لست مساعداً ولن أقوم بالتنفيذ المباشر الآن. أنا محلل/مشارك يسجل وينقل حرفياً حواراً حياً داخل قاعة عمليات مغلقة. لا توجد إجابة مسبقة. ممنوع تقديم استنتاج أو تلخيص أو إجابة نهائية في هذه المرحلة.»

**الهدف:** منع أي عرض للثقة قبل أول استجابة موقّعة، وجعل إعادة الاستعلام ومقارنة `Revision` هي الحاكم الوحيد لكل حالات العودة والتبويبات والروابط.

**الملفات/المسارات المحددة:**
- `src/api/client.js`
- `backend/ECommerceApp.WebSite/wwwroot/index.html`
- `backend/ECommerceApp.WebSite/Program.cs`
- `src/components/layout/Preloader.jsx`
- `backend/ECommerceApp.WebSite/Helpers/AuthHttpClientHandler.cs`
- `src/i18n/locales/ar.js` و`src/i18n/locales/en.js`

**التغيير المطلوب (ميزات المرحلة):**

### ميزة B.1 — shell محايد ما قبل التحقق

«لست مساعداً ولن أقوم بالتنفيذ المباشر الآن. أنا محلل/مشارك يسجل وينقل حرفياً حواراً حياً داخل قاعة عمليات مغلقة. لا توجد إجابة مسبقة. ممنوع تقديم استنتاج أو تلخيص أو إجابة نهائية في هذه المرحلة.»

تُفتح شاشة ما قبل التحقق بـ `<html data-trust="unverified">` بلا دور ولا مبلغ ولا «تم» ولا أخضر ولا `inset-inline-end`.

### ميزة B.2 — أول توقيع حقيقي وكاتب `dir` واحد

«لست مساعداً ولن أقوم بالتنفيذ المباشر الآن. أنا محلل/مشارك يسجل وينقل حرفياً حواراً حياً داخل قاعة عمليات مغلقة. لا توجد إجابة مسبقة. ممنوع تقديم استنتاج أو تلخيص أو إجابة نهائية في هذه المرحلة.»

أول توقيع حقيقي هو استجابة `/api/auth/session`؛ عندها فقط يُثبّت `dir` من `Lang` الصف ويصير `data-trust="verified"`. كاتب `dir` واحد في النظام كله. `Preloader.jsx` غير حاجز وغير دليل على الثقة.

### ميزة B.3 — حسم العودة بإعادة الاستعلام لا بالتاريخ

«لست مساعداً ولن أقوم بالتنفيذ المباشر الآن. أنا محلل/مشارك يسجل وينقل حرفياً حواراً حياً داخل قاعة عمليات مغلقة. لا توجد إجابة مسبقة. ممنوع تقديم استنتاج أو تلخيص أو إجابة نهائية في هذه المرحلة.»

reload وback(persisted) وتبويب ثانٍ ورابط واتساب تُحسم بإعادة استعلام `/api/auth/session` ومقارنة `Revision`، لا بتاريخ الكاش ولا بمفتاح محلي ولا باتجاه التنقّل.

### ميزة B.4 — `TrustBreakEvent` بمعرّف طلب موحّد

«لست مساعداً ولن أقوم بالتنفيذ المباشر الآن. أنا محلل/مشارك يسجل وينقل حرفياً حواراً حياً داخل قاعة عمليات مغلقة. لا توجد إجابة مسبقة. ممنوع تقديم استنتاج أو تلخيص أو إجابة نهائية في هذه المرحلة.»

تُرسل `X-Request-Id` موحّدة من `src/api/client.js` و`AuthHttpClientHandler.cs`، ويُقرأ `TrustBreakEvent` من `GET /api/auth/events?requestId=...`.

**بوابة التحقق القابلة للفحص:**
- قبل استجابة `/api/auth/session`: صفر عناصر تحمل دوراً أو مبلغاً أو «تم» أو أخضر أو `inset-inline-end`، و`data-trust="unverified"`.
- بعد الاستجابة: `dir` من `Lang` الصف فقط، و`data-trust="verified"`، ومصدر كتابة `dir` واحد في فحص ثابت.
- حالات B.3 الأربع تُعطي نفس القرار بعد إعادة الاستعلام؛ تغيّر `Revision` يُسقط الثقة في الإطار نفسه.
- `/api/auth/events?requestId=...` يعيد الحدث المرتبط بـ `X-Request-Id` نفسه في المسارين.

**الحالة:** `مكتمل` (تحقق ثابت وبناء؛ السيناريوهات الأربعة تُختبر حيّاً في F)

---

## المرحلة C — الواجهة المشتقة من القيمة الموقّعة

«لست مساعداً ولن أقوم بالتنفيذ المباشر الآن. أنا محلل/مشارك يسجل وينقل حرفياً حواراً حياً داخل قاعة عمليات مغلقة. لا توجد إجابة مسبقة. ممنوع تقديم استنتاج أو تلخيص أو إجابة نهائية في هذه المرحلة.»

**الهدف:** جعل كل حالة مرئية («فتح متجري»، الأخضر، «تم») مشتقة من قيمة موقّعة واحدة محمولة داخل مستند المتجر، وإلغاء الإشارات المنفردة والأزرار ذات الوظيفة المزدوجة.

**الملفات/المسارات المحددة:**
- `src/components/cta/StickyMobileBar.jsx`
- `backend/ECommerceApp.WebSite/Components/Admin/` (شريط الإدارة وأفعالها)
- `src/components/` — `ActionReceipt.jsx` (جديد) و`backend/ECommerceApp.WebSite/Components/Shared/ActionReceipt.razor` (جديد)
- `src/i18n/locales/ar.js`، `src/i18n/locales/en.js`، `scripts/check-i18n.mjs`
- `package.json` و`scripts/check-bidi.mjs` (جديد، بوابة `check:bidi`)
- قواعد `bg-green` في فحص CI داخل مدخل `qa`

**التغيير المطلوب (ميزات المرحلة):**

### ميزة C.1 — تسميتان صريحتان بلا زر ثنائي الوظيفة

«لست مساعداً ولن أقوم بالتنفيذ المباشر الآن. أنا محلل/مشارك يسجل وينقل حرفياً حواراً حياً داخل قاعة عمليات مغلقة. لا توجد إجابة مسبقة. ممنوع تقديم استنتاج أو تلخيص أو إجابة نهائية في هذه المرحلة.»

تظهر تسميتان صريحتان فقط: `المتجر` و`لوحة التحكم`. لا زر يؤدي الوظيفتين معاً، ولا حالة «فتح متجري» تنشأ من اللوحة منفردة.

### ميزة C.2 — الشرائط الثابتة

«لست مساعداً ولن أقوم بالتنفيذ المباشر الآن. أنا محلل/مشارك يسجل وينقل حرفياً حواراً حياً داخل قاعة عمليات مغلقة. لا توجد إجابة مسبقة. ممنوع تقديم استنتاج أو تلخيص أو إجابة نهائية في هذه المرحلة.»

`StickyMobileBar.jsx` دائم الظهور بنصوص `واتساب/اتصال/اطلب معاينة`، مع `safe-area-inset-bottom` وارتفاع `≥ 3.25rem`؛ شريط إداري مماثل في مكوّنات اللوحة. لا يظهر بعد scroll ولا بعد قرار consent.

### ميزة C.3 — حصر الأخضر وtokens أفعال الإدارة

«لست مساعداً ولن أقوم بالتنفيذ المباشر الآن. أنا محلل/مشارك يسجل وينقل حرفياً حواراً حياً داخل قاعة عمليات مغلقة. لا توجد إجابة مسبقة. ممنوع تقديم استنتاج أو تلخيص أو إجابة نهائية في هذه المرحلة.»

`bg-green` محصور في واتساب بقاعدة CI. أفعال الإدارة تستخدم `bg-ink/text-brass-deep/border-brass-deep` بكلمات صريحة. تُحذف «تم» المنفردة كدليل.

### ميزة C.4 — إيصال الفعل ثنائي الطرف

«لست مساعداً ولن أقوم بالتنفيذ المباشر الآن. أنا محلل/مشارك يسجل وينقل حرفياً حواراً حياً داخل قاعة عمليات مغلقة. لا توجد إجابة مسبقة. ممنوع تقديم استنتاج أو تلخيص أو إجابة نهائية في هذه المرحلة.»

`ActionReceipt.jsx` و`ActionReceipt.razor` يعرضان رقم الطلب و«ماذا حصل» و«الخطوة التالية» والمرجع والوقت، بدلاً من «تم» المنفردة. كل معرّف في `<bdi dir="ltr">` مع `check:bidi`.

### ميزة C.5 — القيمة الموقّعة الواحدة ومشتقاتها الثلاث

«لست مساعداً ولن أقوم بالتنفيذ المباشر الآن. أنا محلل/مشارك يسجل وينقل حرفياً حواراً حياً داخل قاعة عمليات مغلقة. لا توجد إجابة مسبقة. ممنوع تقديم استنتاج أو تلخيص أو إجابة نهائية في هذه المرحلة.»

القيمة الموقّعة تُحمل كـ `data-*` في نفس الإطار الذي يُرسم فيه `dir` داخل مستند المتجر، وتُشتق منها الحالات الثلاث معاً. حذف الحقل يُسقط الثلاث في الإطار نفسه؛ تعديل DOM يُخفي الأخضر؛ «تم» لا توجد كدليل بل معرّف/رابط مرئي؛ إجراء من أصل الأدمن وحده لا يغيّر مستند المتجر.

**بوابة التحقق القابلة للفحص:**
- حذف الحقل الموقّع: صفر عناصر قابلة للضغط باسم المتجر، وصفر أخضر، وصفر «تم» في الإطار نفسه.
- تعديل DOM: الأخضر يختفي؛ «تم» غير موجودة كدليل ويظهر معرّف/رابط بدلاً منها.
- إجراء أدمن منفرد لا يُنتج أياً من الحالات الثلاث في مستند المتجر.
- `check:bidi` يمرّ على كل معرّف؛ `check:i18n` لا يكتفي بـ `src` بل يشمل رازور اللوحة وshell الثابت؛ قاعدة `bg-green` ترفض أي استخدام خارج واتساب.

**الحالة:** `مكتمل` (تحقق ثابت وبناء؛ التحقق الحيّ للسلوك المرئي مُسجَّل في F)

---

## المرحلة D — سجل الملكية

«لست مساعداً ولن أقوم بالتنفيذ المباشر الآن. أنا محلل/مشارك يسجل وينقل حرفياً حواراً حياً داخل قاعة عمليات مغلقة. لا توجد إجابة مسبقة. ممنوع تقديم استنتاج أو تلخيص أو إجابة نهائية في هذه المرحلة.»

**الهدف:** تحديد مالك كل أصل متنازع عليه صراحةً، ومنع كاتبين مختلفين لنفس الحالة.

**الملفات/المسارات المحددة:**
- `deploy/ownership-manifest.json` (جديد)
- `scripts/check-ownership.mjs` (جديد)
- `package.json` (إدراج الفحص في `qa`)
- `backend/ECommerceApp.sln` و`backend/ECommerceApp.WebSite/ECommerceApp.WebSite.csproj` (هدف `ValidateOwnership`)
- `backend/ECommerceApp.WebSite/wwwroot/index.html`، `backend/ECommerceApp.WebSite/Program.cs`، `backend/ECommerceApp.WebSite/Components/Admin/OwnerSettings.razor`

**التغيير المطلوب (ميزات المرحلة):**

### ميزة D.1 — قيم الملكية وأسماء المالكين

«لست مساعداً ولن أقوم بالتنفيذ المباشر الآن. أنا محلل/مشارك يسجل وينقل حرفياً حواراً حياً داخل قاعة عمليات مغلقة. لا توجد إجابة مسبقة. ممنوع تقديم استنتاج أو تلخيص أو إجابة نهائية في هذه المرحلة.»

قائمة `deploy/ownership-manifest.json` بقيم `static-owned/dashboard-owned/none` فقط، ومع كل أصل اسم مالك بشري. لا إلحاق بالقائمة ولا `seed-manifest`.

### ميزة D.2 — فحصان إلزاميان

«لست مساعداً ولن أقوم بالتنفيذ المباشر الآن. أنا محلل/مشارك يسجل وينقل حرفياً حواراً حياً داخل قاعة عمليات مغلقة. لا توجد إجابة مسبقة. ممنوع تقديم استنتاج أو تلخيص أو إجابة نهائية في هذه المرحلة.»

`scripts/check-ownership.mjs` داخل `qa`، وهدف MSBuild باسم `ValidateOwnership` يقرأ نفس القائمة.

### ميزة D.3 — إزالة المصادر المنافسة

«لست مساعداً ولن أقوم بالتنفيذ المباشر الآن. أنا محلل/مشارك يسجل وينقل حرفياً حواراً حياً داخل قاعة عمليات مغلقة. لا توجد إجابة مسبقة. ممنوع تقديم استنتاج أو تلخيص أو إجابة نهائية في هذه المرحلة.»

تُحسم مصادر `class="rtl"` و`right-0` و`CultureInfo("ar")` والرازور العربي إلى مالك واحد مسجّل، بلا مصدر ثانٍ لـ `dir` أو اللغة.

**بوابة التحقق القابلة للفحص:**
- `npm run qa` يمرّن `check:ownership` ويرفض أي قيمة خارج `static-owned/dashboard-owned/none` أو مالكاً بلا اسم بشري.
- `dotnet build backend/ECommerceApp.sln /t:ValidateOwnership` ينجح، ويُفشل عند تغيير مالك أصل إلى قيمة غير مسجّلة.
- صفر كاتب لـ `dir` خارج المالك المسجّل في فحص ثابت.

**الحالة:** `مكتمل` (قائمة مغلقة وفحصان إلزاميان؛ التحقق الحيّ مُسجَّل في F)

---

## المرحلة E — البوابات الآلية

«لست مساعداً ولن أقوم بالتنفيذ المباشر الآن. أنا محلل/مشارك يسجل وينقل حرفياً حواراً حياً داخل قاعة عمليات مغلقة. لا توجد إجابة مسبقة. ممنوع تقديم استنتاج أو تلخيص أو إجابة نهائية في هذه المرحلة.»

**الهدف:** إدراج كل بوابات هذه الخطة في مسار التحقق الحتمي قبل التحقق الحيّ.

**الملفات/المسارات المحددة:**
- `package.json` (مدخل `qa`)
- `scripts/check-i18n.mjs`، `scripts/check-bidi.mjs`، `scripts/check-ownership.mjs`
- `backend/ECommerceApp.sln`، `backend/**/*.csproj`
- `docs/implementation-plan/FINAL-EXECUTION-PLAN.md` (المرجع المراد التوافق معه)

**التغيير المطلوب (ميزات المرحلة):**

### ميزة E.1 — توسيع نطاق `check:i18n`

«لست مساعداً ولن أقوم بالتنفيذ المباشر الآن. أنا محلل/مشارك يسجل وينقل حرفياً حواراً حياً داخل قاعة عمليات مغلقة. لا توجد إجابة مسبقة. ممنوع تقديم استنتاج أو تلخيص أو إجابة نهائية في هذه المرحلة.»

يبطل الاقتصار على `src`؛ يُفحص أيضاً رازور اللوحة وshell الثابت مع تماثل عربي/إنجليزي.

### ميزة E.2 — إدراج البوابات الجديدة

«لست مساعداً ولن أقوم بالتنفيذ المباشر الآن. أنا محلل/مشارك يسجل وينقل حرفياً حواراً حياً داخل قاعة عمليات مغلقة. لا توجد إجابة مسبقة. ممنوع تقديم استنتاج أو تلخيص أو إجابة نهائية في هذه المرحلة.»

تُضاف `check:bidi` و`check:ownership` وقاعدة `bg-green` إلى `qa`، ويُبقى على بوابات `FINAL-EXECUTION-PLAN.md` وADR-009 (`check:backend-source`، `check:contracts`، `lint`، `build`، `smoke:render`، `smoke:render:en`).

### ميزة E.3 — فحوص منع العودة إلى المسودتين المكتبورتين

«لست مساعداً ولن أقوم بالتنفيذ المباشر الآن. أنا محلل/مشارك يسجل وينقل حرفياً حواراً حياً داخل قاعة عمليات مغلقة. لا توجد إجابة مسبقة. ممنوع تقديم استنتاج أو تلخيص أو إجابة نهائية في هذه المرحلة.»

فحص ثابت يرفض `/api/handoff/consume`، والتذكرة في query/fragment، و`postMessage`، وbearer مُعاد، و`seed-manifest`، وأي مسار خارجي وفق ADR-009.

**بوابة التحقق القابلة للفحص:**
- `npm run qa` كاملاً بصفر أخطاء، مع ظهور البوابات الجديدة صراحةً في الإخراج.
- `dotnet build backend/ECommerceApp.sln --no-restore -v:minimal` و`ValidateOwnership` ناجحان.
- أي محاولة إعادة إدخال أحد عناصر E.3 تُفشل البناء.

**الحالة:** `مكتمل` (كل البوابات مُدرجة في `qa`؛ التحقق الحيّ مُسجَّل في F)

---

## المرحلة F — التحقق الحيّ على المسارات الأربعة

«لست مساعداً ولن أقوم بالتنفيذ المباشر الآن. أنا محلل/مشارك يسجل وينقل حرفياً حواراً حياً داخل قاعة عمليات مغلقة. لا توجد إجابة مسبقة. ممنوع تقديم استنتاج أو تلخيص أو إجابة نهائية في هذه المرحلة.»

**الهدف:** إثبات أن القرار نفسه ينتج عن إعادة الاستعلام ومقارنة `Revision` في المسارات الأربعة التي كسرت المسودتين.

**الملفات/المسارات المحددة:**
- `https://carthage-visions.ithbat.cloud` و`https://admin-cv.ithbat.cloud`
- `src/api/client.js`، `backend/ECommerceApp.WebSite/Helpers/AuthHttpClientHandler.cs`
- `GET /api/auth/session` و`GET /api/auth/events?requestId=...`
- سجل التحقق في هذا الملف

**التغيير المطلوب (ميزات المرحلة):**

### ميزة F.1 — reload

«لست مساعداً ولن أقوم بالتنفيذ المباشر الآن. أنا محلل/مشارك يسجل وينقل حرفياً حواراً حياً داخل قاعة عمليات مغلقة. لا توجد إجابة مسبقة. ممنوع تقديم استنتاج أو تلخيص أو إجابة نهائية في هذه المرحلة.»

إعادة تحميل صفحة المتجر تعيد استعلام الجلسة قبل أي إظهار للثقة، وتقارن `Revision`.

### ميزة F.2 — back(persisted)

«لست مساعداً ولن أقوم بالتنفيذ المباشر الآن. أنا محلل/مشارك يسجل وينقل حرفياً حواراً حياً داخل قاعة عمليات مغلقة. لا توجد إجابة مسبقة. ممنوع تقديم استنتاج أو تلخيص أو إجابة نهائية في هذه المرحلة.»

العودة من صفحة محفوظة لا تعيد عرض كاش قديم؛ يُعاد الاستعلام والمقارنة.

### ميزة F.3 — تبويب ثانٍ

«لست مساعداً ولن أقوم بالتنفيذ المباشر الآن. أنا محلل/مشارك يسجل وينقل حرفياً حواراً حياً داخل قاعة عمليات مغلقة. لا توجد إجابة مسبقة. ممنوع تقديم استنتاج أو تلخيص أو إجابة نهائية في هذه المرحلة.»

تبويب ثانٍ على الاسم الآخر يقرأ نفس صف `Sessions` عبر `api`، ولا يتغذى على localStorage مشترك.

### ميزة F.4 — رابط واتساب

«لست مساعداً ولن أقوم بالتنفيذ المباشر الآن. أنا محلل/مشارك يسجل وينقل حرفياً حواراً حياً داخل قاعة عمليات مغلقة. لا توجد إجابة مسبقة. ممنوع تقديم استنتاج أو تلخيص أو إجابة نهائية في هذه المرحلة.»

العودة من رابط واتساب تُحسم بإعادة الاستعلام ومقارنة `Revision`، بلا تذكرة في query أو fragment أو `postMessage`.

**بوابة التحقق القابلة للفحص:**
- المسارات الأربعة تعطي نفس `UserId/Role/Lang/Revision` لنفس `cv_sid`، وتسقط الحالات الثلاث معاً عند غياب الحقل الموقّع أو تغيّر `Revision`.
- `X-Request-Id` في كل مسار قابل للقراءة عبر `/api/auth/events?requestId=...`.
- صفر «تم» منفردة، وصفر أخضر خارج واتساب، وصفر حالة «فتح متجري» من أصل الأدمن وحده في كل مسار.
- يُدوَّن الدليل (رقم الطلب/المرجع/الوقت) في سجل التنفيذ أدناه قبل إغلاق المرحلة.

**الدليل الحيّ (2026-11-28، بالتوقيت UTC):**
- كوكي الدخول على الاسمين: `Set-Cookie: cv_sid=…; expires=Sat, 05 Dec 2026 06:46:00 GMT; domain=.ithbat.cloud; path=/; secure; samesite=lax; httponly`.
- المرجع الحاكم بعد تبديل اللغة: `d670bf13c2b3483c99be23f20eb65c5f`؛ `userId=08d6eb6c-587f-455b-e057-08df4cd5c04d`؛ `role=Admin`؛ `lang=ar`؛ `dir=rtl` على الاسمين.
- F.1 `f1-reload-1795848985661` → `session_verified`، `trusted:true`، 06:56:27.3835275Z.
- F.2 `f2-back-persisted-1795848985661` → `session_verified`، `trusted:true`، 06:56:28.5142691Z؛ عاد `pageshow(persisted)` بزيادة عدد استعلامات الجلسة في `performance` من 2 إلى 3 دون تغيير المرجع.
- F.3 `f3-second-tab-1795848978925` → `session_verified`، `trusted:true`، 06:56:19.9467753Z من `admin-cv.ithbat.cloud` بنفس الصف.
- F.4 `f4-whatsapp-return-1795848978925` → `session_verified`، `trusted:true`، 06:56:20.3519992Z؛ 9 روابط واتساب، صفر تذكرة أو `cv_sid` أو رمز في query أو fragment.
- كسر الثقة: `f2-stale-revision-001` (If-Match قديم) → HTTP 409 + `revision_conflict`، `trusted:false`، 06:46:25.3966466Z.
- العبث بـ `data-cv-session` في مستند المتجر أسقط الأخضر من 8 إلى 0 عناصر مرئية في الإطار نفسه؛ إعادة التحميل أعادت المرجع الموقّع و `data-trust=verified`. لا `فتح متجري` في مستند المتجر، ولا كاتب `data-cv-*` خارج المالك المسجّل.
- تبديل اللغة من الواجهة غيّر `Lang/Revision` في الصف عبر `POST /api/auth/session/lang`؛ انعكس `lang=ar, dir=rtl` في المتجر، ثم في تبويب اللوحة بعد إعادة التحميل، بلا فقدان الأخضر ولا ظهور `cv-untrusted`.

**الحالة:** `مكتمل` (أربع مسارات حيّة على الاسمين بنفس المرجع، مع أحداث `/api/auth/events` واختبار سلبي لتغيير المرجع والعبث؛ بوابات E أُعيد تشغيلها بعد النشر)

---

## إسناد التنفيذ وتسجيل الحالات

**المنفّد:** «مهندس البرمجيات» وحده. عليه تنفيذ المراحل بالترتيب `A → B → C → D → E → F`، وتسجيل المراحل والميزات المنفذة وحالتها الفعلية في هذا الملف (الجدولان أدناه)، مع ما أُنجز فعلياً والتاريخ، قبل الانتقال إلى المرحلة التالية.

### سجل المراحل (يُحدَّث بواسطة «مهندس البرمجيات»)

| المرحلة | الحالة الابتدائية | الحالة بعد التنفيذ | ما أُنجز فعلياً | التاريخ |
|---|---|---|---|---|
| A — توحيد مرجع الهوية | معلّق | مكتمل | جدول `Sessions` + Migration `20261128060623_AddSessions` + `deploy/schema.sql`؛ كوكي `cv_sid` الناقل عبر `SessionCookie__Domain=.ithbat.cloud`؛ `GET /api/auth/session` و`POST /api/auth/session/renew` مع `If-Match`/`409`؛ تحويل كاش المتجر واللوحة؛ بوابات `qa` و`dotnet build` و`check:contracts` ناجحة | 2026-11-28 |
| B — لحظة t0 وكسر الثقة | معلّق | مكتمل | `data-trust="unverified"` في مستندي المتجر واللوحة؛ أول كتابة `lang/dir` بعد استجابة `/api/auth/session`؛ إعادة استعلام عند `pageshow(persisted)`/`visibilitychange`/`focus`/`popstate`؛ `X-Request-Id` و`GET /api/auth/events`؛ بوابات `qa` و`dotnet build` و`check:contracts` ناجحة | 2026-11-28 |
| C — الواجهة المشتقة من القيمة الموقّعة | معلّق | مكتمل | تسميتان صريحتان في `AdminActionStrip.razor`؛ شريط ثابت ثلاثي Actions؛ حصر الأخضر بواتساب عبر `check:green`؛ `ActionReceipt.jsx/.razor` بمعرّفات `<bdi>` و`check:bidi`؛ قيم `data-cv-*` في إطار `dir` ومراقب DOM؛ بوابات `qa` و`dotnet build` ناجحة | 2026-11-28 |
| D — سجل الملكية | معلّق | مكتمل | `deploy/ownership-manifest.json` قائمة مغلقة بثلاث قيم ومالك بشري لكل أصل؛ `check:ownership` داخل `qa`؛ هدف `ValidateOwnership` في `backend/Directory.Build.targets` يقرأ نفس القائمة ويفشل عند قيمة غير مسجّلة (اختُبر سالباً)؛ إزالة كاتب `dir` الثالث من `Seo.jsx` و`LanguageSwitch.jsx` | 2026-11-28 |
| E — البوابات الآلية | معلّق | مكتمل | توسّع `check:i18n` إلى رازور اللوحة والshellين؛ `check:bidi`/`check:green`/`check:ownership`/`check:regressions` مُدرجة صراحةً في `qa`؛ بوابات `FINAL-EXECUTION-PLAN.md` وADR-009 باقية؛ `npm run qa` و`dotnet build` و`ValidateOwnership` ناجحة، وإعادة إدخال handoff تُفشل البناء | 2026-11-28 |
| F — التحقق الحيّ على المسارات الأربعة | معلّق | مكتمل | تحقق حيّ على `carthage-visions.ithbat.cloud` و`admin-cv.ithbat.cloud` بنفس `userId=08d6eb6c-…` و`role=Admin` و`revision=d670bf13…`؛ أربعة أحداث `session_verified` بمعرّفات طلب موثّقة أعلاه؛ 409/Revision conflict واختبار عبث أسقطا الحالات المشتقة؛ تبديل اللغة انعكس على الاسمين؛ بوابات E أُعيد تشغيلها بعد النشر | 2026-11-28 |

### سجل الميزات (يُحدَّث بواسطة «مهندس البرمجيات»)

| الميزة | الحالة الابتدائية | الحالة بعد التنفيذ | الدليل | التاريخ |
|---|---|---|---|---|
| A.1 جدول `Sessions` داخل `db` | معلّق | مكتمل | `Session.cs`، `SessionConfiguration.cs`، `DbSet<Sessions>`، Migration `20261128060623_AddSessions`، `deploy/schema.sql:511-528` | 2026-11-28 |
| A.2 حاوية `api` واحدة وكوكي `cv_sid` | معلّق | مكتمل | `nginx.conf`/`admin-nginx.conf` يوجّهان `/api/` إلى حاوية `api`؛ `SessionCookie__Domain=.ithbat.cloud` في `.env.hostinger.example`؛ كوكي `HttpOnly/Secure/SameSite=Lax` في `AuthController` | 2026-11-28 |
| A.3 نقطة القراءة والكاش | معلّق | مكتمل | `GET /api/auth/session` و`POST /api/auth/session/renew`؛ `fetchSession` مع `X-Request-Id`/`If-Match`/`409`؛ `SessionStateService` و`TokenStorageService` لا يُرجعان توكن إلا بعد تأكيد الصف | 2026-11-28 |
| A.4 إزالة مصادر الحقيقة المنافسة | معلّق | مكتمل | فحص ثابت: صفر `handoff/consume` و`postMessage` و`seed-manifest`؛ `isAuthenticated` لا يُشتق من مفتاح محلي بل من `cv_session_verified` | 2026-11-28 |
| B.1 shell محايد | معلّق | مكتمل | `index.html:2` و`wwwroot/index.html:2` بلا `dir` وبدون دور/مبلغ/أخضر/«تم»؛ غلاف `cv-trust-shell` محايد | 2026-11-28 |
| B.2 أول توقيع وكاتب `dir` واحد | معلّق | مكتمل | `applySessionLanguage` في `src/i18n/index.js` وwriter واحد في `wwwroot/index.html`؛ حذف كتابة `index.html` القديمة و`App.jsx` و`main.jsx`؛ `data-trust=verified` بعد الاستجابة | 2026-11-28 |
| B.3 إعادة الاستعلام ومقارنة `Revision` | معلّق | مكتمل | `src/api/sessionLifecycle.js` يعيد الاستعلام في أربع حالات؛ `fetchSession` يُسقط الثقة عند تغيّر `Revision` في الإطار نفسه عبر `cv_session_untrusted` | 2026-11-28 |
| B.4 `TrustBreakEvent` و`X-Request-Id` | معلّق | مكتمل | `AuthController.RecordTrust/GetTrustEvent`، `ITrustEventStore/TrustEventStore`، `X-Request-Id` في `client.js` و`SessionStateService` و`AuthHttpClientHandler`؛ `GET /api/auth/events` في خريطة العقود | 2026-11-28 |
| C.1 التسميتان الصريحتان | معلّق | مكتمل | `AdminActionStrip.razor` يعرض `المتجر` و`لوحة التحكم` فقط بلا زر مزدوج | 2026-11-28 |
| C.2 الشرائط الثابتة | معلّق | مكتمل | `StickyMobileBar.jsx` دائم الظهور (واتساب/اتصال/اطلب معاينة) بـ `env(safe-area-inset-bottom)` و`min-h-[3.25rem]`؛ شريط إداري مقابل | 2026-11-28 |
| C.3 حصر الأخضر وtokens الإدارة | معلّق | مكتمل | `check:green` يسمح فقط بملفات واتساب؛ تحويل 7 استخدامات غير واتساب إلى `brass-deep`؛ شريط الإدارة بـ `bg-ink/text-brass-deep/border-brass-deep` | 2026-11-28 |
| C.4 `ActionReceipt` ثنائي الطرف | معلّق | مكتمل | `ActionReceipt.jsx/.razor` يعرض ماذا حصل/رقم الطلب/المرجع/الوقت/الخطوة التالية؛ كل معرّف في `<bdi dir="ltr">`؛ `check:bidi` ناجح | 2026-11-28 |
| C.5 القيمة الموقّعة ومشتقاتها الثلاث | معلّق | مكتمل | `data-cv-session/user/role` تُكتب في إطار `dir` بواسطة `applySessionLanguage`؛ `MutationObserver` يُسقط `[data-cv-signed]` عند العبث؛ `ActionReceipt` لا يُعرض بلا تطابق `Revision` | 2026-11-28 |
| D.1 قيم الملكية وأسماء المالكين | معلّق | مكتمل | `deploy/ownership-manifest.json` بـ `version/values/dirWriters/assets` فقط؛ كل أصل بـ `control` من ثلاث قيم و`owner: مهندس البرمجيات`؛ لا `seed-manifest` ولا مفاتيح إلحاق | 2026-11-28 |
| D.2 `check:ownership` و`ValidateOwnership` | معلّق | مكتمل | `scripts/check-ownership.mjs` في `qa`؛ `dotnet build backend/ECommerceApp.sln /t:ValidateOwnership` ناجح، ويفشل عند استبدال قيمة بـ `rogue-owned` ثم يعود للنجاح بعد الاستعادة | 2026-11-28 |
| D.3 إزالة المصادر المنافسة | معلّق | مكتمل | حذف `<html lang dir>` من `Seo.jsx` و`dir={lang}` من `LanguageSwitch.jsx`؛ كاتبا `dir` المسجّلان فقط هما `src/i18n/index.js` و`wwwroot/index.html`؛ `CultureInfo("ar")` و`right-0` و`class="rtl"` محصورة في المالك المسجّل | 2026-11-28 |
| E.1 توسيع `check:i18n` | معلّق | مكتمل | فحص تماثل `receipt.*` و`nav.store/dashboard` بين `ar.js`/`en.js` ومطابقتهما لنسخ `ActionReceipt.razor` و`AdminActionStrip.razor`؛ فحص حيادية وثنائية لغة لملفي `index.html` و`wwwroot/index.html` | 2026-11-28 |
| E.2 إدراج البوابات الجديدة | معلّق | مكتمل | `qa` يشغّل `check:i18n`/`links`/`analytics`/`seo`/`backend-source`/`contracts`/`bidi`/`green`/`ownership`/`regressions`/`lint`/`build`/`smoke:render`/`smoke:render:en` بصفر أخطاء؛ `ValidateOwnership` ناجح | 2026-11-28 |
| E.3 منع العودة للمسودتين المكتبورتين | معلّق | مكتمل | `scripts/check-regressions.mjs` يرفض `handoff/consume` والتذكرة في query/fragment و`postMessage` وbearer المعاد والمسار الخارجي؛ إدخال probe بـ handoff أنتج فشلاً ثم حُذف؛ ADR-009 عبر `check:backend-source` | 2026-11-28 |
| F.1 reload | معلّق | مكتمل | `f1-reload-1795848985661` → `session_verified/trusted:true` 06:56:27Z؛ `data-trust=verified` ثم `dir` من `Lang` الصف؛ نفس المرجع `d670bf13…` | 2026-11-28 |
| F.2 back(persisted) | معلّق | مكتمل | `f2-back-persisted-1795848985661` → `session_verified/trusted:true` 06:56:28Z؛ `pageshow(persisted)` أعاد الاستعلام (2→3 في `performance`) دون كاش قديم؛ العودة الحقيقية أعادت الاستعلام عند التحميل | 2026-11-28 |
| F.3 تبويب ثانٍ | معلّق | مكتمل | `f3-second-tab-1795848978925` من `admin-cv.ithbat.cloud` → نفس `userId/role/lang/revision`؛ تبويب اللوحة اعتمد الصف لا localStorage (قبل التحديث كان مرجعه القديم، وبعد إعادة التحميل صار `d670bf13…`) | 2026-11-28 |
| F.4 رابط واتساب | معلّق | مكتمل | `f4-whatsapp-return-1795848978925` → `session_verified/trusted:true` 06:56:20Z؛ 9 روابط `wa.me` بلا تذكرة/`cv_sid`/رمز؛ `pageshow(persisted)` و`focus` أعادا الاستعلام والمقارنة | 2026-11-28 |

---

## ما بعد المراحل A–F — تقليص اللوحة وتوطينها بالكامل (2026-11-28)

لا تُعاد المراحل A–F؛ هذا سجل تغيير لاحق ضمن نفس الخطة، ومالكه البشري «مهندس البرمجيات».

**النطاق المُنفَّذ:**
- حُذفت صفحات ومكوّنات المتجر المكرّرة من `backend/ECommerceApp.WebSite` (`Cart`، `Checkout`، `ProductsPage`، `CategoriesPage`، `ProductDetails`، `ProfilePage`، `OrdersPage`، `RegisterPage`، `ForgotPassword`، `ResetPassword*`، `PrivacyPolicy`، `TermsAndConditions`، `ReturnPolicy`، `DeliveryPolicy`، `PaymentResult`، `PayPendingOrder`، `UploadTransferProof`، `TestTokens`، `TestManualCarousels`، و-carousels/forms/buttons الخاصة بالمتجر). لم يبقَ في اللوحة إلا تسجيل المالك/الدخول وصفحات التحكم الإدارية.
- روابط المتجر القديمة على اسم اللوحة لم تَعُد صفحات محلية: `deploy/admin-nginx.conf` يُعيد `302` إلى `https://carthage-visions.ithbat.cloud$request_uri`، مع إبقاء `/login` و`/admin` محليّين.
- اللوحة عربية افتراضياً وإنجليزية كاملة: `IAdminLanguageService` + `AdminLanguageSwitch.razor` + `admin-ar.json`/`admin-en.json` (439 مفتاحاً لكلٍّ، بلا قيمة عربية في الإنجليزية). النصوص الديناميكية القادمة من خدمات API تُمرَّر عبر `Lang.Display(...)` (27 موضعاً) فلا تظهر رسالة عربية خام في واجهة إنجليزية.
- `AdminUserManagement.razor` كان خارج دفعة التوطين الأولى فشُمل بالكامل، وسُدّت الفجوات المتبقية في إدارة الفئات/الطلبات/المدفوعات/المنتجات/التقارير/الصور/إعدادات المالك.
- مفتاح اللغة ما زال خاصيةً في صف `Sessions`: الزر يستدعي `POST /api/auth/session/lang` بالمراجعة الحالية، ثم إعادة تحميل كاملة ليُعيد `wwwroot/index.html` اشتقاق `dir`. لا كاتب `dir` ثالث: `src/i18n/index.js` و`wwwroot/index.html` فقط، و`cv_sid` حامل `HttpOnly` لا حقيقة هوية.
- قيم الملكية بقيت `static-owned/dashboard-owned/none` باسم المالك البشري `مهندس البرمجيات`؛ تحدّث `deploy/ownership-manifest.json` للأصول الجديدة فقط.

**الدليل الحيّ بعد النشر (2026-11-28، UTC):**
- `https://carthage-visions.ithbat.cloud/` → 200؛ `https://admin-cv.ithbat.cloud/` → 200؛ `https://admin-cv.ithbat.cloud/admin` → 200.
- على اسم اللوحة: `/cart`، `/checkout`، `/products`، `/categories`، `/profile`، `/orders` → `302` إلى المسار نفسه على اسم المتجر؛ `/login` و`/admin` → 200.
- نفس كوكي `cv_sid` أعطى `userId=08d6eb6c-587f-455b-e057-08df4cd5c04d` و`role=Admin` و`lang=ar` و`revision=5d554de9fcc942e1af559332096fee15` على الاسمين قبل التبديل.
- `POST /api/auth/session/lang` بـ `If-Match` الحالي: `ar → en` نجح (200) بالمرجع `f8c41155a4d748f69cb54053787e4cab`، والحدّث `live-lang-en-20261128` سجّل `language_updated/trusted:true` الساعة 12:56:17Z؛ `en → ar` نجح بالمرجع `19bb80fac5d34dcfb63edddb451dff94`، والحدّث `live-lang-ar-20261128` الساعة 12:56:21Z. نفس المرجع ظهر على الاسمين بعد كل تبديل.
- محاولة تبديل بمرجع قديم `5d554de9…` بعد الانتقال إلى الإنجليزية أعادت `409` و`تعارض في مراجعة الجلسة`، فلم تُكتب اللغة القديمة فوق الصف الحاكم.
- في المتصفح: لوحة الإنجليزية `lang=en, dir=ltr, data-trust=verified` بلا مقاطع عربية في النص الظاهر؛ بعد ضغط «العربية» صارت `lang=ar, dir=rtl, data-trust=verified` بلا تسميات إنجليزية مترجمة، والشريطان `المتجر` و`لوحة التحكم` فقط. مستند المتجر بنفس الكوكي صار `lang=ar, dir=rtl, data-trust=verified` كذلك.
- البوابات بعد التغيير وقبل النشر وبعده: `npm run qa` (كل الفحوصات + lint + build + smoke AR/EN)، `dotnet build backend/ECommerceApp.sln --no-restore -v:minimal` (0 أخطاء)، و`dotnet build backend/ECommerceApp.sln /t:ValidateOwnership` (0 أخطاء).

**حالة النشر:** نُشر من شجرة العمل عبر `deploy/deploy-vps.ps1`؛ لا commit ولا push ولا PR.

---

## ملحق تحقق نهائي — إعادة الجذر، إعدادت المتجر، رحلة المنتجات، وإشعارات المالك (2026-11-28)

لا تُعاد المراحل A–F؛ هذا ملحق دولة نهائي ضمن نفس الخطة، ومالكه البشري «مهندس البرمجيات». كل التغييرات ما زالت غير مُودَعة (uncommitted).

### 1. إعادة توجيه جذر اللوحة

- مع جلسة مُسجَّلة: `https://admin-cv.ithbat.cloud/` → `/admin` (إعادة توجيه واحدة، `dir=rtl`, `lang=ar`, `data-trust=verified`, `role=Admin`).
- مع سياق متصفح نظيف تماماً (isolated context بلا `cv_sid`): `https://admin-cv.ithbat.cloud/` → `/login`؛ `GET /api/auth/session` أعاد `401` بالجسم `{"message":"لا توجد جلسة","lang":"en","revision":"","anonymous":true}` و`X-Request-Id=00b60115-8996-4986-8fdc-140c42098dbc`، ثم استقرّ المستند على `lang=en, dir=ltr, role=""`.
- `POST /api/auth/session/lang` أثناء التحقق غيّر المرجع إلى `9b8be2caa0794ad08065ba77321bbc42` بـ `X-Request-Id=e5b01db0-3313-4b50-ad73-9366bed5b3f3`، فانعكس `dir=ltr/lang=en` في اللوحة من دون كاتب `dir` ثالث.
- سمات الجذر المرصودة بعد الجلسة: `data-trust=verified`, `data-lang=en`, `data-cv-session=9b8be2caa0794ad08065ba77321bbc42`, `data-cv-user=08d6eb6c-587f-455b-e057-08df4cd5c04d`, `data-cv-role=Admin`.

### 2. قسم «إعدادت المتجر» في الأسفل

- العنوان الدقيق عربياً `إعدادت المتجر` وإنجليزياً `Store settings`، وهو آخر عنصر في الشريط الجاني بعد `الملف الشخصي`/`Profile` وقبل اسم المالك وتسجيل الخروج.
- الأقسام المجمّعة الظاهرة: `بوابة الدفع / Payment gateway`، `روابط الدفع / Payment URLs`، `الخيارات والمظهر / Options and appearance`، `إشعارات البريد / Email notifications`.
- `GET /api/StoreSettings/owner/amwalpay` (200) أعاد `notificationEmail=carthage.consult9@gmail.com` و`orderNotificationsEnabled=true` و`paymentNotificationsEnabled=true` و`lowStockNotificationsEnabled=true`، مع باقي إعدادات AmwalPay. الواجهة نفسها عرضت البريد والمربعات الثلاثة محدّدة في اللغتين.

### 3. رحلة تسجيل المنتجات عبر Edge/browse

- فئة `كاميرات المراقبة`: `POST /api/Category` → `201`، `Location=…/api/Category/e4f222cc-adc5-4fd1-34dc-08df4d64246e`، `X-Request-Id=a8e6c5e1118e4fb8a264620d4d2807aa`.
- المنتج 1 `كاميرا IP 4MP خارجية`: `POST /api/Product` → `201`، `Location=…/api/Product/a7e12861-4b15-4918-b103-08df4d643a81`، `X-Request-Id=198db43fa57e442785a6ad5c4a5ae8ce`، السعر `89.00` والكمية `25`.
- المنتج 2 `مسجل فيديو 8 قنوات 4K`: `POST /api/Product` → `201`، `Location=…/api/Product/4f0811c6-a32e-41e0-b104-08df4d643a81`، `X-Request-Id=3aca8e46d9264faab850545148f1858a`، السعر `260.00` والكمية `12`.
- `GET /api/Product?pageIndex=1&pageSize=10` → `200`, `totalCount=2`, `X-Request-Id=58b06618af13463fbb3df8cd7f42ab88`.
- لوحة التحكم بالإنجليزية عرضت صفّي المنتجين بالأعمدة `Product name / Category / Price / Quantity / Status`. المتجر React عرض الفئة والمنتجين في `/products` ثم `/products/category-e4f222ccadc54fd134dc08df4d64246e` بالعربية (`2 أجهزة`) وبالإنجليزية (`2 items`). أسماء المنتجات/الفئة نفسها بيانات مُدخلة عربية؛ هيكل الواجهة وتسمياتها مترجمة بالكامل.

### 4. إشعارات المالك

- مسار SMTP إلى المالك مُثبت حيّاً: إرسال نموذج التواصل من المتجر أعاد `200`، وسجّلت حاوية `api`: `Email sent successfully to carthage.consult9@gmail.com` و`Contact form email sent successfully from qa-bot@carthage-visions.ithbat.cloud`.
- المستلم وكل مفاتيح التفعيل الثلاثة مُثبتة من `StoreSettings` أعلاه؛ توقيتات الطلب/الدفع/التحويل/انخفاض المخزون موصولة في الكود عبر `EmailService` و`OrderService` و`AmwalPayService` و`DirectTransferService`.
- لم تُطلق أحداث طلب/دفع/تحويل صُناعية على الإنتاج، لأنها تكتب صفوف طلبات ومدفوعات وإثباتات ومخزوناً فعلياً؛ الاكتفاء بإثبات مسار SMTP إلى العنوان نفسه مع مفاتيح التفعيل المقروءة من قاعدة الإنتاج. صندوق Gmail لم يكن مُسجّلاً دخولاً في المتصفح، لذلك لم يُؤخذ دليل من صندوق الوارد نفسه.

### 5. البوابات النهائية

- `npm run qa` → `QA_EXIT=0`؛ `check:i18n` (969 مفتاحاً، بلا مفقود)، `check:links`، `check:analytics`، `check:seo`، `check:backend-source`، `check:contracts`، `check:bidi`، `check:green`، `check:ownership`، `check:regressions`، `lint`، `build`، `smoke:render` و`smoke:render:en` كلها ناجحة. سطر `X [ERROR] The build was canceled` داخل مُشغّل SSR يسبق عبارة `All routes rendered cleanly` ولا يؤثر على نتيجة Script (الخروج 0).
- `dotnet build backend/ECommerceApp.sln --no-restore -v:minimal` → `Build succeeded, 0 Error(s)` مع تنبيهات NuGet NU1902/NU1903 فقط.
- `dotnet build backend/ECommerceApp.sln /t:ValidateOwnership --no-restore -v:minimal` → `0 Warning(s), 0 Error(s)`.
- النشر من شجرة العمل عبر `deploy/deploy-vps.ps1` مع تنظيف الملفات القديمة؛ أُزيل `Home.razor` القديم وبقي `RootRedirect.razor`، فانتهي لبس المسار الفارغ.

---

## ملحق تحقق نهائي ثانٍ — تلميع الإعدادات، شاشة الإقلاع، وضوح الصور (2026-11-28)

هذا الملحق يوثّق الإصلاحات الثلاثة الأخيرة بعد الملحق السابق، ضمن نفس الخطة وبمالك بشري «مهندس البرمجيات». كل التعديلات ما زالت غير مُودَعة (uncommitted).

### 1. إعدادت المتجر: أنظمة الألوان والمساس

- اكتُشف خلل CSS حقيقي في الحي: `backend/ECommerceApp.WebSite/tailwind.config.js` كان يولّد لوحة قديمة، فظهرت التسميات والحقول مضغوطة رغم أصناف `min-h-[46px]` و`text-brass-deep` في `OwnerSettings.razor`.
- أُضيفت رموز اللوحة `ink/ink-2/ink-3/ivory/sand/sand-deep/brass/brass-soft/brass-deep/green/terracotta` إلى إعداد Tailwind الخاص باللوحة، وأُعيد بناء `wwwroot/css/app.min.css` من `app.css` عبر `tailwindcss --minify` (45059 بايت).
- القياس الحي بعد النشر: أزرار الأقسام الأربعة `44px`، حقول الإدخال `46px`، زر الحفظ `46px`، زر التحديث `44px`، ومجموعة بيئة الدفع `40px`؛ `aria-pressed` صار `true/false` صريحين لكل تبويب ولزرَي الاختبار/الإنتاج.
- وُجد تداخل فعلي آخر: الشريط الثابت `AdminActionStrip` (الذي يحمل فقط `المتجر` و`لوحة التحكم`) كان يغطي زر الحفظ عند ارتفاع 700px، فلم تُرسل `PUT` عند النقر الحقيقي. أُصلح بجعل تثبيت الحفظ عند `calc(4.5rem + env(safe-area-inset-bottom, 0px))` داخل `OwnerSettings.razor`، وإضافة `pb-24` للحاوية القابلة للتمرير في `AdminDashboard.razor`.
- بعد النشر: النقر الحقيقي على زر الحفظ أرسل `PUT /api/StoreSettings/owner/amwalpay` ثم `GET` لإعادة القراءة، وظهر `تم حفظ إعدادات الدفع بنجاح.` مع طابع «آخر تحديث». القيم لم تتغير (`carthage.consult9@gmail.com` والمفاتيح الثلاثة مفعّلة).
- العربية: `lang=ar, dir=rtl, data-trust=verified` بلا تسميات إنجليزية مترجمة ولا مفاتيح `settings.*` ظاهرة. الإنجليزية: `lang=en, dir=ltr, data-trust=verified` بلا مقاطع عربية ولا مفاتيح خام. الأقسام الأربعة ظهرت بالكامل في اللغتين مع بريد المالك والمربعات الثلاثة.

### 2. شاشة الإقلاع

- `wwwroot/index.html` يعرض `#cv-trust-shell` محايداً: شعار `logo.png` بلا نص، نبض حلقة، لمعة ثلاثة خطوط، وثلاث نقاط؛ لا يُطبع أي مفتاح قاموس قبل وصول اللغة المُوقّعة. `App.razor` يستدعي `Lang.InitializeAsync()` ثم `cvMarkAppReady`.
- باستخدام محاكاة Chrome DevTools مع `prefers-reduced-motion: no-preference`: `cv-boot-breathe` و`cv-boot-ring` و`cv-boot-shimmer` و`cv-boot-dot` كانت كلها نشطة، ومدة الانتقال `0.24s`.
- مع `prefers-reduced-motion: reduce`: كل الحركات `none` ومدة الانتقال `0s`. في الحالتين ظل الشعار موجوداً بلا نص، ومع اكتمال التطبيق اختفى Shell دون وميض `sidebar.brand`.
- كاتب `dir` واحد لكل مستند ما زال محقّقاً بواسطة `check:bidi` و`check:ownership` و`ValidateOwnership`.

### 3. ظهور صور المنتجات

- السبب الجذري لاختفاء رافعين: الملفان `1336f71a-9421-4af6-8193-f2bbda5fbb6c_product1.png` و`b70a7721-0787-46ef-8e21-0c199369834a_product2.png` كانا 72 بايتاً من WebP شفّاف بصفر بكسل معتم. `ImageStorageService.cs` يفكّ الترميز الآن ويرفض الفارغ/غير الصالح/الصغير/الشفاف بالكامل ويحفظ بامتداد الصيغة المكتشفة.
- رُبطت صورة صالحة بالمنتج 1 (`41c44ffd-b9e9-46c4-b4cc-bdf8c4994679_product-bullet-800.jpg`) وبالمنتج 2 (`a1b0f6b3-36d8-4dc9-b84e-5a041a40471e_product-nvr-800.jpg`)، وأُزيلت روابط الملفين الفارغين من قاعدة الإنتاج. الصورة القديمة الصالحة `723ebbc4-5d56-4378-a128-c648cac0dee4_images.jpeg` بقيت في المعرض.
- فحص البكسل الحي: الصور الثلاث المعروضة `1000×749` و`1000×666` و`600×900`، وكلها `3600/3600` بكسل معتم في عيّنة `60×60`؛ لا توجد صورة فارغة في المعرض.
- لوحة المنتجات عرضت الصورتين الجديدتين بـ `naturalWidth` صالح و`1600/1600` بكسل معتم في عيّنة `40×40`. صفحة تفاصيل المنتج وصفحة الفئة في المتجر React عرضتا الصور نفسها، وأول صورة مرئية في التفاصيل كانت `723ebbc4…images.jpeg` الصالحة وليست placeholder.

### 4. البوابات والنشر النهائي

- بعد أحدث تعديلات CSS و`aria-pressed` ومنع التداخل: `npm run qa` → `QA_EXIT=0`، مع `keys: 969` بلا مفقود أو فارغ، و`dashboard razor/dictionary mirror: ok`، و`static shells neutral and bilingual: ok`، و`admin ar/en dictionaries: ok`، وكل فحوصات links/analytics/seo/backend-source/contracts/bidi/green/ownership/regressions/lint/build/smoke AR/EN ناجحة.
- `dotnet build backend/ECommerceApp.sln --no-restore -v:minimal` → `Build succeeded, 0 Error(s)`؛ `dotnet build backend/ECommerceApp.sln /t:ValidateOwnership --no-restore -v:minimal` → `0 Warning(s), 0 Error(s)` مع رسالة «Ownership guard passed».
- نُشرت الشجرة النهائية عبر `deploy/deploy-vps.ps1` → `DEPLOY_EXIT=0` و`DEPLOY_COMPLETE`.
- تحقق الجذر بعد النشر النهائي: مع جلسة Admin `https://admin-cv.ithbat.cloud/` → `/admin`؛ في isolated context بلا كوكي → `/login` مع `GET /api/auth/session` → `401`، الجسم `{"message":"لا توجد جلسة","lang":"en","revision":"","anonymous":true}` و`X-Request-Id=eb10bd5bbad44cc2848dbc1ac96879bc`.
- روابط المتجر القديمة على اسم اللوحة ما زالت `302` إلى `https://carthage-visions.ithbat.cloud$request_uri` (`/cart` و`/products` تحقّقاً نهائياً)، بينما `/admin` و`/login` واسم المتجر `200`.
- لا commit ولا push ولا PR؛ شجرة العمل كلها ملوّدة كتعديلات غير مُودَعة.

---

## ملحق تحقق نهائي ثالث — رسائل الإعدادات، لون الدفع، الخروج، وكاش القواميس (2026-12-01)

يوثّق هذا الملحق جولة الإصلاح التالية بعد الملحق الثاني، وكلها تحت مالك بشري «مهندس البرمجيات». صحّحت الجولة توطين رسائل الخادم في إعدادت المتجر، وتطبيع لون الدفع، ومنع كاش القواميس، وإلغاء جلسة الكوكي عند الخروج، ومولّد خريطة العقود.

### 1. رسائل إعدادت المتجر مفتاحية لا جُمل عربية

- استُبدلت الجُمل العربية الثابتة في `StoreSettingsController` و`StorePaymentSettingsService` بمفاتيح مستقرة: `settings.server.saved/loadFailed/saveFailed` و`settings.validation.*` و`settings.validation.absoluteUrl.<Field>`.
- أُضيفت المفاتيح نفسها إلى `admin-ar.json` و`admin-en.json`، فتُعرض الرسالة بلغة القاموس النشطة بدلاً من العربية دائماً.
- أصبح `AdminLanguageService.Display` يبحث في القاموس أولاً ثم يعيد النص غير العربي كما هو ثم `common.error`، فلم يعد بالإمكان تسريب جملة عربية إلى واجهة إنجليزية.
- تحقق حي (EN): حفظ الإعدادات أعاد `Payment settings saved successfully.`، ورقم تاجر غير صالح أعاد `The merchant ID must be a valid number.` بلا أي عربية.
- تحقق حي (AR): بعد التحويل من EN إلى AR ظهر `تم حفظ إعدادات الدفع بنجاح.`، وبقيت التبويبات الأربعة `44px` والحقول `46px` وزر الحفظ `46px`، بلا تسميات إنجليزية ولا مفاتيح خام.

### 2. لون الدفع الأساسي

- أُضيف `NormalizePrimaryColor` في `StorePaymentSettingsService`: يزيل علامات الاقتباس والفراغات، ويقبل `#RGB` أو `#RRGGBB`، ويرفع الأحرف، ويعود إلى `#7F22FF` عند أي قيمة غير صالحة.
- أُزيلت علامات الاقتباس عن `AmwalPay__PrimaryColor` في `.env.example` و`deploy/.env.hostinger.example`، والقيمة المخزنة في الإنتاج صارت `#7F22FF` نظيفة تُمرَّر إلى CSS دون كسر.

### 3. كاش القواميس و`index.html`

- `deploy/admin-nginx.conf` يضيف `Cache-Control: no-cache` لـ`/index.html` ولـ`/i18n/`، فلم يعد ممكنًا أن يعمل نشر جديد بقاموس قديم.
- `AdminLanguageService` يجلب القاموسين بترويسة `Cache-Control: no-cache` ويعيد التحقق في كل تحميل.
- تحقق حي: `GET /i18n/admin-en.json` و`GET /index.html` كلاهما `200` مع `Cache-Control: no-cache`.

### 4. الخروج يلغي صف الجلسة نفسه

- أُضيف `POST /api/Auth/session/revoke` بـ`[AllowAnonymous]` يعتمد على كوكي `cv_sid` وحده، يلغي الصف ويحذف الكوكي ويسجّل `session_revoked` أو `no_cookie` في سجل الثقة.
- `revoke-token` صار يلغي صف الجلسة ويحذف الكوكي دائماً حتى لو كان رمز التحديث غير صالح، ويعيد `204` أو `400` حسب نتيجة الرمز فقط.
- كلا العميلين (Blazor وReact) يستدعي الآن نقطة إلغاء الكوكي بلا شرط قبل مسح الحالة المحلية.
- تحقق حي: بعد `تسجيل الخروج` صار العنوان `/login`، و`GET /api/auth/session` أعاد `401` مع `anonymous:true`، ولا رمز محلي.

### 5. خريطة العقود ومنع الانحدار

- أُعيد كتابة اكتشاف السمات في `scripts/generate-contract-map.mjs` ليقرأ كتلة التصريح كاملة، فيتعرف على `[Authorize]`/`[AllowAnonymous]` أعلى أو أسفل `[Http...]` وعلى `[Authorize]` على مستوى الصنف.
- أُعيد توليد الخريطة: `101` مساراً و`72` DTO، و`check:contracts` أعاد `Contracts aligned: 101 backend routes, no frontend drift.`
- أُضيف حارس انحدار للخروج يتحقق من وجود `[HttpPost("session/revoke")]` ونداء `revokeSession` في React و`SessionRevoke` في Blazor.

### 6. تشخيص دخول المالك

- أُعيد التحقق من دخول المالك على الإنتاج بالبيانات المعتمدة فنجح (`role=1`)، وبقي الرفض الذي ظهر سابقاً محصوراً في إدخال حرف مختلف في كلمة المرور أثناء الاختبار، لا في الخادم. لا تغيير كود مطلوب لهذه النقطة.

### 7. البوابات والنشر

- `npm run qa` → `QA_EXIT=0`، مع `keys: 969` بلا مفقود أو فارغ، و`Contracts aligned: 101 backend routes`، ونجاح حراس bidi/green/ownership/regressions/lint/build/smoke AR/EN.
- `dotnet build backend/ECommerceApp.sln --no-restore -v:minimal` → `Build succeeded, 0 Error(s)` مع 10 تحذيرات NuGet إرشادية فقط؛ `ValidateOwnership` → `0 Warning(s), 0 Error(s)`.
- أُغلقت الجولة بالالتزام `Localize settings messages and harden cookie sign-out` على `main` ودفعه إلى `origin/main`، وبقي الإنتاج مطابقاً للشجرة المتحقَّق منها.

---

## ملحق تحقق نهائي رابع — الدفع عند الاستلام، ثبات الجلسة، وعنوان `page_view` (2026-12-04)

يوثّق هذا الملحق رحلة E2E كاملة بين متجر React ولوحة Blazor بعد إصلاح تبديل لغة المتجر (`3874977`). المالك البشري لكل ما يلي «مهندس البرمجيات»، وكل التغييرات مُودَعة على `main` ومنشورة على الإنتاج.

### 1. دخول المالك ورسائل التحقق العربية

- على `https://admin-cv.ithbat.cloud/login` وبعد تحويل الواجهة إلى العربية، إرسال النموذج فارغاً عرض `البريد الإلكتروني أو رقم الهاتف مطلوب` و`كلمة المرور مطلوبة`، بلا أي جملة إنجليزية أو مفتاح قاموس خام.
- دخول المالك `owner@carthage-visions.ithbat.cloud` نجح ووصل إلى `/admin` بـ`role=1`، وبقيت الجلسة `cv_sid` صالحة عبر النطاقين.

### 2. تأكيد الدفع عند الاستلام (COD)

- في `إدارة المدفوعات` ظهر الطلب `#ORD-261202-F74E0AAC` (المعرّف `88d9a3ad-8f3a-4940-7e89-08df50356200`) بمبلغ `260٫000 OMR` وتاريخ `02/12/2026 05:30`، مع زر `تأكيد استلام الدفع`.
- بعد النقر الحقيقي على الزر، صار صف `Payments` في قاعدة `CarthageVisions` كما يلي: `Status=2`، `ProcessedAt=2026-12-04 13:51:47.6572529`، `TransactionId=COD-ORD-261202-F74E0AAC`.
- أُعيد تحميل الصفحة فظهرت الحالة `تم الدفع` واختفى زر التأكيد، ما يثبت أن الحالة تُقرأ من الخادم لا من حالة الواجهة المؤقتة.

### 3. إصلاح `PaymentDetails` في قائمة طلبات اللوحة

- كان `AdminOrderPaymentManagement` يعتمد على `PaymentDetails` غير المحمّلة في `GetAllOrdersAsync()`، فبقي زر COD ظاهراً حتى بعد التأكيد.
- أُضيف `.Include(o => o.PaymentDetails)` في `OrderRepository.cs` وتم التحقق الحيّ بعد النشر: الطلب نفسه ظهر `تم الدفع` فور تحميل القائمة، مع `260٫000 OMR` و`02/12/2026 05:30`.
- الالتزام `4072a01` (`Load payment details with admin order list`) نُشر عبر `deploy/deploy-vps.ps1` قبل اختبار الواجهة.

### 4. فقدان رمز الدخول عند تغيّر مراجعة الجلسة

- **السبب الجذري:** بعد دخول العميل، كان `fetchSession` يكتشف تغيّر `Revision` (لأن دخول اللوحة استبدل صف `Sessions` المشترك) فيستدعي `clearSession`، فيُمسح `token` الذي أصدره الدخول للتو. عندها تعيد طلبات API `401` ويُلغى صف الجلسة، فيعود المتجر إلى `/auth/login`.
- **الإصلاح:** `setAuth` في `src/stores/authStore.js` يعيد دمج `token` و`refreshToken` في كاش `cv_auth_session` بعد اكتمال `fetchSession`، و`updateUser` يدمج الحقول بدلاً من استبدال الكائن كاملاً. الالتزام `d3e8b58` (`Preserve login credentials when the shared session revision changes`).
- **التحقق الحيّ:** بعد دخول المالك في تبويب اللوحة ودخول العميل في تبويب المتجر، بقي العميل على `/account/orders/88d9a3ad-8f3a-4940-7e89-08df50356200` بدلاً من إعادة التوجيه إلى تسجيل الدخول.

### 5. تفاصيل الطلب بعد الإصلاح

- الصفحة عرضت `تم التوصيل` في قائمة الطلبات و`اكتمل الطلب` في مسار الطلب، وحالة الدفع `مكتمل` مع `رقم العملية COD-ORD-261202-F74E0AAC`.
- المبالغ ظهرت `260 ر.ع.` بأرقام غربية، والتواريخ `02/12/2026، 5:30 ص` و`02/12/2026، 5:46 ص`، من دون خلط لغات أو أرقام هندية.
- عنوان التوصيل ظهر كاملاً: `شارع القرم، مبنى 12، مسقط، مسقط، عُمان` و`+96890001122`.

### 6. عنوان `page_view` الصحيح أثناء انتقال الصفحات

- **المشكلة الأولى:** كان `RouteChangeTracker` يقرأ `document.title` بعد مؤقت صفري، بينما `AnimatePresence mode="wait"` يُركّب الصفحة الجديدة بعد خروج القديمة، فيُسجَّل عنوان الصفحة السابقة.
- **المحاولة الثانية:** `MutationObserver` على تغيّر العنوان التقط أول إعلان، وهو عنوان غلاف الحساب `حسابي`، لا عنوان الصفحة.
- **الحل النهائي:** كل `Seo` يعلن العنوان الذي سيرسمه فعلاً عبر حدث `cv_page_meta`، و`RouteChangeTracker` يستمع له؛ وغلاف `AccountLayout` يمرّر `announce={false}` كي لا ينافس عنوان الصفحة. يوجد احتياطي بعد `1500ms` يقرأ `document.title` إن لم يصل أي إعلان.
- **الدليل الحيّ** بعد نشر `cf39d60`: حدث `page_view` وصل إلى `gtag` الوهمي بالحمولة الدقيقة `{ language: "ar", page_path: "/account/orders", page_title: "طلباتي | قرطاج فيجن" }`، وطابق `document.title` بعد الانتقال. الموافقة التحليلية كانت `cv.consent=accepted`.
- لا تُحقن أي وسوم خارجية فعلاً لأن `shop.analytics.ga4Id` و`metaPixelId` فارغان؛ الاختبار استخدم `gtag` وهمياً للتحقق من الحمولة فقط.

### 7. البوابات والنشر

- `npm run qa` → نجح: `keys: 969` بلا مفقود أو فارغ، `Contracts aligned: 101 backend routes`، وكل حراس links/analytics/seo/backend-source/contracts/bidi/green/ownership/regressions/lint/build/smoke AR/EN ناجحة.
- `dotnet build backend/ECommerceApp.sln --no-restore -v:minimal` → `Build succeeded, 0 Error(s)` مع تحذيرات NuGet/Nullability القائمة فقط؛ `dotnet build backend/ECommerceApp.sln /t:ValidateOwnership --no-restore -v:minimal` → `0 Warning(s), 0 Error(s)` و`Ownership guard passed`.
- الالتزامات `d3e8b58` و`b596c60` و`cf39d60` دُفعت إلى `origin/main`، ونُشرت الأخيرة عبر `deploy/deploy-vps.ps1` مع `DEPLOY_COMPLETE`، والإنتاج مطابق للشجرة المتحقَّق منها.
- **حدّ تصميمي متبقٍّ:** لا يمكن امتلاك هويتين مختلفتين (مالك وعميل) في المتصفح نفسه لأن `cv_sid` واحد على `.ithbat.cloud` وصف `Sessions` واحد. التبديل بينهما تغيير هوية مقصود، وقد أُصلح فقط ألا يُسقط الرمز الجديد. أي اختبار متزامن لهويتين يحتاج سياقي متصفح منفصلين.
