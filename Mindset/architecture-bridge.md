# Architecture Bridge - Cross-Layer Integration

> Global orchestrator document. Defines how BE, FE, Mobile, and Docs stay synchronized.
> Read this BEFORE working in any layer. See also: ../../Mindset/agent-protocol.md

---

## 1. Layer Map

| Layer | Responsibility | Mindset |
|---|---|---|
| BE | API, business logic, data, auth | ../../BE/Mindset/rules.md, ../../BE/Mindset/api-contracts.md |
| FE | Web UI, state, routing | ../../FE/Mindset/rules.md, ../../FE/Mindset/integration.md |
| Mobile | Mobile UI, offline/sync | ../../Mobile/Mindset/rules.md, ../../Mobile/Mindset/integration.md |
| Docs | Contracts, ERDs, specs | ../../Docs/Mindset/rules.md |

All layers share one backend contract (OpenAPI) and one domain vocabulary (see section 6).

---

## 2. Communication Pattern

- Style: REST over HTTPS, JSON request/response.
- Base URL: `/api/v1` (versioned; bump only on breaking changes).
- Content-Type: `application/json`; UTF-8.
- Auth: Bearer JWT access token (short-lived) + refresh token (long-lived, rotated).
- All list endpoints: paginated (`page`, `pageSize`, max 100) with `meta` block.
- All responses wrapped in a standard envelope (see BE rules).

---

## 3. Authentication Token Strategy

### 3.1 Web (FE)
- Access token: kept in memory (not localStorage) to reduce XSS risk.
- Refresh token: httpOnly, Secure, SameSite cookie issued by BE.
- On 401: attempt refresh via cookie; if fails, redirect to login.

### 3.2 Mobile
- Access + refresh tokens: stored in OS secure storage (Keychain/Keystore) via secure-store.
- Attach access token as `Authorization: Bearer <token>`.
- On 401: refresh using stored refresh token; rotate and persist new pair.

### 3.3 Backend
- Issues both tokens on login; validates access token on every protected route.
- Refresh endpoint rotates refresh token (old one invalidated).
- RBAC enforced server-side on every endpoint (roles: Admin, Teacher, Student, Parent).

---

## 4. API Contract Synchronization

### 4.1 Source of Truth
- BE generates OpenAPI/Swagger from code (single source).
- `Docs/api/` holds the exported, versioned contract snapshot.
- FE and Mobile generate typed clients from the OpenAPI spec (or hand-map DTOs).

### 4.2 Change Protocol (when a BE DTO/endpoint changes)
1. Update BE code + validation.
2. Regenerate OpenAPI spec; commit snapshot to `Docs/api/`.
3. Update `Docs/Mindset/rules.md` templates if shape changed.
4. Regenerate FE/Mobile types (or update manual DTO maps).
5. Update FE/Mobile integration docs if behavior changed.
6. Add migration note in PR description (breaking vs non-breaking).
7. Bump API version only if breaking.

### 4.3 Non-Breaking vs Breaking
- Non-breaking: adding optional fields, new endpoints, new enum values (additive).
- Breaking: removing/renaming fields, changing types, changing auth, changing pagination shape.
- Breaking changes require version bump + migration guide + coordinated deploy.

---

## 5. Standard Response & Error Contract

### 5.1 Success
```
{
  "data": <T | T[]>,
  "meta": { "page", "pageSize", "total", "totalPages" }  // for lists
}
```

### 5.2 Error
```
{
  "error": {
    "code": "STUDENT_NOT_FOUND",
    "message": "Human-readable message",
    "details": { "field": "reason" },   // optional
    "traceId": "uuid"
  }
}
```
- HTTP status maps to error class (400/401/403/404/409/422/500).
- FE/Mobile map `code` to i18n messages; never parse `message` for logic.

---

## 6. Shared Domain Vocabulary

Keep these terms consistent across all layers (avoid synonyms):
- **User** = auth identity (login account).
- **Student** = person enrolled; has guardians.
- **Teacher** = staff who teach subjects/classes.
- **Class / Section** = grouping of students for a term.
- **Subject** = course taught.
- **Term / Academic Year** = time periods.
- **Enrollment** = student joined a class/section for a term.
- **Attendance Record** = presence per student per class per date.
- **Grade** = score for a subject/term.
- **Report Card** = aggregated grades per term.
- **Role** = Admin | Teacher | Student | Parent.

Use these exact names in DB columns, DTOs, API paths, and UI labels (localized separately).

---

## 7. Cross-Layer Dependency Rules

- BE owns data truth; FE/Mobile never compute authoritative totals (GPA, attendance %) client-side beyond display.
- FE/Mobile must not call DB directly; only via BE API.
- Shared types live in `packages/types` (if monorepo) or are regenerated.
- When a field is added to a BE entity, decide: API-exposed? FE-displayed? Mobile-displayed? Document in PR.
- Docs contract must be updated in the same PR as the BE change (no drift).

---

## 8. Sync Checklist (run on every cross-layer PR)

- [ ] BE DTO/schema updated.
- [ ] OpenAPI spec regenerated + committed to Docs.
- [ ] FE DTO/types updated.
- [ ] Mobile DTO/types updated.
- [ ] Docs endpoint spec updated.
- [ ] i18n keys added (FE/Mobile) if new user-facing strings.
- [ ] Breaking change? Version bumped + migration note.

---

## 9. References

- Global rules: ../../Mindset/rules.md
- Workflow: ../../Mindset/workflow.md
- Tech stack: ../../Mindset/tech-stack.md
- Roadmap: ../../Mindset/project-roadmap.md
- BE: ../../BE/Mindset/rules.md, ../../BE/Mindset/api-contracts.md
- FE: ../../FE/Mindset/rules.md, ../../FE/Mindset/integration.md
- Mobile: ../../Mobile/Mindset/rules.md, ../../Mobile/Mindset/integration.md
- Docs: ../../Docs/Mindset/rules.md

*Last updated: project kickoff. Revise via PR with team consensus.*
---

## 10. Multi-Tenancy (Hybrid Registration & Context Switching)

> See full business spec: ../../Docs/business/hybrid-tenant-auth.md

### 10.1 Strategy
- Shared DB with `tenant_id` column on tenant-scoped tables + global query filters (RLS optional). DB-per-tenant is an alternative if isolation demands grow.
- Every tenant-scoped request carries `tenant_id` in JWT claims (never trust client header alone; validate membership).
- Global (non-tenant) entities: User, Tenant, UserTenant, linking codes.

### 10.2 Identity & Auth Flow
- User identity is global; memberships are per-tenant (UserTenants: userId, tenantId, role).
- Registration: self / admin / institution (see business spec).
- Linking: secure codes (Student/Teacher/Parent) consumed to create membership.
- Login:
  - 1 membership -> issue scoped JWT (tenant_id + role).
  - >1 membership -> return tenant list; FE/Mobile show selector; user picks -> issue scoped JWT.
- Tenant switching -> new scoped JWT + refresh token rotation.

### 10.3 Cross-Layer Impact
- BE: UserTenants table, code services, scoped JWT, tenant query filters.
- FE/Mobile: tenant selector screen, active tenantId in state + `X-Tenant-Id` header (informational; BE validates via JWT).
- Docs: business spec is source of truth; update before coding.

### 10.4 References
- Business spec: ../../Docs/business/hybrid-tenant-auth.md
- BE auth: ../../BE/Mindset/auth-architecture.md
- FE state: ../../FE/Mindset/state-management.md

*Last updated: project kickoff. Revise via PR with team consensus.*
---

## 11. Adapted Patterns (from NearLearn Review)

> Concepts adapted (not code copied) from NearLearn into our stack. Full detail in ../../BE/Mindset/rules.md section 15.

- Automatic tenant isolation at repository/ORM layer (opt-out for global models).
- Permission RBAC with Redis cache-aside (tenant-scoped keys) + enum-driven seeding.
- Audit interceptor capturing user/tenant/action context.
- Standard pagination/filter/sort payload + response shape.
- Domain events published after commit; failures logged only.
- Self-service scoping (parent/student/teacher) enforced from day one.

### Anti-Patterns to Avoid (cross-cutting)
- No access-token-only auth; refresh token rotation mandatory.
- No mutable global auth state; use request-scoped context.
- No deferred self-service scoping.
- No swallowed exceptions; no unvalidated boundaries.
- No direct ORM access in services.

*Last updated: project kickoff. Revise via PR with team consensus.*