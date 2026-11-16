# BE - Auth Architecture (Multi-Tenant)

> Read with ./rules.md, ../../Mindset/global-rules.md, ../../Docs/business/hybrid-tenant-auth.md.

---

## 1. Identity Model

- User (global) authenticates by email/password (or SSO later).
- Membership via UserTenants (userId, tenantId, role).
- A user may have many memberships across tenants and roles.

---

## 2. Registration Flows

### 2.1 Self-Registration
- POST /api/v1/auth/register (role=Student|Teacher|Parent).
- Creates User (global) only; no tenant yet.
- User can later link via code or create institution.

### 2.2 Admin Registration
- POST /api/v1/tenants/:tenantId/users (Admin/Teacher).
- Creates User (if not exists) + UserTenant membership in that tenant.

### 2.3 Institution Registration
- POST /api/v1/auth/register-institution.
- Creates Tenant + User (admin) + UserTenant (Admin).

---

## 3. Code-Based Linking

### 3.1 Generate Code
- POST /api/v1/tenants/:tenantId/codes (Admin/Teacher) {role}.
- Returns one-time code (shown once) + expiry.

### 3.2 Consume Code
- POST /api/v1/auth/link-code {code}.
- Validates code (hash match, not expired, not consumed).
- Creates UserTenant membership; marks code consumed; audit log.

---

## 4. Login Flow

```
POST /api/v1/auth/login {email, password}
  -> validate credentials
  -> load UserTenants
  -> if 0: 403 NO_TENANT_MEMBERSHIP
  -> if 1: issue scoped JWT + refresh; return {accessToken, user, tenant}
  -> if >1: return {requiresTenantSelection: true, tenants: [{tenantId, name, role}]}
```

### 4.1 Tenant Selection
```
POST /api/v1/auth/select-tenant {tenantId}
  -> validate membership
  -> issue scoped JWT {userId, tenantId, role} + refresh token
```

### 4.2 Tenant Switch (logged in)
```
POST /api/v1/auth/switch-tenant {tenantId}
  -> validate membership
  -> issue new scoped JWT + rotate refresh token
```

### 4.3 Refresh
```
POST /api/v1/auth/refresh (cookie/header)
  -> validate refresh token (tenant-scoped)
  -> rotate refresh token; issue new access token (same tenant scope)
```

---

## 5. JWT Claims

Access token payload:
```
{ "sub": userId, "tenantId": "...", "role": "Teacher", "iat", "exp" }
```
Unscoped (tenant selection) token: only {sub, purpose: "tenant-selection", exp (short)}.

---

## 6. Tenant Enforcement Middleware

- Extract tenantId + role from JWT.
- Attach to request context.
- Repository layer applies global filter by tenantId.
- Endpoints that are tenant-scoped require tenantId present; else 401/403.

---

## 7. Security

- Codes: high entropy (>= 128 bits), hashed (bcrypt/argon2 or SHA-256+pepper), expiry, single-use.
- Rate limit auth endpoints.
- Audit log: logins, failed logins, code generation/consumption, tenant switches.
- Refresh token rotation + reuse detection (invalidate family on reuse).

---

## 8. Error Codes

See BE rules section 13.5. All returned in standard error shape.

---

## 9. Cross-Layer

- FE/Mobile implement tenant selector per their state-management/integration docs.
- Error codes are contract; renaming is breaking.

*Last updated: project kickoff. Revise via PR with team consensus.*