# -*- coding: utf-8 -*-
from pathlib import Path
from shutil import copy2
from openpyxl import load_workbook
from openpyxl.styles import Alignment, Font, PatternFill, Border, Side

root = Path(r"D:\samier\mining-observation\deploy")
src = root / "FNRC Mining Dept Comments MARSAD 26-08-2026 TCL Response.xlsx"
ar_out = root / "FNRC-MARSAD-Admin-Map-AR.xlsx"
en_out = root / "FNRC-MARSAD-Admin-Map-EN.xlsx"

copy2(src, ar_out)

wb = load_workbook(src)
ws = wb.active
ws.title = "FNRC comments"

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
    "I4": "Exact admin menu path",
    "J4": "URL",
    "K4": "Who can do it",
    "L4": "How the user does it",
    "M4": "Code check (2026-09-01)",
}

rows = {
    5: (
        "Not from admin — hero CSS",
        "—",
        "Developer only",
        "The brackets are part of the landing-video design. There is no CMS screen.",
        "Correct: alignment was fixed in code. Not an admin item.",
        warn_fill,
    ),
    6: (
        "Every CMS screen has AR / EN fields + language toggle on public site and portal",
        "/culture/set?culture=en or ar",
        "Any visitor + all portal roles",
        "1) Public site: عربي / English in the header.\n2) Portal: عربي / EN at top right.\n3) English appears only if the EN field is filled and the item is Active/Published.",
        "Correct: language switch works. Empty EN fields are missing data, not a bug.",
        ok_fill,
    ),
    7: (
        "Home → About the observatory",
        "/portal/about-observatory",
        "Admin / DataEntry / University / CRU",
        "1) Sign in to the portal.\n2) Open Home → About the observatory.\n3) Edit section heading + Mining Sector card + FNRC card (AR/EN).\n4) Click Save copy.\n5) Refresh the public home page.",
        "Correct: copy is now admin-managed (not hardcoded).",
        ok_fill,
    ),
    8: (
        "Home → Licensed mining facilities by sector over the years\nor Facilities Data → same item",
        "/portal/licensed-mining-facilities-Years",
        "Admin / DataEntry / University / CRU",
        "1) Open the screen.\n2) Edit section title/description AR+EN.\n3) Add/edit cards: value, year, category, turn on Active.\n4) Save. The card must be Active to appear on Home and Facilities.",
        "Correct: bound to MiningFacilitySection on the public site.",
        ok_fill,
    ),
    9: (
        "Home → Mining transport companies data",
        "/portal/logistics-management",
        "Admin / DataEntry / University / CRU",
        "Same metric-card workflow: section title + Active AR/EN cards, then save.",
        "Correct: LogisticsCompaniesSectionId.",
        ok_fill,
    ),
    10: (
        "Home → Research and studies (home)",
        "/portal/research-studies",
        "Admin / DataEntry / University / CRU",
        "1) Open Research and studies (home).\n2) Edit heading and body AR/EN, then Save copy.\n3) Section metrics (if used) are on the same page below.",
        "Correct: home copy is now admin-managed.",
        ok_fill,
    ),
    11: (
        "Maps (area maps list)\nHome map points come from approved company coordinates",
        "/portal/maps-management-list\n/portal/company-profiles-list",
        "Admin / DataEntry / University / CRU",
        "Area maps: Maps → Add/edit image and text.\nInteractive points: published companies with valid lat/long.",
        "TBD is correct: no clear FNRC request. Map already uses approved data.",
        warn_fill,
    ),
    12: (
        "Maps → Add or edit a map",
        "/portal/maps-management-list then /portal/maps-management or /portal/maps-management/{id}",
        "Admin / DataEntry / University / CRU",
        "1) Maps.\n2) Add.\n3) Enter title/subtitle AR+EN and upload the image.\n4) Save. Cards appear in mining areas on Home.",
        "Correct.",
        ok_fill,
    ),
    13: (
        "Home → Latest news",
        "/portal/news-management",
        "Admin / DataEntry / University / CRU",
        "1) Latest news → Add news.\n2) Fill title and body AR+EN and the date.\n3) Turn on Published.\n4) Save, or use the publish icon in the grid.",
        "Correct. The screen is in the Home menu.",
        ok_fill,
    ),
    14: (
        "Inquiries",
        "/portal/inquiriesList",
        "Admin / DataEntry (in the menu). University/CRU can open the URL if they know it (PortalAccess).",
        "1) Inquiries.\n2) Open the inquiry (eye).\n3) Reply by email — opens the mail client with the recipient filled.\nThere is no in-app reply box.",
        "Correct: view + mailto.",
        ok_fill,
    ),
    15: (
        "Public site: Create account from login\nApproval: Accounts → Unban",
        "/Account/Auth/Register\n/portal/account-management",
        "Visitor registers as UNI/CRU. Approval: Admin or AccountManager",
        "1) Visitor: Login → Create account → University or CRU.\n2) Account is created banned.\n3) Admin: Accounts → Unban.\n4) Then they can enter the portal.",
        "Correct: public register exists; approval = Unban.",
        ok_fill,
    ),
    16: (
        "After approval: same portal CMS menus",
        "/portal/dashboard",
        "University / CRU after unban",
        "They open /portal and fill screens like DataEntry (except Accounts; Inquiries is hidden from their menu).",
        "Correct: role has PortalAccess.",
        ok_fill,
    ),
    17: (
        "Facilities Data → Page introduction\nMetrics: Facilities Data or Home (licensed facilities)",
        "/portal/facility-header-management\n/portal/licensed-mining-facilities-Years",
        "Admin / DataEntry / University / CRU",
        "The /Public/Facilities header comes from Page introduction (title, description, image).\nSection numbers come from the licensed-facilities screen.",
        "Correct.",
        ok_fill,
    ),
    18: (
        "Facilities Data → Mining facilities classification by activity",
        "/portal/mining-facilities-byActivity",
        "Admin / DataEntry / University / CRU",
        "Edit percentage cards AR+EN, turn on Active, save. Moving the chart (Side Change) is not a separate screen — it needs a layout request.",
        "Correct for text. Side Change is still TBD.",
        info_fill,
    ),
    19: (
        "Distribution map: /portal/mining-facilities-map (not in the menu)\nPublic points from published companies",
        "/portal/mining-facilities-map\n/portal/company-profiles-list",
        "Admin / DataEntry / University / CRU",
        "Open the URL directly or use quick search. Points appear for published companies with coordinates.",
        "TBD is correct: no clear request. Screen exists but is not in the sidebar.",
        warn_fill,
    ),
    20: (
        "Maps + M3 wording on the materials page",
        "/portal/maps-management-list\n/portal/minerals-header-management",
        "Admin / DataEntry / University / CRU",
        "M3 clarity was adjusted in the UI. Copy comes from the materials page header and area maps.",
        "Marked Done/clarified — UI has labels. No meeting minutes in code.",
        info_fill,
    ),
    21: (
        "Materials Data → Fujairah emirate raw materials",
        "/portal/raw-materials",
        "Admin / DataEntry / University / CRU",
        "Metric cards: Active + AR/EN, then save. They appear on /Public/Minerals.",
        "Correct: RawMaterialsId.",
        ok_fill,
    ),
    22: (
        "Materials Data → Metallic, rock and industrial materials",
        "/portal/mineral-list-management",
        "Admin / DataEntry / University / CRU",
        "1) Add.\n2) Name AR/EN, image, details.\n3) Save. Visibility follows the details-screen approval/publish flags.",
        "Correct.",
        ok_fill,
    ),
    23: (
        "Studies & research → Study types",
        "/portal/category-list",
        "Admin / DataEntry / University / CRU",
        "Add/edit a category AR+EN. Studies themselves are under Studies → list with Published on.",
        "Correct.",
        ok_fill,
    ),
    24: (
        "Business sector & companies → Why-invest content\nOpportunities from Promising investment opportunities",
        "/portal/business-content\n/portal/investment-opportunities-list",
        "Admin / DataEntry / University / CRU",
        "Why invest: title + bullets AR/EN, then save.\nOpportunities: add an opportunity and turn on Published.",
        "Correct: why-invest is business-content; opportunities are a separate list.",
        ok_fill,
    ),
    25: (
        "Business sector & companies → Registered companies",
        "/portal/company-profiles-list",
        "Admin / DataEntry / University / CRU for review and publish.\nThe company edits its own profile from a Company account.",
        "1) Open Registered companies.\n2) Edit or click Publish (eye icon).\nUnpublished companies do not appear on /Public/Business.",
        "Correct: public visibility = IsApproved/Publish.",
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
    for col, val in {"I": admin, "J": url, "K": who, "L": how, "M": verify}.items():
        cell = ws[f"{col}{row}"]
        cell.value = val
        cell.alignment = wrap
        cell.border = thin
        cell.fill = fill
    ws.row_dimensions[row].height = 78

for col, width in {"I": 44, "J": 46, "K": 32, "L": 56, "M": 44}.items():
    ws.column_dimensions[col].width = width

if "دليل الشاشات" in wb.sheetnames:
    del wb["دليل الشاشات"]
if "Screen guide" in wb.sheetnames:
    del wb["Screen guide"]

guide = wb.create_sheet("Screen guide")
guide["A1"] = "MARSAD portal screen guide — matched to current code"
guide["A1"].font = Font(bold=True, size=14, color="1F4E79")
guide.merge_cells("A1:E1")
guide["A2"] = "Roles"
guide["A2"].font = Font(bold=True, size=12)
guide.merge_cells("A2:E2")

for col, h in enumerate(["Role", "What they see", "How they sign in", "What they do", "Note"], 1):
    cell = guide.cell(3, col, h)
    cell.font = header_font
    cell.fill = header_fill
    cell.alignment = wrap

role_rows = [
    ("Admin", "Entire portal including accounts and inquiries", "Direct sign-in", "Full management + account approval", "Highest privilege"),
    ("DataEntry", "CMS + inquiries. No Accounts menu", "Direct sign-in", "Enter and publish content", "Does not manage users"),
    ("AccountManager", "Accounts", "Sign-in → account management", "Ban/unban/password/delete", "Does not edit content"),
    ("University (UNI)", "CMS after unban", "Register → wait for approval → portal", "Enter data similar to DataEntry", "Request starts banned"),
    ("CRU", "Same as UNI", "Same as UNI", "Same as UNI", "Request starts banned"),
    ("Company", "Own profile only", "Sign-in → /Company/Profile/Edit", "Update profile and coordinates", "Not public until admin publishes"),
]
for i, vals in enumerate(role_rows, 4):
    for j, v in enumerate(vals, 1):
        cell = guide.cell(i, j, v)
        cell.alignment = wrap
        cell.border = thin
    guide.row_dimensions[i].height = 36

guide["A11"] = "All menu screens"
guide["A11"].font = Font(bold=True, size=12)
guide.merge_cells("A11:E11")

for col, h in enumerate(["Menu group", "Screen", "URL", "Roles shown in the menu", "Use"], 1):
    cell = guide.cell(12, col, h)
    cell.font = header_font
    cell.fill = header_fill
    cell.alignment = wrap

screens = [
    ("Home", "Landing page (video)", "/portal/heroSection", "Admin, DataEntry, UNI, CRU", "Upload MP4 hero video"),
    ("Home", "About the observatory", "/portal/about-observatory", "Admin, DataEntry, UNI, CRU", "Mining Sector + FNRC copy + image"),
    ("Home", "Research and studies (home)", "/portal/research-studies", "Admin, DataEntry, UNI, CRU", "Home copy + section metrics"),
    ("Home", "Latest news", "/portal/news-management", "Admin, DataEntry, UNI, CRU", "Add news and publish"),
    ("Home", "Mining sector figures and data", "/portal/mining-sector-numbers", "Admin, DataEntry, UNI, CRU", "Home workforce numbers"),
    ("Home", "Licensed facilities by year", "/portal/licensed-mining-facilities-Years", "Admin, DataEntry, UNI, CRU", "Cards on Home and Facilities"),
    ("Home", "Mining transport companies", "/portal/logistics-management", "Admin, DataEntry, UNI, CRU", "Logistics cards"),
    ("Facilities Data", "Page introduction", "/portal/facility-header-management", "Admin, DataEntry, UNI, CRU", "Header for /Public/Facilities"),
    ("Facilities Data", "By activity (percentages)", "/portal/mining-facilities-byActivity", "Admin, DataEntry, UNI, CRU", "Activity percentages"),
    ("Facilities Data", "Workforce", "/portal/mining-secto-workforce-management", "Admin, DataEntry, UNI, CRU", "Facilities-page numbers"),
    ("Maps", "Area maps", "/portal/maps-management-list", "Admin, DataEntry, UNI, CRU", "M3 / mining-area cards"),
    ("Materials Data", "Page introduction", "/portal/minerals-header-management", "Admin, DataEntry, UNI, CRU", "Header for /Public/Minerals"),
    ("Materials Data", "Fujairah raw materials", "/portal/raw-materials", "Admin, DataEntry, UNI, CRU", "Raw-material cards"),
    ("Materials Data", "Metallic, rock and industrial", "/portal/mineral-list-management", "Admin, DataEntry, UNI, CRU", "Materials catalogue"),
    ("Studies & research", "Page introduction", "/portal/page-header-management/StudiesAndResearch", "Admin, DataEntry, UNI, CRU", "Header for /Public/Studies"),
    ("Studies & research", "Studies", "/portal/studies-list", "Admin, DataEntry, UNI, CRU", "Add study + Published"),
    ("Studies & research", "Study types", "/portal/category-list", "Admin, DataEntry, UNI, CRU", "Study categories"),
    ("Business sector", "Page introduction", "/portal/page-header-management/BusinessSectorPageHeaderId", "Admin, DataEntry, UNI, CRU", "Header for /Public/Business"),
    ("Business sector", "Why-invest content", "/portal/business-content", "Admin, DataEntry, UNI, CRU", "Title and bullets"),
    ("Business sector", "Registered companies", "/portal/company-profiles-list", "Admin, DataEntry, UNI, CRU", "Review and publish company"),
    ("Business sector", "Investment opportunities", "/portal/investment-opportunities-list", "Admin, DataEntry, UNI, CRU", "Add opportunity + Published"),
    ("Inquiries", "Inquiries list", "/portal/inquiriesList", "Admin, DataEntry in the menu", "View and reply by email"),
    ("Accounts", "Account management", "/portal/account-management", "Admin, AccountManager", "Ban/unban UNI/CRU and passwords"),
    ("Not in the menu", "News details", "/portal/news-details-management", "PortalAccess", "News form"),
    ("Not in the menu", "Facilities map", "/portal/mining-facilities-map", "PortalAccess", "Internal map"),
    ("Not in the menu", "Company self-profile", "/Company/Profile/Edit", "Company / Admin / AccountManager", "Own profile edit"),
]

for i, vals in enumerate(screens, 13):
    for j, v in enumerate(vals, 1):
        cell = guide.cell(i, j, v)
        cell.alignment = wrap
        cell.border = thin
    guide.row_dimensions[i].height = 32

for col, width in {"A": 28, "B": 38, "C": 54, "D": 38, "E": 46}.items():
    guide.column_dimensions[col].width = width

wb.save(en_out)
print("AR", ar_out)
print("EN", en_out)
