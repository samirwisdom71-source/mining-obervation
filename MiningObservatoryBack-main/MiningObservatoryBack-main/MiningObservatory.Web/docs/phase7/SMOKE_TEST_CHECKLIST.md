# Smoke Test Checklist — MiningObservatory.Web

Use after each staging deploy. Mark **Pass / Fail / N/A**.

## Public site (anonymous)

| # | Test | Route | Pass |
|---|------|-------|------|
| 1 | Home loads AR | `/` | |
| 2 | Home loads EN | `/?culture=en` | |
| 3 | Facilities | `/Public/Facilities` | |
| 4 | Minerals list | `/Public/Minerals` | |
| 5 | Studies list | `/Public/Studies` | |
| 6 | Business sector | `/Public/Business` | |
| 7 | Investment list | `/Public/Investment` | |
| 8 | Search (configured) | `/Public/Search?q=test` | |
| 9 | Legacy redirect | `/facilities` → `/Public/Facilities` | |
| 10 | Legacy mineral detail | `/materials-details/1` | |
| 11 | Login page | `/Account/Auth/Login` | |
| 12 | Privacy policy | `/Public/Policy/Privacy` | |

## Auth

| # | Test | Pass |
|---|------|------|
| 13 | Admin login → portal dashboard | |
| 14 | Logout clears session | |
| 15 | Unauthorized portal → login prompt | |

## Portal CMS (Admin / DataEntry)

| # | Test | Route | Pass |
|---|------|-------|------|
| 16 | Dashboard chart renders | `/portal/dashboard` | |
| 17 | Hero video save | `/portal/heroSection` | |
| 18 | Section metrics + chart | `/portal/facility-management` | |
| 19 | Mineral CRUD | `/portal/minerals-management` | |
| 20 | News CRUD | `/portal/news-management` | |
| 21 | Company + map picker | `/portal/company-management` | |
| 22 | Inquiries list | `/portal/inquiriesList` | |
| 23 | Notifications bell + center | `/portal/notifications` | |
| 24 | Command search Ctrl+K | `/portal/command-search` | |

## Uploads

| # | Test | Pass |
|---|------|------|
| 25 | Image upload rejects >5MB | |
| 26 | Invalid MIME rejected | |
| 27 | Valid image saves and previews | |

## Health / ops

| # | Test | Pass |
|---|------|------|
| 28 | `/health/ready` returns 200 or 503 with JSON | |
| 29 | `/status` HTML page loads | |
| 30 | `/qa/routes` (staging only) returns JSON | |

## QA JSON endpoints (staging: `FeatureFlags:EnableQaEndpoints=true`)

- `GET /qa/routes` — route catalog
- `GET /qa/auth` — policies and roles
- `GET /qa/uploads` — folder writable status
- `GET /qa/localization` — ar/en
- `GET /qa/signalr` — connection state
