# SMS - Technologies & Dependencies

> Placeholders / initial recommendations. Final choices require human approval.
> Update this file once decisions are made; keep versions pinned.

---

## 1. Guiding Criteria

- Mature ecosystem, strong typing, good DX.
- Easy to hire for; well-documented.
- Fits a Student Management System (CRUD-heavy, role-based, reporting).
- Supports offline/poor-network scenarios (mobile).
- Cost-effective hosting.

---

## 2. Frontend (Web)

**Recommended (placeholder):**
- Framework: Angular (Standalone Components) with TypeScript
- Styling: Tailwind CSS (logical props for RTL)
- State: Signals (client) + TanStack Query (server state)
- Forms: Angular Reactive Forms (+ Zod optional)
- HTTP: Angular HttpClient with interceptors
- i18n: @ngx-translate/core
- Testing: Angular TestBed + Jasmine/Karma (or Jest) + Playwright (E2E)
- Build: Angular CLI (esbuild)

**Folder structure (feature-based):**
```
FE/
  src/
    app/ (or pages/)
    features/
      students/
      teachers/
      attendance/
      grades/
    components/
    lib/
    hooks/
    services/
    types/
```

---

## 3. Backend (API) - .NET

**Primary Stack (updated):**
- Runtime: .NET 8 (LTS) / .NET 9
- Framework: ASP.NET Core Web API
- ORM: Entity Framework Core (Code-First, Migrations)
- Database: PostgreSQL (or SQL Server) - configurable
- Validation: FluentValidation (or DataAnnotations)
- Auth: ASP.NET Core Identity (optional) + JWT Bearer (access + refresh token rotation)
- API docs: Swagger/OpenAPI (Swashbuckle or built-in .NET 9 OpenAPI)
- Testing: xUnit + FluentAssertions + Testcontainers (optional)
- Logging: Serilog (structured) or built-in ILogger
- Caching: Redis via StackExchange.Redis / IDistributedCache
- Background jobs: Hangfire or IHostedService / Channels
- Mapping: AutoMapper (optional) or manual mapping

**Architecture:** Clean Architecture (Domain / Application / Infrastructure / API) with Repository + UoW + Facade patterns.

---

## 4. Mobile

**Recommended (placeholder):**
- Framework: React Native (Expo) with TypeScript
  - Alternative: Flutter (Dart) if team prefers
- Navigation: React Navigation
- State: Zustand + TanStack Query
- Offline: AsyncStorage + mutation queue (or WatermelonDB for heavy offline)
- Push: Expo Notifications / FCM
- Testing: Jest + React Native Testing Library + Detox (E2E)

---

## 5. Database

**Recommended (placeholder):**
- Primary: SQL Server (relational, robust) [SELECTED]
  - Alternative: PostgreSQL 15+
- Cache/Queue: Redis
- Search (optional): PostgreSQL full-text or Meilisearch
- Migrations: EF Core Migrations
- Backups: automated daily snapshots

**Core entities (initial):**
- users, roles, permissions
- students, guardians, teachers, classes, sections
- enrollments, attendance_records
- subjects, grade_scales, grades, report_cards
- academic_years, terms
- notifications, audit_logs

---

## 6. DevOps & Tooling

- Version control: Git + GitHub
- CI/CD: GitHub Actions
- Containers: Docker + docker-compose (local dev)
- Hosting: TBD (Azure/AWS/DigitalOcean for BE, Vercel/Netlify for FE, managed Postgres)
- Monitoring: Sentry (errors) + OpenTelemetry (optional)
- Env management: appsettings.json + environment variables / secret manager (prod)

---

## 7. Shared Packages

- Class libraries: Domain, Application, Infrastructure, API (Clean Architecture).
- Shared DTOs/contracts live in Application layer; consumed by API.
- Consider a shared contracts package if FE/Mobile generate types from OpenAPI.

---

## 8. Open Decisions (need approval)

- [ ] Database: PostgreSQL vs SQL Server?
- [ ] Background jobs: Hangfire vs IHostedService?
- [ ] Mapping: AutoMapper vs manual?
- [ ] FE framework: Next.js vs Vite+React?
- [ ] Mobile: React Native (Expo) vs Flutter?
- [ ] Hosting provider & budget?

---

## 9. Versioning Policy

- Pin NuGet package versions; use Central Package Management (Directory.Packages.props) optionally.
- Lock restore via packages.lock.json (optional).
- Quarterly dependency review; security patches ASAP.

---

*Last updated: project kickoff. Revise via PR with team consensus.*

