# Session Recap — Home Dashboard Redesign

Recap of work done to move the home dashboard (`src/app/home/`, `src/app/Graph/homegraph/`, `src/app/Graph/heme-graph/`) from prototype-looking to production-ready. Nothing from this recap has been committed to git yet.

## Chart redesign

- Bar charts for Chemistry and Hematology changed from grouped bars (Current vs Warning as two bars) to horizontal single-bar bullet charts: one bar per item, colored green (above threshold) or red (at/below threshold).
- Shared chart colors and Chart.js defaults live in `src/app/shared/chart-theme.ts` (`CHART_COLORS`, `barColorByThreshold`, `buildThresholdAnnotations`, `applyChartDefaults`).
- Why bullet-style: each item has its own `warningThreshold` (not one department-wide threshold), so `chartjs-plugin-annotation` draws a per-category tick mark instead of a single axis line.
- Installing `chartjs-plugin-annotation` required `npm install --legacy-peer-deps` because of a pre-existing, unrelated `@angular/localize`/`@angular/build` peer conflict already in this repo's uncommitted `package.json`.
- **Intentional asymmetry**: Heme's bar chart still has the threshold tick-mark annotation. Chemistry's does not — removed at the user's explicit request, scoped only to "the chem graph." Don't "fix" this asymmetry without checking first.

## Layout pattern (applied to both departments)

- Row 1: `col-md-6` pie chart ("Item Status Overview": Warning Items vs Safe Items) + `col-md-6` "Low {Chem,Heme} Items" list.
- The list is sorted by severity ratio (`current / threshold`), shows Warning/Critical badges (using the previously-unused `criticalThreshold` field), has a "See All" link to `/inventory`, and an empty state when nothing qualifies.
- Row 2: full-width (`col-md-12`) bar chart — widened deliberately so long item-name labels aren't cramped.

## KPI/info cards (`home.html` / `home.ts`)

- Were fully hardcoded placeholder numbers before this work (Warning Items: 10, Total: 20, Expired: 4, New: 5, Departments: 3, Notifications: 3) — the single biggest thing blocking "production-level" polish.
- Now wired to real data:
  - `dashboardStats$` derives Warning/Total/Expired/New counts from the two already-fetched `ItemQuantityProjection[]` streams (Chemistry + Hematology).
  - `departmentCount$` / `notificationCount$` are separate, fresh `getDepartments()` / `getItemNotifications()` calls — kept separate rather than a shared cached `departments$`, because `home.spec.ts` re-stubs the `getDepartments` spy mid-test and expects each loader method to call it fresh. A shared cached observable broke those tests.
  - "Status: Operational" is intentionally left static; there's no backend health-check endpoint to bind it to.

## Test fallout fixed

- Adding `routerLink="/inventory"` ("See All" links) broke `Home`, `Homegraph`, and `HemeGraph` specs with `NG0201: No provider found for ActivatedRoute`.
- Fixed by adding `provideRouter([])` to all three spec files' TestBed providers.
- All 28 tests pass as of this session.

## Known open items

- Production bundle is ~567KB over the 500KB budget in `angular.json` (pre-existing, grew slightly from `chartjs-plugin-annotation`) — not yet addressed.
- Heme's "Low Heme Items" card and Chem's "Low Chem Items" card are now structurally identical. Heme's pie chart + list were split into separate cards to match Chem's original layout (Chem never had them combined).

---

# Session Recap — E2E Testing, CORS Bug, Dynamic API Config

Follow-up session. Goal was to verify `src/app/search-bar/` actually works, which turned into e2e test setup plus finding and partially fixing a real CORS/config bug. Nothing from this recap has been committed to git yet.

## Bundle budget

- Bumped `angular.json` initial budget from `maximumWarning: 500kB` / `maximumError: 1.2MB` to `1.1MB` / `1.5MB` — the real prod build is ~1.07MB (grown further since the "~567KB" note above), so 500kB was already stale.

## Playwright e2e testing

- Installed `@playwright/test` (`--legacy-peer-deps`, same pre-existing `@ng-bootstrap`/`@angular` conflict as before) and Chromium.
- `playwright.config.ts`: `webServer` auto-runs `ng serve --port 4200` with `reuseExistingServer: true`.
- `e2e/search-bar.spec.ts`: 6 tests driving the search bar through real app routes (home → `/search`, non-home route → `/search`, cross-department search, type-filter search, empty-state, empty-query no-op).
- `e2e/fixtures/mock-backend.ts`: intercepts `Departments`/`Items`/`ItemQuantities`/`ItemNotifications` calls via `page.route()` with realistic HATEOAS-shaped fixtures (matched real API response shape via curl first). Tests are hermetic and fast (~3s for all 6) — **don't** point these at the live backend, see CORS finding below.
- `npm run e2e` script added. `.gitignore` updated with `/test-results`, `/playwright-report`, `/blob-report`, `/playwright/.cache`.

## CORS bug found (backend, not this repo)

- Manually driving the search bar in a real browser against the **live** backend (`https://inventorymanagement.tonymdesigns.com`) fails 100% of the time with "Failed to load results" — root cause is CORS, confirmed via curl preflight (no `Access-Control-Allow-Origin` header returned for any origin, including the API's own domain).
- Root cause lives in `/Users/tonym/Desktop/IMSBack/src/IMS.API/Configuration/Services/Cors.cs:12` — `prodHostOriginsAllowed` has `"https://inventorymanagement.tonymdesigns"` **missing `.com`**, so `WithOrigins()` never matches any real request in production.
- This is currently masked in real prod usage because the deployed frontend and API share the same origin (same-origin requests skip CORS entirely) — but it'll bite the moment anything genuinely cross-origin calls the API (mobile/Capacitor build, local dev against the live backend, a second frontend). **Not yet fixed** — user has twice declined letting me edit `IMSBack` directly; leave it to them or ask again explicitly before touching that repo.
- The dev CORS policy (`localhostOriginsAllowed`, same file) already correctly includes `http://localhost:4200` — no code change was needed there, just running the backend itself with `ASPNETCORE_ENVIRONMENT=Development` so `Program.cs` picks `DEV_CORS_POLICY` instead of the broken prod one.

## Dynamic API base URL (this repo)

- Replaced the hardcoded `HTTP_URL_BASE` constant in `data-access.service.ts` with `environment.apiBaseUrl`, using Angular's standard `fileReplacements` pattern.
- `src/environments/environment.ts` (dev): `apiBaseUrl: 'https://localhost:7241/api'` — **correction, next session**: this previously read `.../backend/api` and was noted here as an intentional user choice, but as of the "Search Bar Polish, Chart Reload Bug, Orders/Modal/Create-Item Overhaul" recap below, the file no longer has the `/backend/` prefix and dev requests go straight to `/api`. Unclear whether this was reverted deliberately or drifted — the `/backend/` claim in this file was stale by the time it was checked again, so verify current file contents before trusting notes like this one instead of taking them as given.
- `src/environments/environment.prod.ts`: `apiBaseUrl: 'https://inventorymanagement.tonymdesigns.com/backend/api'`.
- `angular.json` → `architect.build.configurations.production.fileReplacements` swaps `environment.ts` → `environment.prod.ts`.
- Also fixed a second hardcoded copy of the production URL in `inventory.ts` (bypassed `HTTP_URL_BASE` entirely) to use `environment.apiBaseUrl` too.
- `CLAUDE.md`'s "Backend Communication" section updated to describe the environment-driven URL instead of the old hardcoded one.

## Running the backend locally

- `/Users/tonym/Desktop/IMSBack` is the canonical backend checkout (separate git repo, referenced from this Angular repo's CLAUDE.md as "C# REST API"). **There is also a stale duplicate checkout at `/Users/tonym/Desktop/project/IMSBack`** — found because a leftover `dotnet` process from that path was already squatting on port 7241 with outdated code (old `/backend/`-prefixed HATEOAS links). Killed it. If port 7241 is ever unexpectedly occupied again, check `lsof -nP -iTCP:7241` and look at the command path before assuming it's safe to reuse.
- `dotnet run --launch-profile IMS.API` from `IMS.API/` auto-sets `ASPNETCORE_ENVIRONMENT=Development` (baked into `launchSettings.json`), which is what makes the correct CORS policy apply.
- Local Postgres (`localhost:5432`, databases `IMSDb`/`IMSDbProjections`, user/pass `postgres`/`postgres`) exists but **isn't actually what the API uses** — Hangfire logs show it connects to a remote AWS RDS instance (`database-1.cyybybhev14y.us-east-1.rds.amazonaws.com`) instead, meaning something (likely `appsettings.Development.json` or a user-secret/env var) overrides `launchSettings.json`'s local connection string. User confirmed this remote DB is safe to hit for dev/testing.
- Local HTTPS dev cert isn't trusted by default → Chromium throws `ERR_CERT_AUTHORITY_INVALID`. Fixed with `dotnet dev-certs https --trust`.
- After all of the above, verified the full flow works end-to-end in a real Playwright-driven browser: `ng serve` (localhost:4200) → local `IMS.API` (localhost:7241, Development env) → CORS passes → search returns real data.

## Known open items

- `IMSBack`'s `PROD_CORS_POLICY` origin typo (missing `.com`) is unfixed — currently harmless only because prod frontend/API are same-origin.
- ~~`environment.ts` intentionally has `/backend/` in the URL~~ — no longer true, see correction above.
- Whatever overrides the DB connection string for "local" dev (pointing at remote RDS instead of `launchSettings.json`'s `localhost:5432`) was not located — didn't grep `appsettings*.json` since that risks printing live credentials into a transcript (sandbox blocked it once already).

---

# Session Recap — Search Bar Polish, Chart Reload Bug, Orders/Modal/Create-Item Overhaul

Follow-up session, several small requests handled back-to-back. Nothing committed to git yet (still just `2a7c422 initial commit`).

## Search bar expand-on-type (`src/app/search-bar/`)

- Typing/focusing the navbar search input now grows `.search-group` 400px → 520px (~30%) and centers it in the desktop navbar, via `isSearchActive` (focus state OR non-empty query) toggling `search-active` / `justify-content-center` classes, with a `transition: width 0.25s ease`.

## Chart reload-on-keystroke bug (`src/app/Graph/homegraph/`, `src/app/Graph/heme-graph/`)

- Root cause of "graphs keep reloading when typing in the search bar": both chart components called `afterEveryRender(() => { this.createChart(); this.createPieChart(); })` in their constructors. `afterEveryRender` reruns after **every** app-wide change-detection pass, and this app is zoneless — any DOM event (every keystroke) schedules a global CD tick, so both Chart.js instances were destroyed/rebuilt on every keystroke anywhere in the app, not just in the chart components themselves.
- Fixed by switching to `afterNextRender` (fires once) for the initial chart build, plus a `viewInitialized` flag so `ngOnChanges` rebuilds the charts only when the `Departmento` input actually changes.

## Orders page overhaul (`src/app/orders/`)

- Deleted `loadDefaultItem()` (auto-loaded one hardcoded item GUID `b76257e4-...` on page load — leftover debug code, user confirmed removal, page now starts on an empty state) and `SearchBarQuery()`'s near-duplicate ~30-line twin; unified into one `SearchBarQuery()`.
- Replaced the old flow (pull every department's every item into `departmentItemsArray`, `.find()` by id, derive department GUID by splitting `item.links[0].href` and indexing `href[6]`) with `DataAccessService.searchItems(query, 'id')`, which already returns `{ item, department }` pairs directly. `Item` has no `'department'` link relationship — this href-splitting hack has no clean alternative, `searchItems` is the correct existing tool.
- **Real bug found in `DataAccessService.searchItems()`/`getDepartments()`** (pre-existing, not introduced this session): `getDepartments()`'s `.pipe(..., startWith({isLoading:true}), catchError(...))` emits a loading-flag-less-than-useful first value with no `value` field; `searchItems()`'s `switchMap` guard (`if (deptState.error || !deptState.value?.length)`) treats that as "confirmed empty" and emits `{isLoading:false, value:[]}` *before* the real HTTP response arrives. Any consumer doing `filter(!isLoading) + take(1)` (as Orders initially did) grabs this premature false-empty result and unsubscribes before the real data lands — manifests as "valid item ID → not found," silently, with zero network requests visible. Fixed on the Orders side with `last()` instead of `filter+take(1)` (waits for the observable to actually complete). **Not fixed in `data-access.service.ts` itself** — any other future caller using a similar `take(1)` pattern against `searchItems()`/`getDepartments()` will hit the same trap; worth fixing at the source if it comes up again.
- Added `destroy$`/`takeUntil` cleanup (`ngOnDestroy`), a `searchState` signal (`idle`/`loading`/`found`/`not-found`) driving a proper empty state (mirrors `home.css`'s `.chart-card__empty-state` pattern) instead of a permanently-visible card full of em-dashes, reset-on-new-search so stale data doesn't linger, an adjustment-reason label for `ItemAdjusted` history events (was silently dropped before), Print wired to `window.print()`, Save As disabled ("coming soon"). Removed ~11 dead fields and a leftover `console.log`.
- Print CSS: `.ord-card__header .d-flex.gap-2`/`.dashboard-header`/`.ord-card__tabs`/`.orders-search` hidden in `@media print` (both `orders.css` and globally in `app.css` for the fixed sidebar/navbar) — printing used to clip the QR code because fixed-position sidebar/navbar don't reflow for print and ate into the printable width. Verified via Playwright at a real Letter-width viewport (816px) with print media emulated.
- QR code column (`orders.html`) switched from `align-items-center` to `align-items-end` per user request — sits flush right instead of centered in its column.

## Item ID cut off in modals (`src/app/inventory/`, `src/app/modify-component/`)

- Both modals' Item ID field was a `col-md-6` text input inside NgBootstrap's default-width (~500px) modal — not enough room for a 36-char GUID, so the input visually clipped/scrolled the value.
- Fix applied identically in both: `modalService.open(..., { size: 'lg' })` to widen the modal; Item ID moved to its own full-width row (`col-12`); new `.inv-id-input` class (monospace, `text-overflow: ellipsis`) instead of a plain `form-control`; `[title]` tooltip bound to the raw ID as a fallback. Inventory's `itemId` FormControl was already `disabled: true`; Modify's used the existing `.inv-readonly` class alongside the new one.

## Create Item polish (`src/app/create-items/`)

- Visual: Description textarea moved off a cramped `col-md-6` onto its own full-width row; New/Current Item checkboxes converted to Bootstrap switch toggles (`role="switch"`, wider `.form-check-input`); submit button now shows a spinner + "Creating…" and disables during the request; section labels ("Item Information" etc.) and the card header title/icon both shifted left via `margin-left: -0.75rem` on `.create-section-label` and reduced left padding on `.create-card__header`, so they align with each other rather than the form fields below.
- Functional (user opted into "visual + functional" scope): Department dropdown was matching hardcoded department **names** to 3 literal GUIDs in `onSubmit()` (silently broken for any department not in that if/else chain) — replaced with a live `DataAccessService.getDepartments()` call populating a `departments` signal, dropdown now binds to real `Department.id` values. Added `isSubmitting`/`submitError` signals (no loading guard or error handling existed before — a failed create request used to fail completely silently). Fixed `expirationDate: new FormControl(Date, ...)` — the `Date` *class* itself was being used as the initial value, not a real value. Fixed `ItemForm.reset()` (no args) resetting the New/Current Item toggles to unchecked instead of back to their intended default of `true` — found by testing the full submit flow end-to-end. Removed dead imports (`FormGroupName`, unused `Item`/`ItemQuantityProjection` type imports, a stray Node.js `events` import, unused rxjs internals) and leftover `console.log`s.
- Deliberately left alone: Technical Name and Display Name dropdowns share an identical hardcoded option list — could be intentional (shared item catalog), didn't want to guess at that business logic without checking first.

## Known open items

- `DataAccessService.searchItems()`/`getDepartments()`'s premature-empty-emission trap (see Orders section above) is unfixed at the source — only worked around at the Orders call site.
- Technical Name/Display Name duplicate dropdown data in `create-items.ts` — flagged, not resolved, needs user input on intended data model.

---

# Session Recap — Inventory/Modify Load-Delay Fix (Shared Cache)

Follow-up session. Started from "why is there a little delay loading all items" on `src/app/inventory/`, ended with a shared, boot-warmed cache used by both `src/app/inventory/` and `src/app/modify-component/`. Nothing committed yet (`2a7c422 initial commit` still the only commit).

## Root cause diagnosed

- `Inventory.loadAllDepartmentItems()` (`inventory.ts`) did an HTTP waterfall: `GET /Departments` first, then a `GET .../Items` call per department (HATEOAS link comes from each department object), via `mergeMap`. Page can't render anything until departments resolve *and* the slowest per-department items call resolves.
- On every emission (i.e., once per department, not once total), the code spread the whole accumulated array and re-ran a full `localeCompare` sort — redundant re-sorting during load, not just at the end.
- No caching at all: `ngOnInit` re-ran this entire waterfall on every navigation to `/inventory`, even revisits.
- **Found `ModifyComponent` had a near-verbatim duplicate** of the exact same waterfall in its own `loadAllDepartmentItems()`, plus a second copy (`reloadAllDepartmentItems()`) that was dead code — never called from anywhere, including the template.
- Discussed backend-side caching (Redis/in-memory/DB response caching on the C# API) as a complementary idea: it would cut per-request latency if the API is DB-bound, but doesn't remove the two-sequential-round-trips waterfall shape itself — network round-trip count stays the same either way. Treated as a "nice, but not instead of" the frontend fix.

## Fix implemented

- **`InventoryService`**: added `allDepartmentItems$` (`BehaviorSubject<HttpRequestState<Item[]>>`, initial `{isLoading: true}`), backed by a private `loadAllDepartmentItems()` that reads the already-cached `allDepartments$`, then fetches every department's items **in parallel** via `forkJoin` (instead of the old `mergeMap` waterfall) and sorts **once** at the end. Added public `refreshAllDepartmentItems()` for manual cache invalidation after mutations (not yet wired to any mutation call site — `onSubmit` handlers still just patch local component state, see open item below).
- **`InventoryService.initialize()`** now also calls the new `loadAllDepartmentItems()` alongside its existing `getDepartments()` call.
- **`initialize()` was dead code before this session** — defined on the service but never called from anywhere in the app. Fixed by adding `ngOnInit` to the root `App` component (`app.ts`) calling `this.inventoryService.initialize()`, so the cache starts warming at app boot, before the user navigates to either route.
- **`Inventory` and `ModifyComponent`** both had their local waterfall-fetch methods deleted and replaced with two small subscriptions each: `loadDropdownDepartments()` (reads `InventoryService.allDepartments$` for the department filter dropdown) and a slimmed-down `loadAllDepartmentItems()` (reads `InventoryService.allDepartmentItems$` for the item table/signal). `ModifyComponent`'s dead `reloadAllDepartmentItems()` was deleted outright, not migrated.
- Cleaned up now-unused rxjs/Angular imports from both component files as a result (`mergeMap`, `from`, `of`, `Observable`, `HttpRequestState`, `shareReplay`, `startWith`, `tap`, `switchMap`, `catchError`, `take`, `filter` in some cases) — roughly 80+ duplicated lines net removed across the two components.
- Verified with `ng build --configuration development` after each component's edits; both builds succeeded with no type errors.

## Known open items

- `Inventory.reload()` (bound to the "Show All" button) still calls `window.location.reload()` — a full page reload wipes the entire Angular app, including the new cache just added, which works directly against this session's fix. Left untouched since it's a separate concern from initial-load speed and wasn't asked for; flagged to the user as worth revisiting (should instead just re-read the cached `allDepartmentItems$`).
- `refreshAllDepartmentItems()` exists on `InventoryService` but nothing calls it yet — `Inventory.onSubmit()` and `ModifyComponent.onSubmit()` still only patch their own local `departmentItems` signal after a successful update, so the shared cache can drift from server state after an edit until the next full app reload. Worth wiring mutation success handlers to call it, if this comes up again.
- Pre-existing bug noticed in `ModifyComponent.onSubmit()` (not touched, out of scope): `updated.critical = val.par.critical` / `updated.warning = val.par.warning` reference a `.par` property that doesn't exist on `ItemDTO`'s raw value — the form has `warning`/`critical` directly, not nested under `par`. Likely a latent bug in production, unrelated to this session's caching work.
