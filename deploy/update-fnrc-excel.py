# -*- coding: utf-8 -*-
from pathlib import Path
from openpyxl import load_workbook
from openpyxl.styles import Alignment, Font, PatternFill, Border, Side
from openpyxl.utils import get_column_letter

src = Path(r"D:\samier\mining-observation\deploy\FNRC Mining Dept Comments MARSAD 26-08-2026 TCL Response.xlsx")
wb = load_workbook(src)
ws = wb.active

thin = Border(
    left=Side(style="thin", color="D0D0D0"),
    right=Side(style="thin", color="D0D0D0"),
    top=Side(style="thin", color="D0D0D0"),
    bottom=Side(style="thin", color="D0D0D0"),
)
header_fill = PatternFill("solid", fgColor="1F4E79")
header_font = Font(bold=True, color="FFFFFF")
wrap = Alignment(wrap_text=True, vertical="top")
ok_fill = PatternFill("solid", fgColor="E2EFDA")
warn_fill = PatternFill("solid", fgColor="FFF2CC")
info_fill = PatternFill("solid", fgColor="DDEBF7")

headers = {
    "I4": "من وين في الأدمن (القائمة بالظبط)",
    "J4": "الرابط",
    "K4": "مين يقدر يعملها",
    "L4": "إزاي المستخدم يعملها",
    "M4": "تحقق الكود (2026-09-01)",
}

rows = {
    5: (
        "مش من الأدمن — CSS للهيرو",
        "—",
        "مطوّر فقط",
        "الأقواس جزء من تصميم فيديو الهبوط. مفيش شاشة CMS ليها.",
        "صحيح: تم ضبط المحاذاة في الكود. مش بند أدمن.",
        warn_fill,
    ),
    6: (
        "كل شاشة فيها حقول AR / EN + زر اللغة أعلى الموقع والبوابة",
        "/culture/set?culture=en أو ar",
        "أي زائر + كل أدوار البوابة",
        "1) من الموقع العام: عربي / English أعلى الصفحة.\n2) من البوابة: عربي / EN أعلى يمين.\n3) عشان الترجمة تظهر لازم الحقل الإنجليزي يكون متعبّي ومتفعّل (نشط/منشور).",
        "صحيح: مبدّل اللغة شغال. المحتوى الإنجليزي الفاضي = إدخال بيانات مش باج.",
        ok_fill,
    ),
    7: (
        "الرئيسية → عن المرصد",
        "/portal/about-observatory",
        "Admin / DataEntry / University / CRU",
        "1) ادخل البوابة.\n2) افتح الرئيسية ثم عن المرصد.\n3) عدّل عنوان القسم + بطاقة قطاع التعدين + بطاقة المؤسسة (عربي/إنجليزي).\n4) اضغط حفظ النصوص.\n5) حدّث الصفحة الرئيسية للتأكد.",
        "صحيح: النصوص بقت من الأدمن (مش هاردكود).",
        ok_fill,
    ),
    8: (
        "الرئيسية → عدد المنشآت التعدينية المصرح لها في كل قطاع سنوات\nأو بيانات المنشآت → نفس الاسم",
        "/portal/licensed-mining-facilities-Years",
        "Admin / DataEntry / University / CRU",
        "1) افتح الشاشة.\n2) عدّل عنوان/وصف القسم AR+EN.\n3) أضف/عدّل البطاقات: القيمة، السنة، الفئة، فعّل «نشط».\n4) احفظ. لازم البطاقة نشطة عشان تظهر على الرئيسية وصفحة المرافق.",
        "صحيح: الشاشة مربوطة بقسم MiningFacilitySection على الموقع العام.",
        ok_fill,
    ),
    9: (
        "الرئيسية → بيانات شركات نقل التعدين",
        "/portal/logistics-management",
        "Admin / DataEntry / University / CRU",
        "نفس أسلوب بطاقات المؤشرات: عنوان القسم + بطاقات نشطة AR/EN ثم حفظ.",
        "صحيح: LogisticsCompaniesSectionId.",
        ok_fill,
    ),
    10: (
        "الرئيسية → أبحاث ودراسات (الرئيسية)",
        "/portal/research-studies",
        "Admin / DataEntry / University / CRU",
        "1) افتح أبحاث ودراسات (الرئيسية).\n2) عدّل العنوان والنص AR/EN ثم حفظ النصوص.\n3) مؤشرات القسم (لو مستخدمة) من نفس الصفحة تحت.",
        "صحيح بعد الربط: نص الهوم بقى من الأدمن.",
        ok_fill,
    ),
    11: (
        "الخرائط (قائمة خرائط المناطق)\nوالنقاط على خريطة الهوم من إحداثيات الشركات المعتمدة",
        "/portal/maps-management-list\n/portal/company-profiles-list",
        "Admin / DataEntry / University / CRU",
        "خرائط المناطق: الخرائط → إضافة/تعديل صورة ونص.\nنقاط الخريطة التفاعلية: شركات معتمدة بإحداثيات صحيحة (خط عرض/طول).",
        "TBD صحيح: مفيش طلب واضح من FNRC. الخريطة موجودة من بيانات معتمدة.",
        warn_fill,
    ),
    12: (
        "الخرائط → إضافة أو تعديل خريطة",
        "/portal/maps-management-list ثم /portal/maps-management أو /portal/maps-management/{id}",
        "Admin / DataEntry / University / CRU",
        "1) الخرائط.\n2) إضافة.\n3) اكتب العنوان/الفرعي AR+EN وارفع الصورة.\n4) احفظ. تظهر في كروت مناطق التعدين على الرئيسية.",
        "صحيح.",
        ok_fill,
    ),
    13: (
        "الرئيسية → آخر الأخبار",
        "/portal/news-management",
        "Admin / DataEntry / University / CRU",
        "1) آخر الأخبار → إضافة خبر.\n2) املأ العنوان والنص AR+EN والتاريخ.\n3) فعّل منشور.\n4) احفظ. أو من القائمة استخدم أيقونة النشر.",
        "صحيح. الشاشة اتضافت للقائمة.",
        ok_fill,
    ),
    14: (
        "الاستفسارات",
        "/portal/inquiriesList",
        "Admin / DataEntry (في القائمة). University/CRU يقدروا يفتحوا الرابط لو عرفوه لأن السياسة PortalAccess.",
        "1) الاستفسارات.\n2) عين على الاستفسار.\n3) اضغط الرد عبر البريد — يفتح برنامج الإيميل بعنوان المستلم.\nمفيش رد مكتوب جوه النظام.",
        "صحيح: عرض + mailto.",
        ok_fill,
    ),
    15: (
        "الموقع العام: إنشاء حساب من صفحة الدخول\nالموافقة: الحسابات → إلغاء الحظر",
        "/Account/Auth/Register\n/portal/account-management",
        "الزائر يسجّل UNI/CRU. الموافقة: Admin أو AccountManager",
        "1) الزائر: تسجيل الدخول → إنشاء حساب → جامعة أو CRU.\n2) الحساب يتسجل محظور.\n3) الأدمن: الحسابات → إلغاء الحظر.\n4) بعدها يقدر يدخل البوابة.",
        "صحيح: التسجيل العام موجود والموافقة = Unban.",
        ok_fill,
    ),
    16: (
        "بعد الموافقة: نفس قوائم البوابة (CMS)",
        "/portal/dashboard",
        "University / CRU بعد إلغاء الحظر",
        "يدخل على /portal ويملأ الشاشات بنفس طريقة DataEntry (ما عدا الحسابات، ومنديل الاستفسارات مخفي من قائمته).",
        "صحيح: الرول عليه PortalAccess.",
        ok_fill,
    ),
    17: (
        "بيانات المنشآت → مقدمة الصفحة\nوللمؤشرات: بيانات المنشآت أو الرئيسية (المنشآت المرخصة)",
        "/portal/facility-header-management\n/portal/licensed-mining-facilities-Years",
        "Admin / DataEntry / University / CRU",
        "مقدمة صفحة /Public/Facilities من مقدمة الصفحة (عنوان ووصف وصورة الهيدر).\nنصوص/أرقام السيكشن من شاشة المنشآت المرخصة.",
        "صحيح.",
        ok_fill,
    ),
    18: (
        "بيانات المنشآت → تصنيف المنشآت التعدينية حسب النشاط",
        "/portal/mining-facilities-byActivity",
        "Admin / DataEntry / University / CRU",
        "عدّل النسب/البطاقات AR+EN وفعّل نشط ثم احفظ. نقل مكان الرسم (Side Change) مش شاشة مستقلة — يحتاج طلب تخطيط.",
        "صحيح للنص. Side Change لسه TBD.",
        info_fill,
    ),
    19: (
        "خريطة التوزيع: /portal/mining-facilities-map (مش في القائمة)\nالنقاط العامة من الشركات المعتمدة",
        "/portal/mining-facilities-map\n/portal/company-profiles-list",
        "Admin / DataEntry / University / CRU",
        "افتح الرابط مباشرة أو بحث سريع لو اتضاف. النقاط تظهر للشركات المنشورة بإحداثيات.",
        "TBD صحيح: مفيش طلب واضح. الشاشة موجودة لكن مش في السايدبار.",
        warn_fill,
    ),
    20: (
        "الخرائط + تسمية M3 في صفحة المواد",
        "/portal/maps-management-list\n/portal/minerals-header-management",
        "Admin / DataEntry / University / CRU",
        "وضوح M3 اتظبط في الواجهة. النصوص من مقدمة صفحة المواد وخرائط المناطق.",
        "مذكور Done/clarified — الواجهة فيها توضيح. مفيش محضر اجتماع في الكود.",
        info_fill,
    ),
    21: (
        "بيانات المواد → خامات إمارة الفجيرة",
        "/portal/raw-materials",
        "Admin / DataEntry / University / CRU",
        "بطاقات المؤشرات: نشط + AR/EN ثم حفظ. تظهر على /Public/Minerals.",
        "صحيح: RawMaterialsId.",
        ok_fill,
    ),
    22: (
        "بيانات المواد → الخامات المعدنية والصخور والصناعية",
        "/portal/mineral-list-management",
        "Admin / DataEntry / University / CRU",
        "1) إضافة.\n2) الاسم AR/EN والصورة والتفاصيل.\n3) احفظ. لازم المادة تكون معتمدة/ظاهرة حسب شاشة التفاصيل.",
        "صحيح.",
        ok_fill,
    ),
    23: (
        "الدراسات والأبحاث → انواع الدراسات",
        "/portal/category-list",
        "Admin / DataEntry / University / CRU",
        "إضافة/تعديل فئة AR+EN. الدراسات نفسها من الدراسات → قائمة الدراسات مع علامة منشور.",
        "صحيح.",
        ok_fill,
    ),
    24: (
        "قطاع الأعمال والشركات → محتوى لماذا الاستثمار\nوالفرص من الفرص الإستثمارية الواعدة",
        "/portal/business-content\n/portal/investment-opportunities-list",
        "Admin / DataEntry / University / CRU",
        "لماذا الاستثمار: عنوان + نقاط AR/EN ثم حفظ.\nالفرص: إضافة فرصة وفعّل منشور.",
        "صحيح: Why-invest من business-content. الفرص من القائمة المنفصلة.",
        ok_fill,
    ),
    25: (
        "قطاع الأعمال والشركات → الشركات المسجلة",
        "/portal/company-profiles-list",
        "Admin / DataEntry / University / CRU للمراجعة والنشر.\nالشركة نفسها تعدّل ملفها من حساب Company.",
        "1) افتح الشركات المسجلة.\n2) عدّل أو اضغط نشر (أيقونة العين).\nغير المنشورة مش تظهر على /Public/Business.",
        "صحيح: الظهور = IsApproved/نشر.",
        ok_fill,
    ),
}

for cell, text in headers.items():
    c = ws[cell]
    c.value = text
    c.font = header_font
    c.fill = header_fill
    c.alignment = Alignment(wrap_text=True, vertical="center")
    c.border = thin

for row, (admin, url, who, how, verify, fill) in rows.items():
    values = {"I": admin, "J": url, "K": who, "L": how, "M": verify}
    for col, val in values.items():
        cell = ws[f"{col}{row}"]
        cell.value = val
        cell.alignment = wrap
        cell.border = thin
        cell.fill = fill
    ws.row_dimensions[row].height = 78

for col, width in {"I": 42, "J": 46, "K": 28, "L": 52, "M": 42}.items():
    ws.column_dimensions[col].width = width

# Roles + full menu sheet
if "دليل الشاشات" in wb.sheetnames:
    del wb["دليل الشاشات"]
guide = wb.create_sheet("دليل الشاشات")
guide.sheet_view.rightToLeft = True
guide["A1"] = "دليل شاشات بوابة مرصاد — مصدره الكود الحالي"
guide["A1"].font = Font(bold=True, size=14, color="1F4E79")
guide.merge_cells("A1:E1")

guide["A2"] = "الصلاحيات"
guide["A2"].font = Font(bold=True, size=12)
guide.merge_cells("A2:E2")

roles = [
    ("Admin", "كل البوابة + الحسابات + الاستفسارات", "admin@fnrc.com (تطوير)", "إلغاء حظر UNI/CRU، نشر الشركات، كل الـ CMS"),
    ("DataEntry", "كل الـ CMS + الاستفسارات. بدون الحسابات", "dataentry@fnrc.com", "إدخال وتعديل ونشر المحتوى"),
    ("AccountManager", "الحسابات فقط (القائمة). سياسة الحسابات", "accountmanager@fnrc.com", "حظر/إلغاء حظر، تصفير كلمة المرور، حذف ناعم"),
    ("University / UNI", "نفس CMS بعد الموافقة. الاستفسارات والحسابات مش في قائمته", "تسجيل عام ثم Unban", "إدخال بيانات معتمد"),
    ("CRU", "نفس University", "تسجيل عام ثم Unban", "إدخال بيانات معتمد"),
    ("Company", "ملف الشركة فقط — مش قائمة البوابة", "/Company/Profile/Edit", "تعديل الملف؛ الظهور بعد نشر الأدمن"),
]

guide["A3"] = "الدور"
guide["B3"] = "ماذا يرى"
guide["C3"] = "كيف يدخل"
guide["D3"] = "ماذا يفعل"
guide["E3"] = "ملاحظة"
for col in range(1, 6):
    cell = guide.cell(3, col)
    cell.font = header_font
    cell.fill = header_fill
    cell.alignment = wrap

role_rows = [
    ("Admin", "كل البوابة بما فيها الحسابات والاستفسارات", "تسجيل دخول مباشر", "إدارة كاملة + الموافقة على الحسابات", "أعلى صلاحية"),
    ("DataEntry", "CMS + الاستفسارات. بدون قائمة الحسابات", "تسجيل دخول مباشر", "إدخال ونشر المحتوى", "لا يدير المستخدمين"),
    ("AccountManager", "الحسابات", "تسجيل دخول → إدارة الحسابات", "حظر/تفعيل/كلمة مرور/حذف", "لا يحرر المحتوى"),
    ("University (UNI)", "CMS بعد إلغاء الحظر", "إنشاء حساب → انتظار الموافقة → دخول البوابة", "إدخال بيانات كـ DataEntry تقريباً", "الطلب يبدأ محظور"),
    ("CRU", "نفس UNI", "نفس UNI", "نفس UNI", "الطلب يبدأ محظور"),
    ("Company", "ملف الشركة فقط", "تسجيل دخول → /Company/Profile/Edit", "تحديث بياناته وإحداثياته", "لا يظهر للعامة إلا بعد نشر الأدمن"),
]
for i, vals in enumerate(role_rows, 4):
    for j, v in enumerate(vals, 1):
        cell = guide.cell(i, j, v)
        cell.alignment = wrap
        cell.border = thin
    guide.row_dimensions[i].height = 36

guide["A11"] = "كل شاشات القائمة"
guide["A11"].font = Font(bold=True, size=12)
guide.merge_cells("A11:E11")

for col, h in enumerate(["مجموعة القائمة", "الشاشة", "الرابط", "الأدوار الظاهرة في القائمة", "الاستخدام"], 1):
    cell = guide.cell(12, col, h)
    cell.font = header_font
    cell.fill = header_fill
    cell.alignment = wrap

screens = [
    ("الرئيسية", "صفحة الهبوط (فيديو)", "/portal/heroSection", "Admin, DataEntry, UNI, CRU", "رفع فيديو MP4 للهيرو"),
    ("الرئيسية", "عن المرصد", "/portal/about-observatory", "Admin, DataEntry, UNI, CRU", "نصوص قطاع التعدين + المؤسسة + الصورة"),
    ("الرئيسية", "أبحاث ودراسات (الرئيسية)", "/portal/research-studies", "Admin, DataEntry, UNI, CRU", "نص الهوم + مؤشرات القسم"),
    ("الرئيسية", "آخر الأخبار", "/portal/news-management", "Admin, DataEntry, UNI, CRU", "إضافة خبر وتفعيل منشور"),
    ("الرئيسية", "أرقام وبيانات قطاع التعدين", "/portal/mining-sector-numbers", "Admin, DataEntry, UNI, CRU", "أرقام القوى العاملة على الهوم"),
    ("الرئيسية", "المنشآت المرخصة بالسنوات", "/portal/licensed-mining-facilities-Years", "Admin, DataEntry, UNI, CRU", "بطاقات تظهر على الهوم وصفحة المرافق"),
    ("الرئيسية", "شركات نقل التعدين", "/portal/logistics-management", "Admin, DataEntry, UNI, CRU", "بطاقات اللوجستيات"),
    ("بيانات المنشآت", "مقدمة الصفحة", "/portal/facility-header-management", "Admin, DataEntry, UNI, CRU", "هيدر /Public/Facilities"),
    ("بيانات المنشآت", "حسب النشاط (النسب)", "/portal/mining-facilities-byActivity", "Admin, DataEntry, UNI, CRU", "نسب الأنشطة"),
    ("بيانات المنشآت", "القوى العاملة", "/portal/mining-secto-workforce-management", "Admin, DataEntry, UNI, CRU", "أرقام صفحة المرافق"),
    ("الخرائط", "خرائط المناطق", "/portal/maps-management-list", "Admin, DataEntry, UNI, CRU", "كروت M3 / مناطق التعدين"),
    ("بيانات المواد", "مقدمة الصفحة", "/portal/minerals-header-management", "Admin, DataEntry, UNI, CRU", "هيدر /Public/Minerals"),
    ("بيانات المواد", "خامات إمارة الفجيرة", "/portal/raw-materials", "Admin, DataEntry, UNI, CRU", "بطاقات الخامات"),
    ("بيانات المواد", "المواد المعدنية والصخور", "/portal/mineral-list-management", "Admin, DataEntry, UNI, CRU", "كتالوج المواد"),
    ("الدراسات والأبحاث", "مقدمة الصفحة", "/portal/page-header-management/StudiesAndResearch", "Admin, DataEntry, UNI, CRU", "هيدر /Public/Studies"),
    ("الدراسات والأبحاث", "الدراسات", "/portal/studies-list", "Admin, DataEntry, UNI, CRU", "إضافة دراسة + منشور"),
    ("الدراسات والأبحاث", "انواع الدراسات", "/portal/category-list", "Admin, DataEntry, UNI, CRU", "فئات الدراسات"),
    ("قطاع الأعمال", "مقدمة الصفحة", "/portal/page-header-management/BusinessSectorPageHeaderId", "Admin, DataEntry, UNI, CRU", "هيدر /Public/Business"),
    ("قطاع الأعمال", "محتوى لماذا الاستثمار", "/portal/business-content", "Admin, DataEntry, UNI, CRU", "عنوان ونقاط why-invest"),
    ("قطاع الأعمال", "الشركات المسجلة", "/portal/company-profiles-list", "Admin, DataEntry, UNI, CRU", "مراجعة ونشر الشركة"),
    ("قطاع الأعمال", "الفرص الاستثمارية", "/portal/investment-opportunities-list", "Admin, DataEntry, UNI, CRU", "إضافة فرصة + منشور"),
    ("الاستفسارات", "قائمة الاستفسارات", "/portal/inquiriesList", "Admin, DataEntry في القائمة", "عرض والرد بالإيميل"),
    ("الحسابات", "إدارة الحسابات", "/portal/account-management", "Admin, AccountManager", "حظر/تفعيل UNI/CRU وكلمات المرور"),
    ("غير ظاهرة في القائمة", "تفاصيل خبر", "/portal/news-details-management", "PortalAccess", "نموذج الخبر"),
    ("غير ظاهرة في القائمة", "خريطة المنشآت", "/portal/mining-facilities-map", "PortalAccess", "خريطة داخلية"),
    ("غير ظاهرة في القائمة", "ملف الشركة (حساب شركة)", "/Company/Profile/Edit", "Company / Admin / AccountManager", "تعديل الملف الذاتي"),
]

for i, vals in enumerate(screens, 13):
    for j, v in enumerate(vals, 1):
        cell = guide.cell(i, j, v)
        cell.alignment = wrap
        cell.border = thin
    guide.row_dimensions[i].height = 32

for col, width in {"A": 28, "B": 36, "C": 52, "D": 36, "E": 46}.items():
    guide.column_dimensions[col].width = width

out = src
wb.save(out)
print("updated", out)
