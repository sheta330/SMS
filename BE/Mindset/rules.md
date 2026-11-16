# BE - Backend Rules & Standards (.NET)

> Layer-specific rules for ASP.NET Core / EF Core. Read with ../../Mindset/architecture-bridge.md and ../../Mindset/agent-protocol.md.

---

## 1. Stack

- Runtime: .NET 8 (LTS) / .NET 9
- Framework: ASP.NET Core Web API
- ORM: Entity Framework Core (Code-First)
- Database: PostgreSQL or SQL Server (configurable)
- Validation: FluentValidation (or DataAnnotations)
- Auth: JWT Bearer (access + refresh token rotation)
- Caching: Redis (StackExchange.Redis / IDistributedCache)
- Logging: Serilog / ILogger (structured)
- Docs: Swagger/OpenAPI

---

## 2. Architecture (Clean Architecture)

Projects (solution):
- `Domain`: entities, enums, value objects, domain exceptions. No dependencies.
- `Application`: use cases, service interfaces/implementations, Facades, DTOs, validators, repository interfaces.
- `Infrastructure`: EF Core DbContext, repository/UoW implementations, global query filters, interceptors, Redis, background jobs.
- `API`: thin controllers, middleware, auth, Swagger, response wrappers.

Dependency rule: API -> Application -> Domain; Infrastructure -> Application/Domain. Domain has no outward deps.

---

## 3. Architectural Patterns (MANDATORY)

### 3.1 Clean Architecture (Dependency Rule)
- API/Presentation: thin controllers. HTTP handling, parsing, routing, DTO validation, response wrapping. NO business logic.
- Application: core business rules, orchestration, transaction boundaries. Framework-agnostic where possible.
- Domain: entities, value objects, domain rules.
- Infrastructure: DB context, repos, external concerns.

### 3.2 Repository Pattern
- All data access behind repository interfaces (defined in Application).
- Services depend on interfaces (Dependency Inversion), never on DbContext/EF directly.
- Repositories: query/persist, tenant filters, data mapping. ZERO business logic.

### 3.3 Facade Pattern
- Use Facade services to orchestrate complex subsystems, multiple services, or multi-step workflows.
- Facade provides simplified unified interface; keeps controllers clean.

### 3.4 Mandatory Implementation Rules
- Constructor-based DI only (via built-in container). Never instantiate classes/repos inside business logic.
- DTOs + validation at boundary (FluentValidation/DataAnnotations). Never leak EF entities to client.
- Standard response wrapper + typed exceptions with stable error codes.
- Respect multi-tenancy filters, strict typing, conventions.

---

## 4. Folder/Project Structure

```
BE/
  SMS.sln
  src/
    Domain/
      Entities/
      Enums/
      ValueObjects/
      Exceptions/
    Application/
      Interfaces/
        Repositories/
      Services/
      Facades/
      DTOs/
      Validators/
    Infrastructure/
      Persistence/
        AppDbContext.cs
        Configurations/
        Migrations/
      Repositories/
      UnitOfWork/
      Filters/        # EF global query filters
      Interceptors/    # SaveChangesInterceptor (audit)
      Caching/         # Redis
      BackgroundJobs/
    API/
      Controllers/
      Middleware/
      Filters/         # auth/RBAC/tenant
      Extensions/
      Program.cs
  tests/
```

---

## 5. Validation & DTOs

- Validate ALL input at controller boundary via FluentValidation or DataAnnotations.
- DTOs are the contract: field names/types must match OpenAPI + FE/Mobile expectations.
- Separate Create/Update/Response DTOs; never leak DB entities.
- Sanitize strings (trim, normalize); enforce lengths/ranges.

---

## 6. Response Wrapper (FE/Mobile expect this)

Success (single): `{ "data": { ... } }`
Success (list): `{ "data": [ ... ], "meta": { "page", "pageSize", "total", "totalPages" } }`
Error: `{ "error": { "code": "ERROR_CODE", "message": "...", "details": {}, "traceId": "uuid" } }`

- Consistent across all endpoints. FE/Mobile map `code` to i18n.
- Implement via ActionFilter / middleware / base controller.

---

## 7. Error Handling

- Use typed exception classes with stable `code` (e.g., `STUDENT_NOT_FOUND`).
- Global exception handler (IExceptionHandler / middleware) maps to standard error shape + HTTP status.
- Never leak stack traces or internal details to clients.
- Log with context: operation, entity id, user id, traceId.

---

## 8. Database Patterns (EF Core)

- PostgreSQL or SQL Server; EF Core Code-First.
- Migrations committed and reviewed.
- Indexes on FKs and frequent filter columns.
- Parameterized queries via EF (no raw string concat; raw SQL only parameterized).
- Soft-delete where audit matters (`IsDeleted`); hard delete only where appropriate.
- Transactions for multi-write operations (UoW / DbContext transaction).
- Global query filters for tenant isolation and soft-delete.

---

## 9. Multi-Tenancy (BE Responsibilities)

> See ../../Docs/business/hybrid-tenant-auth.md and ../../Mindset/global-rules.md.

### 9.1 Data Models
- `User` (global): id, email, passwordHash, name, ...
- `Tenant`: id, name, slug, ...
- `UserTenant`: userId, tenantId, role (Admin/Teacher/Student/Parent), status.
- `LinkingCode`: codeHash, tenantId, role, expiresAt, consumedAt, createdBy.
- All domain tables carry `TenantId` (FK to Tenant).

### 9.2 Tenant Enforcement
- `ITenantContext` / `ICurrentUserService` via `IHttpContextAccessor` (request-scoped; never mutable singletons).
- EF Core Global Query Filters append `WHERE TenantId == current` for tenant-scoped entities.
- Global entities opt out (explicit allowlist / `[NotMapped]`-equivalent).
- On create, auto-stamp `TenantId` and audit columns.
- Reject requests where tenant context missing on tenant-scoped endpoints.

### 9.3 Login Flow & Claims
- Credentials validated against global User.
- Load UserTenants.
  - 0 memberships: deny (or allow institution creation flow).
  - 1 membership: issue scoped JWT {userId, tenantId, role} + refresh token.
  - >1: return `{ requiresTenantSelection: true, tenants: [...] }` (no scoped session).
- `POST /api/auth/select-tenant`: validates membership, issues scoped JWT + refresh.
- `POST /api/auth/switch-tenant`: same, for logged-in users.
- Refresh token rotation on refresh endpoint.

### 9.4 Auth Middleware
- JWT Bearer authentication; claims parsed into request-scoped context.
- Tenant resolution middleware extracts tenantId/role and binds to `ITenantContext`.
- Never swallow exceptions; log and handle via global handler.

### 9.5 Error Codes (contract)
- `INVALID_CREDENTIALS`, `TENANT_SELECTION_REQUIRED`, `INVALID_TENANT`, `CODE_INVALID`, `CODE_EXPIRED`, `CODE_CONSUMED`, `FORBIDDEN_TENANT`.

---

## 10. Security

- JWT access (short, ~15m) + refresh (long, rotated).
- Passwords: BCrypt/Argon2 (cost >= 12) or ASP.NET Core Identity password hasher.
- RBAC guards on every protected route; server-side authoritative.
- Permission-based: `[RequirePermission("PAGE","PRIV")]` attribute/filter.
- Rate limit auth + sensitive endpoints.
- CORS allowlist only.
- Security headers (HSTS, etc.).
- Audit log security events.
- Dependency audits in CI.

---

## 11. Performance

- No N+1: use `Include`/projection.
- Paginate all lists (default 20, max 100).
- Cache hot reads (Redis) where justified; invalidate on write.
- Async heavy work via background jobs (Hangfire/IHostedService).
- EF Core compiled queries for hot paths (optional).

---

## 12. API Versioning & Contracts

- Base path `/api/v1`.
- Breaking change -> new version + migration guide + coordinated deploy.
- OpenAPI/Swagger auto-generated; export snapshot to `Docs/api/`.
- See ../../BE/Mindset/api-contracts.md (create/update accordingly).

---

## 13. Testing

- Unit tests for services/utils (xUnit).
- Integration tests for endpoints (WebApplicationFactory) with test DB.
- Target: >= 80% services/utils.
- Mock external providers.

---

## 14. Adapted Patterns (from NearLearn Review) - .NET

> Concepts adapted (not code copied) from NearLearn into our .NET stack.

### 14.1 Automatic Tenant Isolation (Repository Level)
- Tenant-scoped models carry `TenantId`; global models opt out.
- Base repository / EF global query filters automatically append tenant filter.
- On create, auto-stamp `TenantId` and audit columns.
- Soft-delete applied by default in reads.

### 14.2 Permission-Based RBAC with Redis
- Permission codes derived from enums (Modules/Pages/Privileges).
- `RequirePermission` filter checks JWT role + cached permission set (Redis, tenant-scoped keys).
- Cache-aside: miss loads from DB; TTL 15 min.
- `InvalidateAsync(tenantId, userId)` called after any role/permission mutation.
- Redis failures log and fall back to DB.

### 14.3 Enum-Driven Seeding
- Modules/Pages/Privileges enums are single source of truth.
- On institution registration and startup sync (insert-only, per tenant).
- New tenants get default modules/pages/privileges + ADMIN grants via registration service.
- Existing tenants get new pages with zero grants.

### 14.4 Audit Interceptor & Context
- `SaveChangesInterceptor` captures mutations with user id, tenant id, action context.
- Writes to `AuditLog` table; failures logged but never fail main request.

### 14.5 Pagination & Dynamic Ordering
- Standard list payload: `{ page, pageSize, search, sort, filters }`.
- Response: `{ data, meta: { page, pageSize, total, totalPages } }`.
- Dynamic sort by property name (validated against allowlist).

### 14.6 Event Records After Commit
- Domain events published AFTER transaction commit.
- Publishing failures logged only; never fail already-committed request.

### 14.7 Self-Service Scoping (from day one)
- Parent endpoints filter by guardian linkage (only own children).
- Student endpoints filter by own record.
- Teacher endpoints filter by assigned classes/subjects.
- Enforced in repository/service layer, not just UI.

### 14.8 Anti-Patterns to Strictly Avoid
- NO access-token-only auth; enforce refresh token rotation.
- NO mutable global auth state; use request-scoped context (IHttpContextAccessor).
- NO deferred self-service scoping.
- NO swallowed exceptions; log with context.
- NO legacy structures, unvalidated boundaries, commented-out code.
- NO direct DbContext access in services; always via repository interfaces.
- NO mass-granting permissions in seeders.

---

## 15. Cross-Layer Notes

- FE/Mobile consume the response wrapper above; changes require contract sync.
- Error `code` values are part of the contract; renaming is breaking.
- See ../../Mindset/architecture-bridge.md section 5 and 11.

*Last updated: project kickoff. Revise via PR with team consensus.*