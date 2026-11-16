# FE - Frontend Web Rules & Standards

> Layer-specific rules. Read with ../../Mindset/architecture-bridge.md and ../../Mindset/agent-protocol.md.

---

## 1. Architecture (Component-Driven, Feature-Based)

```
FE/
  src/
    app/ (or pages/)        # routes
    features/
      <feature>/
        components/
        hooks/
        services/
        types/
        index.ts
    components/              # shared UI primitives
    lib/                     # utils, api client
    hooks/
    store/                   # global state
    types/
    i18n/
```
- Group by feature, not by type.
- Smart (container) vs dumb (presentational) components.
- No business logic in components; delegate to hooks/services.

---

## 2. Tech (placeholder, see tech-stack)

- Framework: Angular (Standalone Components) + TypeScript (strict).
- Styling: Tailwind CSS (logical props for RTL).
- State: Signals (client) + TanStack Query (server state).
- Forms: Angular Reactive Forms (+ Zod for schema validation where useful).
- HTTP: Angular HttpClient with functional interceptors.

---

## 3. Coding Standards

- TypeScript strict; no `any` without justification.
- Naming per global rules; components PascalCase files.
- Max component ~150 lines; extract subcomponents/hooks.
- Props typed via interfaces; prefer composition.
- No direct DOM manipulation; use refs sparingly.

---

## 4. State Management

- Server state: TanStack Query (cache, refetch, mutations). Never duplicate in global store.
- Client/global state: Angular Signals (auth user, UI prefs, theme, locale).
- Local UI state: component signals.
- URL state for filters/pagination (shareable links).

---

## 5. Arabic-First RTL Rules (CRITICAL)

- Default locale: Arabic (ar); English (en) secondary.
- Set `dir="rtl"` on `<html>` when locale is Arabic.
- Use logical CSS properties: `ms-`/`me-`/`ps-`/`pe-` (Tailwind logical) instead of left/right.
- Avoid hardcoded `left`/`right` in CSS; use `start`/`end`.
- Icons that imply direction (arrows, chevrons) must flip in RTL.
- Numbers/dates: format per locale; keep numerals consistent (Arabic-Indic vs Western) - decide and document.
- Text alignment: start (not left).
- Test every screen in both RTL and LTR.

---

## 6. i18n

- All user-facing strings externalized (no hardcoded text in components).
- Keys namespaced by feature: `students.title`, `common.save`.
- Plurals and gender handled via i18n library.
- Fallback to English if Arabic missing (dev only; fix before release).

---

## 7. API Consumption

- Single API client: Angular HttpClient with functional interceptors; base URL from environment.
- Attach access token (in memory) to requests; refresh on 401 via cookie.
- Use generated types from OpenAPI (or manual DTO maps kept in sync).
- Never call BE directly from components; go through service layer.

---

## 8. Error Handling (UI)

- Global error boundary for unexpected errors.
- Map backend `error.code` to i18n messages (see BE rules).
- Show field-level errors from `error.details`.
- Toast for global errors; inline for form errors.
- Never parse `error.message` for logic.

---

## 9. Performance

- Route-based code splitting; lazy-load heavy components.
- Memoize expensive computations (useMemo) and callbacks (useCallback) where needed.
- Optimize images (next/image); lazy load below fold.
- Virtualize long lists.

---

## 10. Accessibility

- WCAG 2.1 AA minimum.
- Semantic HTML, keyboard navigation, focus management.
- ARIA labels for icon-only buttons.
- Color contrast >= 4.5:1.
- RTL + a11y both tested.

---

## 11. Testing

- Unit: Angular TestBed + Jasmine/Karma (or Jest) for components/services.
- E2E: Playwright for critical flows (login, enroll, attendance, grades).
- Test RTL layout explicitly.

---

## 12. Cross-Layer Notes

- DTOs must match BE contract; drift flagged.
- New user-facing strings need i18n keys in both ar and en.
- See ../../FE/Mindset/integration.md and ../../Mindset/architecture-bridge.md.

*Last updated: project kickoff. Revise via PR with team consensus.*
---

## 13. Multi-Tenancy (FE Responsibilities)

> See ../../Docs/business/hybrid-tenant-auth.md and ../../FE/Mindset/state-management.md.

- Auth state must support multi-step login: credentials -> (if multiple tenants) tenant selector -> dashboard.
- Store active tenantId in global state + localStorage (for reload).
- Inject `X-Tenant-Id` header into all API requests (informational; BE validates via JWT).
- Tenant switch triggers re-fetch of all tenant-scoped data + route reset.
- i18n keys for tenant selector screen.

*Last updated: project kickoff. Revise via PR with team consensus.*