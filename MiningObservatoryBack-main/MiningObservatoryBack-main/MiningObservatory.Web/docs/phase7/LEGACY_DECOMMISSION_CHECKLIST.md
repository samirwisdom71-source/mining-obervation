# Legacy Decommission Checklist

**Do not execute until production UAT sign-off and rollback window closed.**

## Angular (`MiningObservatoryFront-main`)

| Item | Safe to remove after cutover? |
|------|------------------------------|
| Public SPA bundles | Yes — MVC replaces |
| Portal admin modules | Yes — Blazor replaces |
| `environment.apiUrl` consumers | Verify Web `AppSettings:ApiUrl` only |
| Shared npm CI pipeline | Archive repo, don't delete 30 days |

## React (`MiningObservatoryReact`)

| Item | Notes |
|------|-------|
| Partial public routes | Superseded by MVC where implemented |
| Keep repo | Until parity confirmed for any React-only pages |

## Remaining Web placeholders (fix before decommission)

| Item | Location | Action |
|------|----------|--------|
| Policy pages text | `PolicyController` | Replace placeholder views with CMS/static content |
| Account management Blazor | `ManagementController` placeholder | Migrate or link to API admin |
| Company profile edit | `Company/Profile/Edit.cshtml` | Complete company self-service |
| MapLibre facilities binding | `FacilitiesMap.razor` | Optional enhancement |
| Footer "Phase 1 scaffold" | `_Footer.cshtml` | Update branding |

## Infrastructure cleanup (after legacy off)

- Remove `FeatureFlags:EnableLegacyCoexistence`
- Tighten `EnableQaEndpoints=false` in production
- Remove proxy rules to old Angular origin
- Archive redirect rules only needed for SEO (keep middleware 6–12 months)

## Verification before repo delete

- [ ] No production traffic to Angular host for 14 days
- [ ] No 404 spikes on legacy URLs (redirect middleware working)
- [ ] Portal admins confirm Blazor CMS complete
- [ ] Backups include `wwwroot/uploads`
