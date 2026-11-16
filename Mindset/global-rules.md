# Global Rules - Multi-Tenancy Strategy

> Cross-cutting rules for multi-tenant SMS. Read with ../../Mindset/architecture-bridge.md.

---

## 1. Multi-Tenancy Strategy

- Model: shared database with `tenant_id` discriminator on tenant-scoped tables.
- Global tables (no tenant_id): User, Tenant, UserTenant, LinkingCode, Role.
- Tenant-scoped tables: all domain data (students, teachers, classes, attendance, grades, etc.) MUST carry `tenant_id`.
- Query isolation: global query filters / RLS enforced in BE repository layer; never rely on client.

---

## 2. Identity & Auth (Global)

- User identity is global (one account can span tenants).
- Membership is per-tenant via UserTenants (userId, tenantId, role).
- Roles: Admin, Teacher, Student, Parent (per membership).
- JWT claims include `userId`, `tenantId` (when scoped), `role`.
- Unscoped token only during tenant selection (short-lived, limited scope).

---

## 3. Registration Models (Global)

- Self-registration: Student/Teacher/Parent create global User.
- Admin registration: Admin creates Teacher/Student within a tenant.
- Institution registration: creates Tenant + Admin membership.

---

## 4. Code-Based Linking (Global)

- Secure codes: Student Code, Teacher Code, Parent Code.
- Codes scoped to tenant + role; hashed at rest; expiry + single-use.
- Consuming a code creates UserTenant membership.

---

## 5. Tenant Switching (Global)

- Login with >1 membership -> tenant selection required.
- Selecting tenant issues scoped JWT + refresh token.
- Switching tenant re-issues scoped session.

---

## 6. References

- Business spec: ../../Docs/business/hybrid-tenant-auth.md
- BE auth: ../../BE/Mindset/auth-architecture.md
- FE state: ../../FE/Mindset/state-management.md
- Global bridge: ./architecture-bridge.md

*Last updated: project kickoff. Revise via PR with team consensus.*