# FE - State Management (Multi-Tenant Auth)

> Read with ./rules.md, ./integration.md, ../../Mindset/global-rules.md, ../../Docs/business/hybrid-tenant-auth.md.

---

## 1. Auth State (Angular Signals)

```
{
  user: User | null,
  accessToken: string | null,        // in memory
  activeTenantId: string | null,
  activeRole: Role | null,
  tenants: TenantOption[] | null,    // for selector
  requiresTenantSelection: boolean
}
```

---

## 2. Multi-Step Login Flow

1. User submits credentials -> POST /auth/login.
2. If response has `requiresTenantSelection`:
   - store `tenants` list; set `requiresTenantSelection = true`.
   - render Tenant Selector screen.
3. User selects tenant -> POST /auth/select-tenant {tenantId}.
   - store accessToken, activeTenantId, activeRole; clear selector state.
   - redirect to dashboard.
4. If single membership: response includes token directly; skip selector.

---

## 3. Tenant Switching

- User picks "switch tenant" -> POST /auth/switch-tenant {tenantId}.
- Update accessToken, activeTenantId, activeRole.
- Invalidate all TanStack Query caches (tenant-scoped).
- Reset route to dashboard.

---

## 4. Persistence

- accessToken: in memory only (XSS safety).
- activeTenantId, user profile: localStorage (for reload) - re-validate on app load.
- Refresh token: httpOnly cookie (BE-managed).

---

## 5. API Client Integration

- Request interceptor: attach accessToken + `X-Tenant-Id` header.
- Response interceptor: 401 -> refresh -> retry; on failure -> logout + clear state.
- On tenant switch: cancel in-flight queries.

---

## 6. Error Code Mapping

Map BE error codes to i18n (see BE auth-architecture):
- `TENANT_SELECTION_REQUIRED` -> show selector
- `INVALID_TENANT` / `FORBIDDEN_TENANT` -> access denied toast
- `CODE_INVALID/EXPIRED/CONSUMED` -> linking screen errors

---

## 7. Cross-Layer

- DTOs/types for tenant selection must match BE contract.
- See ../../FE/Mindset/integration.md.

*Last updated: project kickoff. Revise via PR with team consensus.*