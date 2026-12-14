# Inventory Management System

A full-stack inventory management system for tracking lab supplies by department: stock levels, lot numbers, expiration dates, and reorder thresholds. The repository holds both apps:

| Folder | What it is | Stack |
| --- | --- | --- |
| [`IMSBack/`](IMSBack) | REST API | .NET 9, ASP.NET Core, EF Core, PostgreSQL, MediatR, Hangfire |
| [`InventoryApp/`](InventoryApp) | Web client | Angular 20 (SSR), Bootstrap 5, Chart.js |

Live demo: <http://inventorymanagement.tonymdesigns.com>

![Dashboard](InventoryApp/screenshot/home.png)

---

## Architecture

```
                    ┌──────────────────────────── Docker Compose ────────────────────────────┐
                    │                                                                        │
  Browser ──► nginx (80)     ──┬──  /          ──► angular-ssr  (Node/Express, :4000)        │
                    │          └──  /api/      ──► dotnet-api   (ASP.NET Core, :8080)        │
                    │                                   │                                    │
                    │                                   ▼                                    │
                    │                           postgres_server (:5432)                      │
                    │                             ├── IMSDb              (write side)        │
                    │                             └── IMSDbProjections   (read side)         │
                    └────────────────────────────────────────────────────────────────────────┘
```

nginx is the only public entry point. Requests to `/api/*` are proxied to the API unchanged, so the frontend calls `http://<host>/api/...`. nginx sends `X-Forwarded-Proto`, which the API uses to build its HATEOAS links. The stack currently serves HTTP only; see [Adding HTTPS later](#adding-https-later).

---

## Backend (`IMSBack/`)

An ASP.NET Core Web API built with **Clean Architecture** and **CQRS**, using **event sourcing** for stock changes.

### Projects

| Project | Responsibility |
| --- | --- |
| `IMS.Domain` | Entities (`Department`, `Item`, `Instrument`), value objects (`NameVO`, `LotNumberVO`, `ParVO`), item events and guard clauses. No framework dependencies. |
| `IMS.Application` | Use cases as MediatR commands/queries, projections, repository and service contracts, the Hangfire background job. |
| `IMS.Infrastructure` | EF Core `DbContext`s and repositories (Npgsql), Gmail sender (MailKit), barcode generator (ZXing + SkiaSharp). |
| `IMS.API` | Controllers, view models, HATEOAS link providers, CORS, Swagger, startup migrations and seeding. |
| `IMS.Tests` | NUnit unit tests and integration tests run against a real PostgreSQL via Testcontainers. |

### Event sourcing and projections

Item stock is never edited directly. Each change is recorded as an event:

- `ItemReceived` – stock arrives (with lot number and expiration date)
- `ItemUsed` – stock is consumed
- `ItemAdjusted` – manual correction with a reason

Events are stored in **IMSDb**. Read-optimized **projections** live in a separate **IMSDbProjections** database:

- **Item quantities** – current on-hand quantity per item
- **Item notifications** – `ItemExpired`, `ItemQuantityWarning`, `ItemQuantityCritical`

A **Hangfire** recurring job (`ExpirationExceededBackgroundJob`) runs daily, flags newly expired items and emails a summary. The Hangfire dashboard is served at `/hangfire`.

### API endpoints

| Method | Route | Description |
| --- | --- | --- |
| GET | `/api/Departments` | List departments |
| GET | `/api/Departments/{departmentId}` | Get one department |
| GET | `/api/Departments/{departmentId}/Items` | List items in a department |
| GET | `/api/Departments/{departmentId}/Items/{itemId}` | Get one item |
| POST | `/api/Departments/{departmentId}/Items/Create` | Create an item |
| PUT | `/api/Departments/{departmentId}/Items/Update` | Update an item |
| GET | `/api/Departments/{departmentId}/Items/{itemId}/events` | Event history for an item |
| POST | `/api/Departments/{departmentId}/Items/{itemId}/events` | Record a received/used/adjusted event |
| GET | `/api/Departments/{departmentId}/Items/{itemId}/barcode` | Barcode image for an item |
| GET | `/api/Departments/{departmentId}/Instruments` | List instruments |
| GET | `/api/Departments/{departmentId}/Instruments/{id}` | Get one instrument |
| GET | `/api/Departments/{departmentId}/ItemQuantities` | Quantity projections |
| POST | `/api/Departments/{departmentId}/ItemQuantities` | Rebuild quantity projections |
| GET | `/api/Departments/{departmentId}/ItemNotifications` | Expiration and low-stock notifications |

Swagger UI is available at `/swagger` when running in the `Development` environment.

### Database startup

On startup the API applies pending EF Core migrations to both databases and, if they are empty, seeds them from the SQL files in `IMS.API/SeedData/`.

---

## Frontend (`InventoryApp/`)

An Angular 20 app using standalone components and server-side rendering (`@angular/ssr` on Express).

### Pages

| Route | Page |
| --- | --- |
| `/` | Dashboard: stock overview and charts |
| `/inventory` | Browse and filter all items |
| `/orders` | Items below par level that need reordering |
| `/create` | Create a new item |
| `/modify` | Receive, use or adjust stock |
| `/recent` | Recent item activity |
| `/archive` | Archived items |
| `/search` | Search results |
| `/login` | Sign in |

### Structure

- `services/` – `DataAccessService`, `InventoryService`, `NotificationService` wrap all HTTP calls to the API
- `models/` – TypeScript interfaces mirroring the API view models
- `Graph/` – Chart.js dashboard charts
- `shared/` – navigation config, toast notifications, chart theme, shared styles

The API base URL is the `backend` constant in `src/app/shared/api.ts`.

| Updating an item | Order summary |
| --- | --- |
| ![Update](InventoryApp/screenshot/updates.png) | ![Orders](InventoryApp/screenshot/order.png) |

---

## Getting started

### Run everything with Docker

1. Install [Docker Desktop](https://www.docker.com/products/docker-desktop/).
2. Create your `.env` from the template and set a real password:

   ```bash
   cp .env.example .env
   ```

3. Start the stack:

   ```bash
   docker compose up --build
   ```

4. Open <http://localhost>. The API is reachable at <http://localhost/api/Departments>.

### Run the backend locally

Requirements: [.NET 9 SDK](https://dotnet.microsoft.com/download) and PostgreSQL.

```bash
cd IMSBack/src
export ConnectionStrings__IMSConnectionString="Host=localhost;Port=5432;Database=IMSDb;Username=postgres;Password=<password>"
export ConnectionStrings__IMSProjectionsConnectionString="Host=localhost;Port=5432;Database=IMSDbProjections;Username=postgres;Password=<password>"
dotnet run --project IMS.API
```

Migrations and seed data are applied automatically on startup. To add a migration, pass the context explicitly since there are two:

```bash
dotnet ef migrations add <Name> --context IMSDbContext --project IMS.Infrastructure --startup-project IMS.API
dotnet ef migrations add <Name> --context IMSDbProjectionsContext --project IMS.Infrastructure --startup-project IMS.API
```

Run the tests (integration tests need Docker running for Testcontainers):

```bash
dotnet test
```

### Run the frontend locally

Requirements: Node.js 20+.

```bash
cd InventoryApp
npm install
npm start          # http://localhost:4200
```

The `backend` constant in `src/app/shared/api.ts` is the relative path `/api` for every build. Under `npm start`, `proxy.conf.json` forwards `/api` to the API at `https://localhost:7241`, so run the backend locally first. In Docker, nginx routes `/api` to the API container.

Other scripts:

```bash
npm run build      # production build with SSR output in dist/
npm test           # unit tests (Karma + Jasmine)
npm run e2e        # end-to-end tests (Playwright)
```

---

## Adding HTTPS later

The stack is HTTP-only for now. When a domain certificate is available, keep `nginx.conf` as the local HTTP config and add a production layer on top:

1. **`nginx/prod.conf`**: on port 80, keep the `/.well-known/acme-challenge/` location and redirect everything else with `return 301 https://$host$request_uri;`. Add a `listen 443 ssl` server block with the Let's Encrypt certificate paths and the same `/` and `/api/` proxies.
2. **`docker-compose.prod.yml`**: override nginx to mount `nginx/prod.conf`, publish ports `80` and `443`, and mount the certificate volumes read-only. Add a `certbot` service with the certificate volume mounted read-write so it can renew. Run production with:

   ```bash
   docker compose -f docker-compose.yml -f docker-compose.prod.yml up -d
   ```

3. **`InventoryApp/src/app/shared/api.ts`**: point `backend` at the `https://` domain.
4. **`IMSBack/src/IMS.API/Configuration/Services/Cors.cs`**: check that `prodHostOriginsAllowed` lists the full `https://` origin, including `.com`.
