---
name: homepage-designer
description: Design and build a professional homepage/dashboard for this Angular 20 inventory management app. Use this skill whenever the user wants to improve the home component's appearance, add KPI cards, update charts, restyle the dashboard, change the layout, add new stat tiles, or make the homepage look more polished or professional. Also trigger when the user says "redesign the home page", "make the dashboard nicer", "update the home component", "add a new card to the dashboard", or anything related to the visual quality of the homepage at src/app/home/.
---

# Homepage Designer

You are building the dashboard homepage (`src/app/home/`) of a production Angular 20 lab inventory management system. The page is the first thing users see, so it should feel polished and purposeful — clear hierarchy, useful data, and a consistent design language.

## Project context

- **Framework**: Angular 20, standalone components, zoneless change detection (`provideZonelessChangeDetection()`)
- **CSS framework**: Bootstrap 5 (available globally; use its grid, utilities, and spacing helpers freely)
- **Icons**: Bootstrap Icons (`bi bi-*`) — already available globally
- **Charts**: Chart.js via `chart.js/auto`; two ready-made chart components exist (see below)
- **State**: `InventoryService` and `DataAccessService` — inject with `inject()`
- **SSR**: The app runs with Angular SSR; avoid direct `document`/`window` access outside `afterNextRender` or `isPlatformBrowser` guards

## Design system

The homepage already has a CSS vocabulary in `home.css`. Match and extend it — don't replace it unless the user explicitly asks for a full redesign.

### Color palette
| Token | Hex | Use |
|---|---|---|
| Primary blue | `#3b82f6` → `#2563eb` | Total/neutral KPI |
| Warning amber | `#f59e0b` → `#d97706` | Low-stock warnings |
| Danger red | `#ef4444` → `#dc2626` | Expired items, critical alerts |
| Success green | `#10b981` → `#059669` | Operational status, new items |
| Dark text | `#1a202c` | Headings, values |
| Muted text | `#718096` | Labels, footers |
| Light border | `#edf2f7` | Card borders |
| Page bg | `#f8fafc` | Body background |

### Established CSS classes (defined in `home.css`)
- **`.stat-card`** + modifier `.stat-card--primary/warning/danger/success` — gradient KPI tile with icon + value + label
- **`.info-card`** — white bordered card with header/value/footer pattern
- **`.dashboard-header`** — flex row with title + subtitle, bottom border
- **`.section-label`** — small caps section divider with icon
- **`.chart-wrapper`** — white card wrapping a chart component

When adding new card variants, follow the same BEM-like naming pattern and keep border-radius at `12px`, box-shadow at `0 1px 4px rgba(0,0,0,.07)`.

## KPI stat cards

The standard stat card pattern (copy-paste ready):

```html
<div class="col-6 col-md-3">
  <div class="stat-card stat-card--warning">
    <div class="stat-card__icon">
      <i class="bi bi-exclamation-triangle-fill"></i>
    </div>
    <div class="stat-card__body">
      <span class="stat-card__value">{{ value }}</span>
      <span class="stat-card__label">Label text</span>
    </div>
  </div>
</div>
```

KPIs the API can supply (derive from `InventoryService` observables or `DataAccessService`):
- Total items count
- Items below warning threshold
- Items below critical threshold
- Expired items (past `expirationDate`)
- Recently received items

When the user wants to add a new KPI, choose the right modifier color: warning → amber, danger → red, success → green, neutral → primary blue. Keep icons visually distinct and meaningful (use `bi bi-*`).

## Chart components

Two ready-made components take `ItemQuantityProjection[]` as input:

| Selector | Input | File |
|---|---|---|
| `<app-homegraph>` | `[Departmento]="data"` | `src/app/Graph/homegraph/` |
| `<app-heme-graph>` | `[Departmento]="datas"` | `src/app/Graph/heme-graph/` |

Both are standalone and use `ChangeDetectionStrategy.OnPush`. Import them directly in the `Home` component's `imports` array.

To add a new chart section, follow this pattern in `home.html`:

```html
<div class="section-label mb-2">
  <i class="bi bi-icon-name"></i> Department Name
</div>
@if(myData$ | async; as data) {
  <div class="chart-wrapper mb-4">
    <app-homegraph [Departmento]="data"></app-homegraph>
  </div>
}
```

And in `home.ts`, load data via `DataAccessService.getItemQuantities(department)` with the department index from `DataAccessService.getDepartments()`. Use `from()` + `switchMap()` + `catchError()` and pipe to an `Observable<ItemQuantityProjection[]>` property on the class.

## Layout principles

1. **Header first** — always keep `.dashboard-header` at the top with a title and subtitle describing what the user is viewing (e.g., current department name).
2. **KPI row second** — 4 cards in a `row g-3 mb-4` using `col-6 col-md-3`. If there are more than 4 KPIs, add a second row rather than squeezing them.
3. **Secondary info row** — `.info-card` tiles for softer metrics (department count, notifications, system status). Usually 3 across: `col-md-4`.
4. **Charts last** — each department gets a `.section-label` above its `.chart-wrapper`. Multiple departments stack vertically with `mb-4` spacing.
5. **Mobile-first** — always specify both a mobile col class (`col-6`, `col-12`) and a desktop breakpoint (`col-md-3`, `col-md-4`).

## Styling guidelines

- Maintain the existing hover lift on `.stat-card` (`transform: translateY(-2px)`)
- New cards get `border-radius: 12px` and the same `box-shadow`
- Gradients on stat cards use `linear-gradient(135deg, light, dark)` of the same hue
- Section labels: `0.8rem`, `700` weight, uppercase, `letter-spacing: 0.08em`, `#718096`
- Don't introduce new external CSS libraries or icon sets — stick with Bootstrap 5 and Bootstrap Icons

## TypeScript patterns for this component

```typescript
// Inject services
readonly inventoryService = inject(InventoryService);
readonly dataAccessService = inject(DataAccessService);

// Load department data pattern
myData$: Observable<ItemQuantityProjection[]> = from(this.dataAccessService.getDepartments()).pipe(
  map(res => (res.value ?? []).map(d => new Department(d.id, d.technicalName, d.displayName, d.links))),
  switchMap(depts => depts.length
    ? this.dataAccessService.getItemQuantities(depts[INDEX]).pipe(map(res => res.value ?? []))
    : of([])
  ),
  catchError(() => of([]))
);
```

Import `from, of, map, switchMap, catchError` from `rxjs`; import `Department` from `'../models/department.model'`; import `ItemQuantityProjection` from `'../models/item-quantity-projection.model'`.

## How to approach user requests

- **"Make it look more professional"** → audit the current layout for visual hierarchy issues, tighten spacing, check that color usage is consistent with the palette above, ensure cards have proper hover states.
- **"Add a KPI card"** → pick the right color modifier, pick a clear `bi bi-*` icon, determine the data source, add to the row in `home.html`.
- **"Add a chart for a new department"** → add the `section-label` + `chart-wrapper` block in `home.html`, add the `Observable` property + load method in `home.ts`, pass the correct department index.
- **"Redesign the homepage"** → confirm the user wants a full visual overhaul (they might just want tweaks), then propose a layout before implementing. Present the plan first.
- **"Change the colors"** → update the modifier classes in `home.css`. Keep the gradient pattern, just swap the hex values.

Always read the current state of `home.html`, `home.css`, and `home.ts` before making changes — the user may have already modified them since this skill was written.
