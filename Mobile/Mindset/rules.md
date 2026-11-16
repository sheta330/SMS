# Mobile - Architecture Rules & Standards

> Layer-specific rules. Read with ../../Mindset/architecture-bridge.md and ../../Mindset/agent-protocol.md.

---

## 1. Architecture

- Framework: React Native (Expo) + TypeScript (recommended; Flutter alternative).
- Folder structure:
```
Mobile/
  src/
    screens/
    components/
    navigation/
    features/
    services/        # api client
    store/
    hooks/
    utils/
    i18n/
```
- Feature-based grouping; shared primitives in components/.

---

## 2. Coding Standards

- TypeScript strict; no `any`.
- Naming per global rules.
- Components small; extract hooks for logic.
- No business logic in screens; delegate to services/hooks.

---

## 3. State Management

- Server state: TanStack Query (with offline-aware cache).
- Client state: Zustand.
- Local UI: useState/useReducer.
- Persist auth + critical cache via secure storage / AsyncStorage.

---

## 4. Arabic-First RTL Rules (CRITICAL)

- Default locale Arabic; English secondary.
- Set I18nManager forceRTL(true) for Arabic; restart app on locale change.
- Use logical layout (flex start/end) not left/right.
- Flip directional icons in RTL.
- Test every screen in both RTL and LTR on both platforms.

---

## 5. Offline & Sync

- Online-first for v1; cache reads aggressively (TanStack Query staleTime).
- Queue mutations when offline (optional v1.1); show pending state.
- Secure token storage (Keychain/Keystore) via expo-secure-store.
- Handle app backgrounding: pause refetch, resume on foreground.

---

## 6. Platform UI

- Follow platform conventions (iOS HIG / Material).
- Responsive to screen sizes; safe areas.
- Touch targets >= 44x44 pt.
- Avoid web-only APIs; use RN primitives.

---

## 7. Performance

- Memoize heavy components; FlatList for lists (virtualized).
- Optimize images; cache.
- Minimize re-renders; profile with Flipper/React DevTools.

---

## 8. Accessibility

- TalkBack/VoiceOver labels.
- Sufficient contrast; scalable text (respect system font size).

---

## 9. Testing

- Jest + React Native Testing Library.
- E2E: Detox (optional) for critical flows.

---

## 10. Cross-Layer Notes

- DTOs must match BE contract; drift flagged.
- Feature parity with FE where applicable (attendance, grades).
- See ../../Mobile/Mindset/integration.md.

*Last updated: project kickoff. Revise via PR with team consensus.*
---

## 11. Multi-Tenancy (Mobile Responsibilities)

> See ../../Docs/business/hybrid-tenant-auth.md and ../../Mobile/Mindset/integration.md.

- Implement tenant selector screen identical to FE flow.
- Store tokens in secure storage (expo-secure-store); activeTenantId persisted.
- Inject `X-Tenant-Id` header into API requests.
- On tenant switch: clear TanStack Query cache; re-fetch.
- Handle offline: queue tenant-scoped mutations; replay on reconnect.
- RTL + i18n for tenant selector.

*Last updated: project kickoff. Revise via PR with team consensus.*