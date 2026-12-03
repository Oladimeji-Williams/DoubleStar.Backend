<div align="center">

# ⭐ DoubleStar
![CI](https://github.com/Oladimeji-Williams/DoubleStar.Backend/actions/workflows/ci.yml/badge.svg)


**A full-stack platform for a phone and gadget business: online store, repair tracking and staff back office.**

Modular-monolith **ASP.NET (.NET 10)** API · **Angular + Nx** frontends · **PostgreSQL** · deployed 100% on free tiers

![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![Angular](https://img.shields.io/badge/Angular-Nx-DD0031?logo=angular&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-Neon-4169E1?logo=postgresql&logoColor=white)
![SignalR](https://img.shields.io/badge/SignalR-realtime-512BD4)
![Docker](https://img.shields.io/badge/Docker-Render-2496ED?logo=docker&logoColor=white)
![Cloudflare Pages](https://img.shields.io/badge/Cloudflare-Pages-F38020?logo=cloudflare&logoColor=white)

[Live demo](#-live-demo) · [Architecture](#-architecture) · [Features](#-features) · [Getting started](#-getting-started) · [Deployment](#-deployment)

</div>

---

## 📖 About

DoubleStar is built for a business that **sells and repairs phones and electronic gadgets**. It gives customers a storefront and a way to request and follow repairs, and gives staff a back office to manage catalog, stock, sales, orders, repairs, payments and reviews.

I built it to demonstrate how I design and ship a real-world system end to end: a clean, modular backend, three purpose-built frontends, real integrations (payments, email, image hosting, social login) and a production deployment that costs nothing to run.

## 🌐 Live demo

| App | Purpose | Link |
|---|---|---|
| **Marketing site** | Public landing site | https://doublestar-marketing.pages.dev |
| **Customer app** | Shop, orders, repair requests, reviews | https://doublestar-customer.pages.dev |
| **Staff app** | Back office for staff and admins | https://doublestar-staff.pages.dev |
| **API** | REST + SignalR backend | https://doublestar-api.onrender.com/health |

> **⏱ First load can take up to a minute.** The API runs on a free Render instance that sleeps when idle. Open the API health link once to wake it, then use the apps normally.

**Demo accounts** (sandbox data only, payments run in test mode):

| Role | Email | Password |
|---|---|---|
| Staff / Admin | `<add-demo-staff-email>` | `<add-demo-password>` |
| Customer | `<add-demo-customer-email>` | `<add-demo-password>` |

## 📸 Screenshots

<!-- Replace with your own images, e.g. docs/screenshots/customer-home.png -->

| Customer app | Staff app |
|---|---|
| _add screenshot_ | _add screenshot_ |

## ✨ Features

**Customers**
- Browse the catalog of phones and gadgets
- Place orders and pay online (Paystack, test mode in the demo)
- Request a repair and follow its progress in real time
- Leave and read product reviews
- Sign up with email, or with Google, Facebook, LinkedIn and X (Twitter)
- Email confirmation and notifications

**Staff and admins**
- Manage products, categories and inventory
- Process sales and orders
- Manage the full repair lifecycle and update status live
- Review payments and customer feedback
- Role-based access control

**Platform**
- JWT access and refresh token authentication on ASP.NET Core Identity
- Real-time repair tracking with SignalR
- Cloudflare Turnstile bot protection
- Rate limiting, security headers and a strict CORS allow-list
- Global exception handling with RFC 7807 problem details
- Liveness and readiness health checks (`/health`, `/health/ready`)
- Image uploads through Cloudinary, transactional email through Resend

## 🏗 Architecture

The backend is a **modular monolith**: one deployable, but split into independent business modules with clear boundaries, each owning its own database schema and migrations. It keeps the simplicity of a single deployment while staying ready to extract modules into services later.

```mermaid
flowchart LR
    subgraph Browser
        M[Marketing site]
        C[Customer app]
        S[Staff app]
    end
    subgraph Cloudflare Pages
        M
        C
        S
    end
    M & C & S -- HTTPS / SignalR --> API
    subgraph Render["Render (Docker)"]
        API[ASP.NET API<br/>modular monolith]
    end
    API --> DB[(PostgreSQL<br/>Neon)]
    API --> PAY[Paystack]
    API --> IMG[Cloudinary]
    API --> MAIL[Resend]
```

### Backend modules

| Module | Responsibility |
|---|---|
| **Identity** | Users, roles, login, tokens, social sign-in |
| **Customers** | Customer profiles |
| **Catalog** | Products and categories |
| **Inventory** | Stock levels |
| **Sales** | In-store and direct sales |
| **Orders** | Online orders |
| **Repairs** | Repair requests and lifecycle, live tracking hub |
| **Payments** | Payment processing and records |
| **Notifications** | Email and SMS messaging |
| **Reviews** | Product and service reviews |
| **Reporting** | Business reporting |

Shared building blocks (`SharedKernel`, `BuildingBlocks.Application`, `BuildingBlocks.Infrastructure`) hold cross-cutting abstractions, so modules stay decoupled from each other.

### Repository layout

```
DoubleStar.Backend/
├── src/
│   ├── Host/DoubleStar.API/          # Composition root, controllers, hubs, middleware
│   ├── BuildingBlocks/               # SharedKernel, Application, Infrastructure
│   └── Modules/<Module>/             # One folder per module, with its own persistence
├── tests/                            # Unit and integration tests
├── Dockerfile
└── global.json

DoubleStar.Frontend/                  # Nx workspace
├── apps/
│   ├── doublestar-staff/             # Back office
│   ├── doublestar-customer/          # Shop
│   └── doublestar-marketing/         # Public site
└── libs/                             # Shared UI and logic
```

## 🧰 Tech stack

| Layer | Technology |
|---|---|
| Backend | C#, ASP.NET Core (.NET 10), EF Core, ASP.NET Core Identity, SignalR |
| Database | PostgreSQL (one schema per module) |
| Frontend | Angular, TypeScript, Nx monorepo, Tailwind CSS |
| Integrations | Paystack, Cloudinary, Resend, Termii (SMS), Cloudflare Turnstile |
| Auth | JWT + refresh tokens, Google / Facebook / LinkedIn / X sign-in |
| Hosting | Render (API, Docker), Cloudflare Pages (frontends), Neon (database) |

## 🚀 Getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org) (LTS) and npm
- PostgreSQL 15+ running locally (or a free [Neon](https://neon.tech) database)
- Docker (optional, for running the container locally)

### 1. Backend

```bash
git clone https://github.com/Oladimeji-Williams/DoubleStar.Backend.git
cd DoubleStar.Backend

cp .env.example .env        # then fill in your own values
```

Create the database schemas by applying each module's migrations:

```bash
for ctx in ApplicationIdentityDbContext CustomersDbContext CatalogDbContext \
           InventoryDbContext SalesDbContext RepairsDbContext PaymentsDbContext \
           NotificationsDbContext ReviewsDbContext OrdersDbContext; do
  dotnet ef database update --context $ctx --project src/Host/DoubleStar.API
done
```

Run the API:

```bash
dotnet run --project src/Host/DoubleStar.API
```

On startup the API seeds the roles and the admin user from `Admin__Email` and `Admin__Password`. You can also set `Database__MigrateOnStartup=true` to apply migrations automatically, or run `dotnet DoubleStar.API.dll --migrate-only` in a deploy pipeline.

### 2. Frontend

```bash
git clone https://github.com/Oladimeji-Williams/DoubleStar.Frontend.git
cd DoubleStar.Frontend
npm install

npx nx serve doublestar-staff       # http://localhost:4200
npx nx serve doublestar-customer    # http://localhost:4201
npx nx serve doublestar-marketing   # http://localhost:4202
```

Development builds point at the API on `http://localhost:5138/api/v1`. Production values live in each app's `src/environments/environment.ts`.

### Configuration

All backend settings are read from environment variables (ASP.NET maps `__` to a nested section). **Never commit your `.env` file.**

| Variable | Purpose |
|---|---|
| `ConnectionStrings__DefaultConnection` | PostgreSQL connection string |
| `Jwt__SecretKey`, `Jwt__Issuer`, `Jwt__Audience` | Token signing and validation |
| `Admin__Email`, `Admin__Password` | Seeded admin account |
| `Cors__AllowedOrigins__0..N` | Allowed frontend origins |
| `Frontend__BaseUrl`, `Frontend__CustomerAppUrl` | Links used in emails and redirects |
| `Cloudinary__CloudName`, `__ApiKey`, `__ApiSecret` | Image hosting |
| `Email__ApiKey`, `Email__FromAddress` | Resend email |
| `Paystack__SecretKey` | Payments |
| `Turnstile__SiteKey`, `Turnstile__SecretKey` | Bot protection |
| `Authentication__<Provider>__ClientId/ClientSecret` | Social sign-in (optional) |
| `Database__MigrateOnStartup` | Apply migrations when the API starts |

## ☁️ Deployment

The whole stack runs on free tiers.

| Part | Platform | How |
|---|---|---|
| Database | **Neon** (PostgreSQL) | Create a project, apply the migrations |
| API | **Render** (Docker web service) | Connect the repo, set environment variables, health check path `/health` |
| Frontends | **Cloudflare Pages** | Build each app, then `wrangler pages deploy` |

**API.** The `Dockerfile` builds with the .NET 10 SDK image and runs on the ASP.NET runtime image. The app listens on the `PORT` Render provides, and `ASPNETCORE_FORWARDEDHEADERS_ENABLED=true` makes it trust Render's HTTPS proxy.

**Frontends.** Each app is built as a static site, and a `_redirects` file (`/* /index.html 200`) enables Angular routing.

```bash
npx nx build doublestar-staff --configuration=production
echo '/* /index.html 200' > dist/apps/doublestar-staff/browser/_redirects
npx wrangler pages deploy dist/apps/doublestar-staff/browser \
  --project-name doublestar-staff --branch main
```

### Free-tier trade-offs

- The API sleeps after about 15 minutes idle, so the first request is slow.
- Render's disk is ephemeral, so uploads go to Cloudinary instead of the local disk.
- The demo uses test keys for payments and Turnstile, and Resend's sandbox sender.

## 🔒 Security

- Secrets live in environment variables, never in the repository
- JWT access tokens with short lifetimes plus refresh tokens
- Strict CORS allow-list, security headers, rate limiting and bot protection on public forms
- HTTPS enforced at the edge, with HSTS in production

## 🗺 Roadmap

- [ ] Add screenshots and a short demo video
- [ ] CI pipeline (build, test, deploy) with GitHub Actions
- [ ] Persist data-protection keys so cookie sessions survive restarts
- [ ] Verified sending domain for transactional email
- [ ] Observability: structured logs and metrics dashboards

## 👤 Author

**Oladimeji Williams**
Software engineer and data analytics professional, with a focus on digital transformation and data-driven systems.


- GitHub: [@Oladimeji-Williams](https://github.com/Oladimeji-Williams)
- LinkedIn: [@Oladimeji-Williams](https://linkedin.com/in/williamsoladimeji)
- Email: [oladimejiwilliams@outlook.com](mailto:oladimejiwilliams@outlook.com)

---

<div align="center">

If you like this project, a ⭐ on the repo is appreciated.

</div>
