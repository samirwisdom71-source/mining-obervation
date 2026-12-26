# Rollback Strategy — Angular/React → MiningObservatory.Web

## Principles

- **Do not delete** legacy repos until 2–4 weeks stable production
- Rollback = **reverse proxy** points public traffic back to Angular/React hosts
- Database is **shared** — no schema rollback required for app switch

## Pre-cutover

1. Snapshot production DB (optional but recommended)
2. Record current DNS / proxy targets for Angular and React
3. Deploy `MiningObservatory.Web` to staging; complete `SMOKE_TEST_CHECKLIST.md`
4. Keep legacy builds deployable (last known good artifact)

## Cutover (blue/green)

1. Deploy Web app to production slot (green)
2. Route **10%** traffic to green; monitor `/health/ready`, errors, uploads
3. Increase to 100% when UAT signed off
4. Legacy redirects in `LegacyRouteRedirectMiddleware` handle bookmarked Angular URLs

## Rollback triggers

- Critical CMS data corruption
- Auth/session widespread failure
- SignalR/Blazor circuit outage blocking admins
- Upload path data loss

## Rollback steps (< 15 min)

1. Point reverse proxy default backend to **legacy Angular** public host
2. Point `/portal` (if separate) to legacy Angular admin or disable green portal route
3. Set `FeatureFlags:EnableLegacyCoexistence=true` if running both
4. Communicate window; investigate green logs (`PORTAL_EXCEPTION`, `SIGNALR`, `UPLOAD_FAIL` categories)
5. Fix forward; re-attempt cutover

## Coexistence

- Web app can run on new hostname (`marsad-new.example.com`) for UAT while legacy serves production
- Algolia index is shared — no dual-index needed
- API `AppSettings:ApiUrl` must resolve for media URLs and optional notification hub

## Post-stabilization

Follow `LEGACY_DECOMMISSION_CHECKLIST.md` after sign-off.
