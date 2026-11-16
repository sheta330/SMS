# SMS - Coding Standards & Best Practices

> **Single Source of Truth** for code quality across Frontend, Backend, and Mobile.
> All contributors (human and AI) MUST follow these rules. Deviations require a documented justification in the PR.

---

## 1. Core Philosophy

- **Clean Code First**: Code is read far more often than it is written. Optimize for readability.
- **Single Responsibility**: Every module, class, and function does ONE thing well.
- **DRY (Don't Repeat Yourself)**: Extract shared logic into reusable utilities/components.
- **KISS (Keep It Simple, Stupid)**: Prefer the simplest solution that works. No premature optimization.
- **YAGNI (You Aren't Gonna Need It)**: Don't build features "just in case."
- **Fail Fast**: Validate inputs at boundaries; throw early with meaningful errors.
- **Explicit over Implicit**: Prefer explicit typing, explicit dependencies, explicit error handling.

---

## 2. Naming Conventions

### 2.1 General
| Element | Convention | Example |
|---|---|---|
| Variables / functions | `camelCase` | `studentCount`, `getStudentById` |
| Classes / Types / Interfaces | `PascalCase` | `StudentService`, `CreateStudentDto` |
| Constants (true constants) | `UPPER_SNAKE_CASE` | `MAX_LOGIN_ATTEMPTS` |
| Files (components) | `PascalCase` | `StudentCard.tsx` |
| Files (modules/utils) | `kebab-case` | `student-service.ts`, `date-utils.ts` |
| DB tables / columns | `snake_case` | `students`, `first_name`, `created_at` |
| REST endpoints | `kebab-case`, plural nouns | `/api/v1/students`, `/api/v1/attendance-records` |
| Env variables | `UPPER_SNAKE_CASE` | `DATABASE_URL`, `JWT_SECRET` |
| Boolean variables | prefix with `is`/`has`/`can`/`should` | `isActive`, `hasPermission` |

### 2.2 Acronyms
Treat acronyms as words: `HttpService`, `userId`, `apiClient` (not `HTTPService`, `userID`, `APIClient`).

### 2.3 Booleans & Predicates
- Functions returning booleans: `isX`, `hasX`, `canX`, `shouldX`.
- Avoid negated names: use `isEnabled` not `isNotDisabled`.

---## 3. Architecture Patterns

### 3.1 Backend (Layered / Clean Architecture)
```
Controller (HTTP) -> Service (Business Logic) -> Repository (Data Access) -> DB
```
- **Controllers**: Thin. Parse/validate request, call service, format response. NO business logic.
- **Services**: Contain business rules, orchestration, transactions. Framework-agnostic.
- **Repositories**: Data access only. No business logic.
- **DTOs**: Separate input/output shapes from domain entities. Validate at boundary.
- **Dependency Injection**: Inject dependencies via constructor; never instantiate inside logic.

### 3.2 Frontend (Component-Driven)
- **Smart vs Dumb components**: Container components handle data/state; presentational components render UI.
- **Feature-based folder structure**: group by feature, not by type.
- **State**: Local state for UI; global store for shared domain state; server state via query cache.
- **No business logic in components**: delegate to hooks/services.

### 3.3 Mobile
- Follow platform conventions (iOS HIG / Material Design).
- Offline-first where feasible; queue mutations when offline.
- Reuse shared domain models with FE/BE where possible (shared types package).

### 3.4 Cross-Cutting
- **Configuration via environment variables** - never hardcode secrets or env-specific values.
- **Centralized error handling** - global error handler/middleware; consistent error shape.
- **Logging** - structured JSON logs with correlation IDs.
- **Validation** - at every system boundary (API input, form input, DB constraints).

---

## 4. Code Style

### 4.1 Formatting
- Use a single formatter (Prettier for JS/TS, Black/ruff for Python, etc.) - config committed to repo.
- Indentation: 2 spaces (JS/TS), 4 spaces (Python). No tabs.
- Max line length: 100 characters (soft), 120 (hard).
- Trailing commas in multi-line structures.
- Single quotes for strings (JS/TS); double quotes for Python/JSON.

### 4.2 Imports
- Group: external -> internal (absolute) -> relative -> styles/assets.
- Sort alphabetically within groups.
- No unused imports. No deep relative paths beyond 2 levels (use path aliases).

### 4.3 Comments
- Code should be self-documenting; comments explain WHY, not WHAT.
- JSDoc/TSDoc for public APIs and exported functions.
- TODO comments must include owner + ticket: `// TODO(username): ... [SMS-123]`.
- No commented-out code in commits (delete it; git remembers).

### 4.4 Functions
- Max ~30 lines; if longer, extract.
- Max 3-4 parameters; use an options object beyond that.
- Pure functions preferred; side effects isolated.
- Early returns over nested conditionals.

### 4.5 Error Handling
- Never swallow errors silently.
- Use typed/custom error classes with error codes.
- Map internal errors to safe user-facing messages at the boundary.
- Always include context in logs (what operation, which entity id).

---## 5. Git Workflow

### 5.1 Branching Strategy (GitHub Flow + release branches)
- `main` - production-ready, protected.
- `develop` - integration branch (optional; use if team > 2).
- Feature branches: `feat/<ticket>-short-description` (e.g., `feat/SMS-42-student-crud`).
- Bugfix: `fix/<ticket>-short-description`.
- Hotfix: `hotfix/<ticket>-short-description`.
- Chore/docs: `chore/...`, `docs/...`, `refactor/...`, `test/...`.

### 5.2 Commit Messages (Conventional Commits)
Format: `<type>(<scope>): <subject>`

Types: `feat`, `fix`, `docs`, `style`, `refactor`, `perf`, `test`, `chore`, `ci`, `build`, `revert`.

Examples:
```
feat(students): add bulk import endpoint
fix(auth): handle expired refresh tokens gracefully
docs(api): document attendance endpoints
```
- Subject: imperative mood, lowercase, no period, <= 72 chars.
- Body (optional): explain WHY. Wrap at 72 chars.
- Footer: `BREAKING CHANGE: ...`, `Closes #123`, `Refs SMS-42`.

### 5.3 Pull Requests
- One logical change per PR. Keep PRs small (< 400 lines changed ideally).
- PR title follows commit convention.
- Description: What, Why, How to test, Screenshots (UI).
- All CI checks must pass before merge.
- At least 1 approval required (2 for `main`).
- Squash merge feature branches; keep merge commits for releases.
- Delete branch after merge.

### 5.4 Code Review Rules
- Review within 24 hours.
- Be kind, be specific, be actionable.
- Block on: security issues, data loss risk, broken tests, missing validation.
- Nitpicks prefixed with `nit:`.
- Author responds to every comment (resolve or explain).

---## 6. Testing Standards

- **Unit tests** for all business logic (services, utils, hooks).
- **Integration tests** for API endpoints and DB interactions.
- **E2E tests** for critical user flows (login, enroll student, record attendance, enter grades).
- Coverage target: >= 80% for services/utils; >= 60% overall. Don't chase 100%.
- Test names describe behavior: `it('returns 404 when student not found')`.
- Arrange-Act-Assert pattern.
- No tests that depend on execution order or external state without setup/teardown.
- Mock external services (email, SMS, payment) - never hit real providers in tests.

---

## 7. Security Baseline

- Never commit secrets. Use `.env` (gitignored) + secret manager in prod.
- Validate & sanitize ALL user input (server-side is authoritative).
- Parameterized queries only - no string concatenation in SQL.
- Auth: JWT with short-lived access + refresh tokens; httpOnly cookies preferred for web.
- RBAC: roles (Admin, Teacher, Student, Parent) enforced server-side on every endpoint.
- Rate limit auth endpoints.
- Hash passwords with bcrypt/argon2 (cost >= 12).
- CORS allowlist only.
- Dependency audits in CI (`npm audit`, `pip-audit`, etc.).
- Log security events (failed logins, permission denials).

---

## 8. Documentation Standards

- README in every top-level folder (FE, BE, Mobile, Docs).
- API documented via OpenAPI/Swagger (auto-generated from code where possible).
- ADRs (Architecture Decision Records) in `Docs/adr/` for significant decisions.
- Changelog maintained (`CHANGELOG.md`) following Keep a Changelog format.
- Inline docs for non-obvious logic; avoid doc duplication.

---

## 9. Performance & Observability

- N+1 queries forbidden - use eager loading / joins / batching.
- Paginate all list endpoints (default page size 20, max 100).
- Add DB indexes for foreign keys and frequent filter columns.
- Frontend: code-split routes; lazy-load heavy components; optimize images.
- Mobile: cache aggressively; minimize network calls.
- Metrics: request latency, error rate, DB query time. Tracing for slow endpoints.

---

## 10. Accessibility & i18n

- Frontend must meet WCAG 2.1 AA.
- Semantic HTML, keyboard navigation, ARIA labels, color contrast >= 4.5:1.
- All user-facing strings externalized (i18n-ready) even if only English initially.

---

## 11. Definition of Done (DoD)

A task is DONE when:
- [ ] Code written & compiles with no warnings.
- [ ] Unit/integration tests added & passing.
- [ ] Lint & format checks pass.
- [ ] Documentation updated (README/API/ADR as needed).
- [ ] PR reviewed & approved.
- [ ] Merged to target branch.
- [ ] Deployed to staging (for features) and smoke-tested.

---

*Last updated: project kickoff. Revise via PR with team consensus.*