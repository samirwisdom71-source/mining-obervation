# Fujairah Mining Observatory (MARSAD) — User Guide

Last matched to code: 1 September 2026  
Public site: `/`  
Sign in: `/Account/Auth/Login`  
Portal: `/portal`

Arabic guide: `deploy/دليل-مستخدم-مرصاد.md`

---

## 1) Sign in and language

1. Open the login page.
2. Enter email and password.
3. After success:
   - **Admin / DataEntry / University / CRU** → `/portal`
   - **AccountManager** → account management
   - **Company** → company profile `/Company/Profile/Edit`

Switch language from any public page or the portal header: **عربي** or **EN**.  
English text appears only when the EN field is filled and the item is **Active** or **Published**.

---

## 2) Roles and permissions

| Role | How they sign in | What they see | What they can do |
|---|---|---|---|
| **Admin** | Internal account | Entire portal | All content, accounts, inquiries, company publish, UNI/CRU approval |
| **DataEntry** | Internal account | CMS + inquiries | Create, edit, and publish content. **Does not** manage accounts |
| **AccountManager** | Internal account | Accounts | Ban / unban / reset password / soft delete. **Does not** edit content |
| **University (UNI)** | Public register, then approval | Almost the same CMS menus | Enter data after unban |
| **CRU** | Public register, then approval | Same as UNI | Same as UNI |
| **Company** | Company account | Own profile only | Edit their data. Public visibility after admin **Publish** |
| **Visitor** | No account | Public site | Browse, search, send an inquiry, request a UNI/CRU account |

A new UNI/CRU account is created **banned**. They cannot enter the portal until **Accounts → Unban**.

---

## 3) Public site — what a visitor does

| Task | Where | Steps |
|---|---|---|
| Read data | Home, facilities, materials, studies, business | Top navigation |
| Change language | Page header | عربي / English |
| Send an inquiry | Home — Inquiry / recommendation | Fill the form and submit |
| Request UNI/CRU access | Login → Create account | Choose University or CRU, wait for approval |
| Company edits its profile | After sign-in | `/Company/Profile/Edit`, then wait for admin publish |

---

## 4) What must be true before content appears publicly

- Number / percentage cards: **Active** must be on.
- News / study / investment opportunity: **Published** must be on.
- Company: **Publish** (eye icon) on Registered companies.
- Translation: English fields must be filled.
- After save, refresh the public page. Old content for one or two minutes is a short cache.

---

## 5) Every admin screen — step by step

Default access for the screens below: **Admin, DataEntry, University, CRU** unless stated otherwise.

### 5.1 Home hero video

**Menu:** Home → Landing page  
**URL:** `/portal/heroSection`

1. Open the screen.
2. Upload an MP4 (about 20MB max).
3. Wait for upload. The video appears on the home hero.

The brackets around the hero text are **not** an admin screen.

### 5.2 About the Observatory / Mining Sector / FNRC

**Menu:** Home → About the observatory  
**URL:** `/portal/about-observatory`

1. Edit the section heading.
2. Edit the **Mining Sector** title and body (AR/EN).
3. Edit the **FNRC** title and body (AR/EN).
4. Click **Save copy**.
5. Image settings are on the same page: file name + alt text → **Save image settings**.

### 5.3 Research and studies on Home

**Menu:** Home → Research and studies (home)  
**URL:** `/portal/research-studies`

1. Edit heading and body AR/EN.
2. **Save copy**.
3. Section metrics (if used) are on the same page below the copy.

Content for the **Studies page itself** is under Studies & research (section 5.13).

### 5.4 Latest news

**Menu:** Home → Latest news  
**URL:** `/portal/news-management`

1. **Add news**.
2. Fill title and body AR/EN and the date.
3. Turn on **Published**.
4. Save, or use the publish icon in the grid.

### 5.5 Mining sector numbers (home)

**Menu:** Home → Mining sector figures and data  
**URL:** `/portal/mining-sector-numbers`

Edit numbers and cards, turn on **Active**, save.

### 5.6 Licensed facilities by year

**Menu:** Home or Facilities Data → Licensed mining facilities by sector over the years  
**URL:** `/portal/licensed-mining-facilities-Years`

1. Section title and description AR/EN.
2. Add a card: category, value, year, order.
3. Turn on **Active**.
4. Save. It appears on Home and `/Public/Facilities`.

### 5.7 Mining transport companies

**Menu:** Home → Mining transport companies data  
**URL:** `/portal/logistics-management`

Same card workflow as 5.6.

### 5.8 Facilities page header

**Menu:** Facilities Data → Page introduction  
**URL:** `/portal/facility-header-management`

Title, description, and header image for `/Public/Facilities`.

### 5.9 Percentages by activity

**Menu:** Facilities Data → Mining facilities classification by activity  
**URL:** `/portal/mining-facilities-byActivity`

Edit percentage cards. Moving the chart on the public page (**Side Change**) is **not** an admin option.

### 5.10 Workforce

**Menu:** Facilities Data → Mining sector workforce  
**URL:** `/portal/mining-secto-workforce-management`

Workforce figures on the facilities page.

### 5.11 Maps and M3 areas

**Menu:** Maps  
**URL:** `/portal/maps-management-list`

1. **Add**.
2. Title and subtitle AR/EN plus image.
3. Save. Area cards appear on Home.

The interactive point map uses coordinates from **published companies** only.

### 5.12 Materials

| Task | Menu | URL |
|---|---|---|
| Materials page header | Materials Data → Page introduction | `/portal/minerals-header-management` |
| Emirate raw materials | Materials Data → Fujairah emirate raw materials | `/portal/raw-materials` |
| Metallic / rock list | Materials Data → Metallic, rock and industrial materials | `/portal/mineral-list-management` |

New material: Add → AR/EN data and image → Save.

### 5.13 Studies

| Task | Menu | URL |
|---|---|---|
| Studies page header | Studies & research → Page introduction | `/portal/page-header-management/StudiesAndResearch` |
| Studies list | Studies & research → Studies | `/portal/studies-list` |
| Study types | Studies & research → Study types | `/portal/category-list` |

New study: Add → data + category → turn on **Published**.

### 5.14 Business sector

| Task | Menu | URL |
|---|---|---|
| Page header | Business sector → Page introduction | `/portal/page-header-management/BusinessSectorPageHeaderId` |
| Why invest | Business sector → Why-invest content | `/portal/business-content` |
| Companies | Business sector → Registered companies | `/portal/company-profiles-list` |
| Opportunities | Business sector → Promising investment opportunities | `/portal/investment-opportunities-list` |

**Publish a company:** Registered companies → eye icon. Unpublished companies do not appear publicly.

### 5.15 Inquiries

**Menu:** Inquiries  
**URL:** `/portal/inquiriesList`  
**Visible in the menu for:** Admin and DataEntry

1. Open the inquiry (eye).
2. **Reply by email** opens the mail client.
3. There is no in-app reply box.

### 5.16 Accounts and UNI/CRU approval

**Menu:** Accounts  
**URL:** `/portal/account-management`  
**Who can:** Admin and AccountManager only

| Action | Where |
|---|---|
| Approve UNI/CRU | Account is Banned → Unban |
| Suspend an account | Ban |
| New password | Key icon |
| Delete | Trash (soft delete) |

External user path:

1. `/Account/Auth/Register` → University or CRU.
2. Message: request received, waiting for approval.
3. Admin unbans the account.
4. User signs in at `/portal` and starts entering data.

---

## 6) Quick search in the portal

Header: **Quick search (Ctrl+K)** or `/portal/command-search`.  
Type the screen name or part of the URL.

---

## 7) FNRC comments — where each item is done

Full mapping:

- Arabic Excel: `deploy/FNRC-MARSAD-Admin-Map-AR.xlsx`
- English Excel: `deploy/FNRC-MARSAD-Admin-Map-EN.xlsx`

Items that are not admin screens, or still TBD:

- Hero video brackets: design.
- Side Change for the percentages chart: not a screen.
- Geographical distribution / mining areas map: awaiting FNRC clarification. Approved company and map data still display.

---

## 8) Development accounts only

Shown under the login page in Development. Shared password: `Admin@123#`

| Role | Email |
|---|---|
| Admin | admin@fnrc.com |
| DataEntry | dataentry@fnrc.com |
| AccountManager | accountmanager@fnrc.com |
| Company | company@fnrc.com |
| University | university@fnrc.com |
| CRU | cru@fnrc.com |

Do not use these on production.
