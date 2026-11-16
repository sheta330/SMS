# FE - Integration with BE (Angular)

> How the Angular frontend consumes the backend API, handles global errors, maps DTOs, and stays synchronized with the backend contract.
> Read with `./rules.md`, `./state-management.md`, `../../Mindset/architecture-bridge.md`, `../../Mindset/global-rules.md`.

---

## 1. API Client & Configuration

### 1.1 Base URL
- Base URL comes from the environment file (`src/environments/environment.ts`), never hardcoded.
- Development: `http://localhost:5000/api/v1`. Production: relative `/api/v1` (via `fileReplacements` in `angular.json`).
- All endpoints are versioned under `/api/v1`; bump only on breaking changes.

### 1.2 HTTP Client Setup
- Use Angular `HttpClient` configured in `app.config.ts` via `provideHttpClient(withInterceptors([...]))`.
- Functional interceptors live in `src/lib/` (e.g. `auth.interceptor.ts`). No class-based interceptors.
- All HTTP calls go through feature services; components never call `HttpClient` directly.

### 1.3 Request Interceptor (Auth + Multi-Tenancy)
- Attach `Authorization: Bearer <accessToken>` from in-memory auth state (Angular Signals / store).
- Inject `X-Tenant-Id: <activeTenantId>` header on every tenant-scoped request.
- Skip tenant header only for unscoped auth endpoints (`/auth/login`, `/auth/refresh`) where no tenant context exists yet.
- Never read tokens from `localStorage` for request attachment; access token lives in memory only.

### 1.4 Response Interceptor (401 / 403 / Errors)
- **401 Unauthorized:** attempt one refresh via `/auth/refresh` (refresh token sent automatically as HttpOnly cookie). On success, update in-memory access token and retry the original request once. On failure, clear auth state and redirect to `/login`.
- Guard against refresh storms: queue concurrent 401s behind a single in-flight refresh (use a shared observable/subject).
- **403 Access Denied:** surface as access-denied state (toast + optional redirect); do not retry.
- **4xx (other):** map to typed error and propagate to caller (service/hook) for field/global handling.
- **5xx / network:** retry idempotent GETs (limited, e.g. 1-2 retries with small backoff); show generic retry toast for mutations.

### 1.5 Timeout & Retry Policy
- Default request timeout: 15s (configure via `HttpClient` timeout or per-request).
- Retry only idempotent `GET` requests on network errors (max 2 retries).
- Mutations (`POST/PUT/PATCH/DELETE`) are never auto-retried.
- Cancel in-flight queries on tenant switch.

---

## 2. Type Generation & Contracts

### 2.1 Source of Truth
- Backend generates OpenAPI/Swagger; snapshot committed to `Docs/api/openapi.json`.
- FE types are generated from this spec; backend contract wins on any conflict.

### 2.2 Generation Automation
- Run type generation in CI on every PR touching `Docs/api/openapi.json`.
- Local regeneration command documented in `package.json` scripts (e.g. `npm run gen:api`).
- Generated files live in `src/types/api/` and are **committed to git** for diff visibility.

### 2.3 Usage
- Feature code imports generated types; manual view models must trace back to a generated type.
- Do not hand-edit generated files; regenerate instead.

---

## 3. DTO Mapping

### 3.1 Casing
- Backend sends `snake_case`; frontend consumes `camelCase`.
- Mapping happens in feature services via pure mapper functions (`mapXFromApi`, `mapXToApi`).

### 3.2 Boundaries
- Never mutate API responses inside components; map at the service boundary before returning to components/hooks.
- Keep mappers pure and unit-tested.
- View models (UI-specific shapes) are allowed but must be derived from generated DTO types.

---

## 4. Global Error Handling & Localization

### 4.1 Central Error Handler
- Single handler maps `error.code` -> i18n key `errors.<CODE>` (e.g. `errors.STUDENT_NOT_FOUND`).
- Never parse `error.message` for logic; use `error.code` only.
- Network/5xx -> generic retry toast; 401 -> refresh/logout flow; 403 -> access-denied screen.

### 4.2 Field-Level Errors
- `error.details` (object of field -> reason) is attached to forms via Angular Reactive Forms (`control.setErrors` / `FormGroup`).
- Inline messages render next to fields; global toast for non-field errors.

### 4.3 i18n Keys
- All user-facing strings externalized; error keys namespaced under `errors.*`.
- New backend error codes require new i18n keys in both `ar` and `en` before release.

---

## 5. Authentication & Multi-Tenancy Flow

### 5.1 Multi-Step Login
1. Submit credentials -> `POST /auth/login`.
2. If response has `requiresTenantSelection`:
   - Store `tenants` list; set `requiresTenantSelection = true`.
   - Render Tenant Selector screen.
3. User selects tenant -> `POST /auth/select-tenant { tenantId }`:
   - Store access token, `activeTenantId`, `activeRole`; clear selector state.
   - Redirect to dashboard.
4. Single membership: response includes token directly; skip selector.

### 5.2 Token Management
- Access token: in-memory only (Angular Signals store) — XSS safety.
- Refresh token: HttpOnly, Secure, SameSite cookie (BE-managed).
- Active tenant ID: global state + `localStorage` (for reload); re-validate on app load.

### 5.3 Tenant Switching
- `POST /auth/switch-tenant { tenantId }`.
- Update access token, `activeTenantId`, `activeRole`.
- Invalidate all TanStack Query caches (tenant-scoped) and cancel in-flight queries.
- Reset route to dashboard.

### 5.4 Logout / Cleanup
- Clear auth state, access token, tenant context, and query cache.
- Redirect to `/login`.

### 5.5 Error Code Mapping (Auth)
- `TENANT_SELECTION_REQUIRED` -> show tenant selector.
- `INVALID_TENANT` / `FORBIDDEN_TENANT` -> access-denied toast.
- `CODE_INVALID/EXPIRED/CONSUMED` -> linking screen errors.

---

## 6. Pagination, Filtering, and State Sync

### 6.1 URL-Driven State
- Use query params: `page`, `pageSize`, `sort`, `search`.
- Reflect filters/pagination in the URL for shareable links.
- TanStack Query key includes all params; invalidate on mutation.

### 6.2 Server State (TanStack Query)
- All server data fetched via TanStack Query in services/hooks; never duplicated in global store.
- Default stale time ~30s; refetch on mount/reconnect as needed.
- Mutations invalidate relevant query keys.

### 6.3 Client State (Signals)
- Local UI state uses component signals; global state uses root-provided signal stores.

---

## 7. Cross-Layer Synchronization

### 7.1 BE Contract Changes
When a BE DTO/endpoint changes:
1. Update BE code + validation.
2. Regenerate OpenAPI spec; commit snapshot to `Docs/api/`.
3. Regenerate FE types (`src/types/api/`).
4. Update manual DTO mappers and view models.
5. Update integration docs if behavior changed.
6. Add migration note in PR (breaking vs non-breaking).
7. Bump API version only if breaking.

### 7.2 Breaking vs Non-Breaking
- Non-breaking: adding optional fields, new endpoints, new enum values (additive).
- Breaking: removing/renaming fields, changing types, changing auth, changing pagination shape.
- Breaking changes require version bump + migration guide + coordinated deploy.

### 7.3 Enum Handling
- Handle unknown/new enum values gracefully (default fallback), never crash on unexpected values.

### 7.4 Drift Detection
- If FE references a field not in BE contract (or vice versa), flag as drift and align to BE.

### 7.5 Multi-Tenancy Cross-Layer
- BE validates tenant via JWT; `X-Tenant-Id` header is informational.
- Global (non-tenant) entities: User, Tenant, UserTenant, linking codes.
- Tenant-scoped: all domain data must carry `tenant_id`.

---

## 8. References
- BE rules: `../../BE/Mindset/rules.md`
- BE contracts: `../../BE/Mindset/api-contracts.md`
- Auth architecture: `../../BE/Mindset/auth-architecture.md`
- Global bridge: `../../Mindset/architecture-bridge.md`
- FE rules: `./rules.md`
- FE state: `./state-management.md`

*Last updated: Angular FE scaffold. Revise via PR with team consensus.*