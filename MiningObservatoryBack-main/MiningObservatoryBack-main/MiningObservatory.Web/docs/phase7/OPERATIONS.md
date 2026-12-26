# Operations Runbook — MiningObservatory.Web

## Required services

| Service | Purpose |
|---------|---------|
| SQL Server | Identity, CMS, notifications, all BLL data |
| MiningObservatory.Web | Public MVC + Portal Blazor |
| MiningObservatory.API (optional) | JWT notification hub, some static downloads if not inlined |
| Algolia | Public search index (synced on content publish via BLL) |
| SMTP | Password reset / notifications email |

## SQL dependencies

- Connection: `ConnectionStrings:DefaultConnection`
- EF Core `ApplicationContext` — migrations from DAL project
- Health check: `/health/ready` includes `database`

## Algolia

- Config: `AlgoliaConfig:AppId`, `SearchAPIKey`, `Index`
- Degraded health if keys missing — site still runs, search empty
- Index updates: BLL `MineralsService`, `StudyService`, etc. on publish

## SignalR

- Portal hub: `/hubs/portal-notifications` (cookie auth, same site)
- Optional API hub: `{ApiUrl}/hubs/notifications` (JWT via `PortalJwtBridgeService`)
- Requires WebSockets on reverse proxy
- Diagnostics: logs `SIGNALR` + `GET /qa/signalr` (staging)

## Upload storage

- Physical: `{WebRoot}/uploads/*` per `HelperFile.GetFolderPath`
- IIS/app pool identity needs **write** permission
- Health check `upload_storage` reports missing folders as Degraded
- Portal validation: `PortalUpload` limits in config

## Logging categories

| Prefix / Logger | Meaning |
|-----------------|---------|
| `AUDIT` | `AuditLogService` actions |
| `PORTAL_EXCEPTION` | Blazor/unhandled portal errors |
| `SIGNALR` | Hub connect/disconnect |
| `UPLOAD_FAIL` | Client-side validation failures |

## Monitoring endpoints

- `/health`, `/health/ready`, `/health/live`
- `/status` — operator dashboard

## Telemetry scaffold

Enable `ApplicationInsights:Enabled` and install package per `Phase7ServiceRegistration` comments when ready.
