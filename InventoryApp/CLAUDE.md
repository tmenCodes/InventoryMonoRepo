# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

```bash
npm start              # Dev server at http://localhost:4200 (hot reload)
ng build               # Production build → dist/
ng test                # Unit tests (Karma + Jasmine)
ng build && node dist/InventoryApp/server/server.mjs  # Build + run SSR
```

No lint command is configured.

## Architecture Overview

This is an Angular 20 **inventory management system** for departments (e.g., Chemistry) to track lab items, quantities, and events (received/used/adjusted). It uses standalone components (no NgModules), zoneless change detection, and Server-Side Rendering via Express.

### Backend Communication

The frontend talks to a C# REST API via `DataAccessService`. The API follows **HATEOAS** — responses include `links` arrays that the frontend follows for subsequent requests. Models implement `ILinkRetriever` (`getLinkFor(relationship, method?)`) to extract these URLs. The base URL comes from `environment.apiBaseUrl` (`src/environments/`): `environment.ts` (used by `ng serve`) points at `https://localhost:7241/api` for a locally running backend, `environment.prod.ts` (swapped in via `fileReplacements` on the `production` build config) points at `https://inventorymanagement.tonymdesigns.com/backend/api`.

For local development, `Department.getLoadingDefault()` returns a hardcoded Chemistry department with localhost-based HATEOAS links.

### State Management

Two primary services manage app state via RxJS observables:

- **`InventoryService`** — owns the selected department, items list, selected item, item events, and quantity projections. Exposes BehaviorSubjects/ReplaySubjects as public `$` observables. Call `initialize()` on app boot and `selectDepartment()` when the user switches departments.
- **`NotificationService`** — manages item quantity and expiration notifications per department.

Both services are provided at root and use `DataAccessService` for HTTP calls.

### Routing

```
''          → Home (dashboard with graphs)
'inventory' → Inventory (item list + detail)
'orders'    → Orders
'create'    → CreateItems
'modify'    → ModifyComponent
'login'     → Login
'archive'   → Archive
'**'        → redirects to Home
```

The root `App` component hosts `SideBar`, `SearchBar`, and `<router-outlet>`.

### Key Models

- **`Item`** — lab item with lotNumber, warning/critical thresholds, expirationDate, HATEOAS links
- **`Department`** — department with HATEOAS links for items and quantities
- **`ItemEvent`** — typed event (Received/Used/Adjusted) with per-type metadata; `EItemAdjustedReason` enum covers reasons like expiry, breakage, etc.
- **`ItemQuantityProjection`** — current quantity with warning/critical thresholds
- **`ItemNotificationProjection`** — notification with `NotificationTypes` enum (ItemExpired, ItemQuantityWarning, ItemQuantityCritical)
- **`HttpRequestState<T>`** — `{ isLoading, error?, value? }` used for async state in components

### SSR

`src/server.ts` is an Express app using `@angular/ssr`'s `AngularNodeAppEngine`. It serves the browser build as static files and falls back to Angular SSR. Runs on `PORT` env var or 4000. `src/start-server.js` is an alternative entry used for PM2 deployments.

### Configuration

- `app.config.ts` — `provideZonelessChangeDetection()`, `provideHttpClient(withFetch())`, client hydration with `withEventReplay()`
- Angular build uses Bootstrap 5 CSS/JS from `node_modules` (configured in `angular.json`)
- Assets served from `public/`
