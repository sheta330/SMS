# Mobile - Integration with BE

> How Mobile consumes BE APIs, manages local caching/tokens, and stays aligned with FE features.

---

## 1. API Client

- Base URL from config (env per build).
- Axios/fetch with interceptors:
  - request: attach access token from secure storage.
  - response: on 401 -> refresh using stored refresh token -> rotate + persist -> retry; on failure -> logout.
- Network awareness: detect offline; queue/skip accordingly.

---

## 2. Token Management

- Store access + refresh tokens in OS secure storage (expo-secure-store / Keychain / Keystore).
- Never store tokens in AsyncStorage or plain files.
- Rotate refresh token on every refresh; invalidate old.
- Clear tokens on logout / auth failure.

---

## 3. Type Generation

- Source: `Docs/api/openapi.json`.
- Generate TS types; keep in `src/types/api/`.
- Manual maps only for view models.

---

## 4. DTO Mapping

- BE (snake_case) -> Mobile view model (camelCase) via mappers in services.
- Keep mappers pure/tested.

---

## 5. Global Error Handling

- Map `error.code` -> i18n message.
- Field errors -> form validation.
- Network errors -> offline banner / retry.
- 401 -> refresh/logout flow; 403 -> access denied.

---

## 6. Caching & Offline Reads

- TanStack Query with staleTime + gcTime tuned for mobile.
- Persist query cache to AsyncStorage (optional) for offline reads.
- Invalidate on mutation and on app foreground.

---

## 7. Feature Parity with FE

- Attendance, grades, student/teacher views should match FE behavior.
- Shared validation rules (Zod schemas) reused where possible.
- Coordinate releases so BE contract changes ship with both FE and Mobile.

---

## 8. Keeping Aligned with BE

- Regenerate types on contract change; fix compile errors.
- Update mappers + i18n.
- Handle new enum values gracefully.

---

## 9. References

- BE rules: ../../BE/Mindset/rules.md
- BE contracts: ../../BE/Mindset/api-contracts.md
- Global bridge: ../../Mindset/architecture-bridge.md
- FE (parity): ../../FE/Mindset/integration.md

*Last updated: project kickoff. Revise via PR with team consensus.*