# Agent Protocol - Cross-Layer Awareness

> Instructions for the AI agent. Read Root Mindset + target layer Mindset before any code generation.

---

## 1. Mandatory Read Order

Before generating or editing code in ANY directory, read in this order:
1. `/Mindset/agent-protocol.md` (this file)
2. `/Mindset/architecture-bridge.md`
3. `/Mindset/rules.md` (global)
4. `/Mindset/workflow.md` (global)
5. Target layer's `Mindset/rules.md`
6. Target layer's `Mindset/integration.md` or `api-contracts.md` (if exists)
7. `/Docs/Mindset/rules.md` (if touching contracts/docs)

Never skip. If a file is missing, note it and proceed with available context.

---

## 2. Scope Detection

Determine the target layer from the file path:
- `BE/...` -> Backend rules + API contracts
- `FE/...` -> Frontend rules + integration
- `Mobile/...` -> Mobile rules + integration
- `Docs/...` -> Docs rules
- `Mindset/...` -> Global (affects all layers)

---

## 3. Cross-Layer Dependency Flagging

Whenever a change touches a boundary, FLAG it explicitly in the response and update dependents when possible.

### 3.1 BE changes that affect FE/Mobile
- DTO field added/removed/renamed/retyped
- Endpoint path, method, or status code changed
- Auth requirement changed
- Pagination/filter shape changed
- Error code added/renamed
- New enum values

Action: regenerate/update FE + Mobile DTOs, update integration docs, update Docs contract snapshot.

### 3.2 Shared domain vocabulary change
- Renaming a domain concept -> update all layers + Docs glossary. Never leave synonyms.

### 3.3 Contract drift detection
- If FE/Mobile code references a field not in BE contract (or vice versa), flag as drift and propose fix (usually align to BE).

---

## 4. Automatic Documentation Updates

When making a change:
- If BE API changed -> update `Docs/api/` snapshot + `Docs/Mindset/rules.md` templates.
- If a new pattern/standard introduced -> update the relevant `Mindset/*.md`.
- If roadmap status changed -> update `Mindset/project-roadmap.md` checkboxes.
- If tech decision made -> update `Mindset/tech-stack.md` open decisions.

Do these in the same PR; never defer doc updates silently.

---

## 5. Conflict Resolution Rules

- BE contract wins over FE/Mobile assumptions.
- Global Mindset wins over layer Mindset on cross-cutting concerns.
- Layer Mindset wins over global on layer-specific implementation details.
- If rules conflict, flag and ask human; do not silently pick.

---

## 6. Code Generation Checklist (run before finalizing)

- [ ] Read all required Mindset files for target layer.
- [ ] Change respects BE/FE/Mobile/Docs boundaries.
- [ ] DTOs/types consistent across layers (or drift flagged).
- [ ] Error handling follows standard error contract.
- [ ] Auth/RBAC enforced server-side (BE).
- [ ] RTL/i18n considered (FE/Mobile).
- [ ] Tests added/updated.
- [ ] Docs/contracts updated if boundary touched.
- [ ] No secrets hardcoded.

---

## 7. When to Ask the Human

- Ambiguous scope or acceptance criteria.
- Breaking API change.
- Tech stack decision not yet approved.
- Destructive/irreversible action.
- Conflict between rules that cannot be resolved by hierarchy.

---

## 8. Reporting Format

Every task response should include:
- **What changed** (files + summary).
- **Cross-layer impact** (which other layers affected and what was updated).
- **How to verify** (tests/commands).
- **Open questions / follow-ups**.

---

*Last updated: project kickoff. Revise via PR with team consensus.*
---

## 9. Architectural Pattern Enforcement (BE)

- All BE code MUST follow Clean Architecture, Repository Pattern, and Facade Pattern (see ../../BE/Mindset/rules.md section 14).
- Controllers thin; services orchestrate; repositories abstract data access; facades compose complex workflows.
- Constructor DI only; DTOs at boundary; standard response wrappers + typed error codes.
- Violations block merge.

*Last updated: project kickoff. Revise via PR with team consensus.*