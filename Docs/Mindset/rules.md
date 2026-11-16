# Docs - Documentation Standards & Contract Templates

> Docs serves as the shared contract reference between BE, FE, and Mobile.

---

## 1. Purpose

- Hold the canonical, versioned API contract (OpenAPI snapshot).
- Document domain model (ERD), flows (sequence diagrams), and feature specs.
- Provide templates so all features are documented consistently.

---

## 2. Folder Structure

```
Docs/
  Mindset/
    rules.md
  api/
    openapi.json          # BE-generated snapshot
  erd/
    *.mmd / *.png
  specs/
    <feature>.md
  adr/
    0001-*.md             # Architecture Decision Records
```

---

## 3. Documentation Standards

- Markdown only; diagrams via Mermaid (text-based, diffable).
- One feature spec per file in `Docs/specs/`.
- ADRs for significant architectural decisions (numbered).
- Keep docs in sync with code in the same PR.

---

## 4. API Contract Rules

- BE generates OpenAPI; snapshot committed to `Docs/api/openapi.json`.
- Snapshot updated on any contract-changing PR.
- Docs must not diverge from code; divergence is a bug.
- Version the snapshot filename if multiple versions supported: `openapi-v1.json`.

---

## 5. Feature Spec Template

```
# Feature: <name>

## Overview
What and why.

## Actors
Admin / Teacher / Student / Parent.

## User Stories
- As a <role>, I want <goal> so that <benefit>.

## Data Model
Entities and fields; link to ERD.

## API Endpoints
| Method | Path | Auth | Request | Response |
|---|---|---|---|---|

## Validation Rules
Field-level constraints.

## Error Codes
List of possible error codes (from BE).

## UI Notes (FE/Mobile)
Screens, states, empty/error handling, RTL.

## Acceptance Criteria
- [ ] ...

## Out of Scope
...
```

---

## 6. ERD Guidelines

- One ERD per bounded context or one global ERD.
- Use Mermaid `erDiagram`.
- Include PK/FK, key constraints, and cardinality.
- Update ERD when schema changes (same PR as migration).

---

## 7. Sequence Diagram Guidelines

- Document critical flows: login, enrollment, attendance entry, grade publishing.
- Use Mermaid `sequenceDiagram`.
- Include auth token handling and error paths.

---

## 8. ADR Template

```
# ADR-000N: <title>

Date: YYYY-MM-DD
Status: Proposed | Accepted | Deprecated | Superseded by ADR-XXXX

## Context
...

## Decision
...

## Consequences
Positive / Negative / Neutral.

## Alternatives Considered
...
```

---

## 9. Cross-Layer Contract Rules

- Docs is the shared reference; BE/FE/Mobile must agree on it.
- When a BE DTO changes, update the snapshot + relevant specs in same PR.
- FE/Mobile type generation consumes `Docs/api/openapi.json`.

---

## 10. References

- Global bridge: ../../Mindset/architecture-bridge.md
- BE contracts: ../../BE/Mindset/api-contracts.md
- FE integration: ../../FE/Mindset/integration.md
- Mobile integration: ../../Mobile/Mindset/integration.md

*Last updated: project kickoff. Revise via PR with team consensus.*
---

## 11. Multi-Tenancy Documentation Rule (CRITICAL)

- The canonical business spec for hybrid registration, code-based linking, and multi-tenant switching is `Docs/business/hybrid-tenant-auth.md`.
- **Any change** to tenant roles, linking codes, or authentication flows MUST first be updated in that document BEFORE coding.
- Docs serves as the shared contract reference; BE/FE/Mobile must agree.
- Update ERD and API contract snapshot in the same PR as the change.

*Last updated: project kickoff. Revise via PR with team consensus.*