# BE - API Contracts & Versioning

> Rules for exposing endpoints and keeping Swagger/OpenAPI synced with Docs/.

---

## 1. Endpoint Conventions

- Base path: `/api/v1`.
- Resource nouns, plural, kebab-case: `/api/v1/students`, `/api/v1/attendance-records`.
- Nested resources only when ownership is clear: `/api/v1/classes/:classId/students`.
- HTTP verbs: GET (read), POST (create), PATCH (partial update), PUT (full replace, rare), DELETE.
- Status codes: 200 (ok), 201 (created), 204 (no content), 400/401/403/404/409/422/500.

---

## 2. Request/Response Rules

- All inputs validated via DTO; reject unknown fields (whitelist).
- Query params for filtering/sorting/pagination: `?page=1&pageSize=20&sort=createdAt:desc&search=...`.
- Date/time: ISO 8601 UTC (`2026-11-14T10:00:00Z`).
- IDs: UUID (or stable string). Never expose internal numeric PKs if avoidable.
- Booleans as true/false (not 0/1).

---

## 3. Versioning Policy

- Version in URL path (`/api/v1`).
- Non-breaking (additive): no version bump; keep backward compat.
- Breaking: bump to `/api/v2`, keep v1 deprecated with sunset header, provide migration guide.
- Never remove a field without deprecation period.

---

## 4. OpenAPI / Swagger Sync

- Generate spec from code (decorators/schemas) - single source of truth.
- Every endpoint must have: summary, tags, request/response schemas, status codes, auth requirement.
- Export JSON/YAML snapshot to `Docs/api/openapi.json` on release (and on contract-changing PRs).
- FE/Mobile regenerate types from this snapshot.

---

## 5. Contract Change Protocol

When changing an endpoint/DTO:
1. Update BE code + DTO.
2. Regenerate OpenAPI; review diff.
3. Update `Docs/api/` snapshot.
4. Update `Docs/Mindset/rules.md` templates if shape changed.
5. Update FE DTO/types + FE integration doc.
6. Update Mobile DTO/types + Mobile integration doc.
7. Note breaking/non-breaking in PR.

See ../../Mindset/architecture-bridge.md section 4.

---

## 6. Security in Contracts

- Mark endpoints requiring auth (security scheme).
- Document required role(s) per endpoint.
- Public endpoints explicitly marked `security: []`.

---

## 7. Documentation Ownership

- BE owns endpoint definitions; Docs owns the published contract snapshot + human-readable specs.
- Discrepancy between code and Docs = bug; fix in same PR.

---

## 8. Auth Endpoint Contracts

| Method | Endpoint | Auth | Description | Success | Error Codes |
|---|---|---|---|---|---|
| POST | `/api/v1/auth/register` | Public | Self-registration (Student/Teacher/Parent) | 200 `{data}` | `EMAIL_ALREADY_EXIST` |
| POST | `/api/v1/auth/register-institution` | Public | Create tenant + admin user, issue tokens | 201 `{data}` | `TENANT_SLUG_EXISTS`, `EMAIL_ALREADY_EXIST`, `VALIDATION_ERROR` |
| POST | `/api/v1/auth/login` | Public | Authenticate; returns scoped JWT or tenant-selection list | 200 `{data}` | `INVALID_CREDENTIALS`, `NO_TENANT_MEMBERSHIP` |
| POST | `/api/v1/auth/select-tenant` | Selection token | Select tenant from multi-tenant list | 200 `{data}` | `INVALID_SELECTION_TOKEN`, `INVALID_TENANT` |
| POST | `/api/v1/auth/switch-tenant` | Bearer | Switch active tenant context | 200 `{data}` | `INVALID_TENANT` |
| POST | `/api/v1/auth/refresh` | Public (refresh token) | Rotate access + refresh tokens | 200 `{data}` | `INVALID_REFRESH_TOKEN`, `REFRESH_TOKEN_REUSED`, `REFRESH_TOKEN_EXPIRED` |
| POST | `/api/v1/auth/link-code` | Public (email/password/code) | Consume linking code, attach user to tenant | 200 `{data}` | `INVALID_CREDENTIALS`, `CODE_INVALID`, `CODE_EXPIRED`, `CODE_CONSUMED`, `ALREADY_MEMBER` |
| POST | `/api/v1/tenants/{tenantId}/users` | Bearer (Admin) | Admin creates/links user to tenant | 200 `{data}` | `FORBIDDEN_TENANT`, `EMAIL_ALREADY_EXIST` |
| POST | `/api/v1/tenants/{tenantId}/codes` | Bearer (Admin/Teacher) | Generate single-use linking code | 200 `{data}` | `FORBIDDEN_TENANT` |

### Institution Register Response (`201 Created`)
```json
{
  "data": {
    "accessToken": "string",
    "refreshToken": "string",
    "user": { "id": "uuid", "email": "string", "fullName": "string" },
    "tenant": { "id": "uuid", "name": "string", "slug": "string", "role": "Admin" }
  }
}
```

### Login Response - Single Tenant
```json
{
  "accessToken": "string",
  "refreshToken": "string",
  "userId": "uuid",
  "tenantId": "uuid",
  "role": "Admin"
}
```

### Login Response - Multiple Tenants (Tenant Selection Required)
```json
{
  "requiresTenantSelection": true,
  "tenants": [{ "tenantId": "uuid", "tenantName": "string", "role": "string" }],
  "selectionToken": "string"
}
```

---

## 8. References

- BE rules: ./rules.md
- Global bridge: ../../Mindset/architecture-bridge.md
- Docs rules: ../../Docs/Mindset/rules.md

*Last updated: project kickoff. Revise via PR with team consensus.*