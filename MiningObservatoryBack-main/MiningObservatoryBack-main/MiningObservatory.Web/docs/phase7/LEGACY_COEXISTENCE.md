# Legacy Coexistence During Cutover

## Running both stacks

| Layer | Legacy | New |
|-------|--------|-----|
| Public UI | Angular SPA / React | MVC `Areas/Public` |
| Portal CMS | Angular admin modules | Blazor `/portal/*` |
| API | `MiningObservatory.API` | Shared BLL/DAL (in-process in Web) |
| Auth | JWT + cookies (Angular) | Cookie Identity (`MiningObservatory.Auth`) |
| Search | Algolia InstantSearch (Angular) | MVC Search + suggest API |
| Uploads | API `wwwroot/uploads` | Web `wwwroot/uploads` — **must be same volume** if parallel |

## Feature flag

`FeatureFlags:EnableLegacyCoexistence=true` documents parallel operation; no code path is disabled automatically — use reverse proxy routing instead.

## Redirect layer

`LegacyRouteRedirectMiddleware` on **Web** handles bookmarked Angular URLs when traffic hits the new host. If traffic still hits Angular host, configure equivalent rules there during transition.

## Shared dependencies

- One SQL database
- One Algolia index
- JWT key must match between API and Web for optional notification hub bridge

## What not to run twice

- Two apps writing different `wwwroot/uploads` paths
- Two portal CMS sessions editing same entity without coordination
