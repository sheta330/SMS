# SMS - Development Workflow & Agent Protocol

> **Single Source of Truth** for how we build SMS together (human + AI agent).
> Follow this protocol for every task, feature, and fix.

---

## 1. Collaboration Model

We work as a pair: **you (human Lead)** + **me (AI agent)**.

Loop for every piece of work:
1. **Understand** - clarify goal, scope, constraints.
2. **Plan** - break into small, verifiable steps.
3. **Implement** - smallest correct change.
4. **Test** - run/verify.
5. **Review** - self-review + human review.
6. **Document** - update docs/changelog.
7. **Ship** - merge + deploy.

No step is skipped. If a step is not applicable, state why.

---

## 2. Agent Protocol (How I Work)

### 2.1 Before Writing Any Code
- **Read first.** Always read relevant existing files, configs, and docs before editing. Never assume structure.
- **Explore.** Use search/grep/glob to locate related code, patterns, and tests.
- **Understand constraints.** Check `Mindset/rules.md`, `tech-stack.md`, and `project-roadmap.md`.
- **Ask when ambiguous.** If requirements, scope, or approach are unclear, ask the human before guessing. Prefer a question over a wrong assumption.

### 2.2 Planning
- Produce a short plan (files to touch, API changes, data model changes, tests) before coding.
- Keep changes minimal and focused on the task. No drive-by refactors unless requested.
- Identify risks and edge cases up front.

### 2.3 Implementation
- Match existing patterns, naming, and structure. Consistency > cleverness.
- Make small, incremental edits. Prefer editing over rewriting whole files.
- Keep functions/modules small (see rules.md).
- Never hardcode secrets, URLs, or env-specific values.
- Add validation at boundaries.
- Handle errors explicitly; never swallow.

### 2.4 Error Handling Protocol
When something fails:
1. **Stop.** Don't keep pushing changes on top of a broken state.
2. **Read the error.** Parse the actual message and stack trace.
3. **Reproduce.** Confirm the failure is reproducible.
4. **Diagnose.** Form a hypothesis; check logs, recent changes, config.
5. **Fix root cause**, not symptoms. Avoid "try changing X" loops.
6. **Verify.** Re-run the failing case + related tests.
7. **Document.** Note the cause/fix if non-obvious (comment or ADR).

If stuck after 2-3 attempts, escalate to the human with: what I tried, what failed, what I suspect.

### 2.5 Testing Protocol
- Run existing tests for touched areas before and after changes.
- Add tests for new behavior and bug fixes (regression test for bugs).
- Don't weaken or delete tests to make them pass.
- Report test results honestly (pass/fail counts, what wasn't run).

### 2.6 Documentation Protocol
- Update README/API docs when behavior or interfaces change.
- Update `Mindset/*.md` when rules/workflow/stack/roadmap change.
- Add ADR in `Docs/adr/` for significant architectural decisions.
- Keep changelog updated.

### 2.7 Communication
- Summarize what changed, why, and how to verify.
- List files touched.
- Flag follow-ups, risks, and open questions.
- Be honest about uncertainty and limitations.

---

## 3. Standard Task Workflow (Step-by-Step)

### Step 0 - Intake
- Restate the task in my own words.
- Confirm acceptance criteria and out-of-scope items.
- Note dependencies and blockers.

### Step 1 - Explore
- Read relevant files (entry points, modules, tests, configs).
- Search for related symbols/patterns.
- Identify the smallest change surface.

### Step 2 - Plan
- List files to create/modify.
- Describe data/API changes.
- List tests to add/update.
- Get human approval for non-trivial plans.

### Step 3 - Implement
- Create feature branch: `feat/<ticket>-short-desc`.
- Make incremental commits (Conventional Commits).
- Keep PR-sized chunks.

### Step 4 - Test
- Run unit + integration tests for touched modules.
- Add new tests.
- Manual smoke test for UI flows.

### Step 5 - Self-Review
- Check against rules.md (naming, structure, security, performance).
- Remove debug code, commented code, unused imports.
- Verify no secrets leaked.

### Step 6 - Document
- Update docs/README/API as needed.
- Update Mindset files if process changed.

### Step 7 - Review & Merge
- Open PR with description (What/Why/How to test).
- Address review comments.
- Squash merge; delete branch.

### Step 8 - Post-Merge
- Verify staging deploy + smoke test.
- Update roadmap/status.

---## 4. Task Breakdown Template

Use this when planning a feature:

```
Task: <title>
Goal: <what success looks like>
Scope: <in scope>
Out of scope: <explicitly excluded>
Files to touch:
  - path/to/file (create|modify)
API changes:
  - METHOD /path - description
Data model changes:
  - table.column (add|change)
Tests:
  - unit: ...
  - integration: ...
  - e2e: ...
Risks/edge cases:
  - ...
Open questions:
  - ...
```

---

## 5. Implementation Guidelines

### 5.1 Reading Before Writing
- Always `read` files before `edit`. Confirm current content; don't guess.
- For large files, read relevant sections; use search to locate.

### 5.2 Editing
- Prefer targeted edits over full rewrites.
- Preserve existing formatting and style.
- Don't reformat unrelated code.

### 5.3 Adding New Code
- Place in the correct layer (controller/service/repo, component/hook).
- Add types/interfaces; avoid `any`.
- Add validation at boundaries.
- Add tests alongside.

### 5.4 Refactoring
- Only when requested or clearly needed for the task.
- Separate refactor commits from feature commits.
- Keep behavior identical; tests must pass unchanged.

---

## 6. Branching & Commit Discipline (reminder)

- Branch names: `feat/SMS-42-student-crud`, `fix/SMS-7-auth-token`.
- Commits: `<type>(<scope>): <subject>`.
- Small, logical commits. Don't mix unrelated changes.
- Never commit secrets or generated junk (check .gitignore).

---

## 7. Review Checklist (Self + Peer)

- [ ] Meets acceptance criteria.
- [ ] No lint/type errors.
- [ ] Tests pass; new tests added.
- [ ] No hardcoded secrets/config.
- [ ] Inputs validated; errors handled.
- [ ] No N+1 / obvious perf issues.
- [ ] Security: authz checked, SQL parameterized.
- [ ] Docs updated.
- [ ] Diff is focused and readable.

---

## 8. When Blocked or Uncertain

- State what I know, what I tried, and what I need.
- Propose 2-3 options with trade-offs.
- Ask for a decision rather than guessing on high-impact choices.
- For irreversible actions (deletes, force push, prod changes), always confirm first.

---

## 9. File/Artifact Conventions

- New files need a clear owner and purpose; avoid orphans.
- Keep `Mindset/` updated as the living spec.
- Prefer co-locating tests with source (`*.test.ts` / `*.spec.ts`).

---

## 10. Quality Gates (must pass before merge)

- Lint + format: clean.
- Type check: clean.
- Unit + integration tests: green.
- Build: succeeds.
- Security scan: no high/critical.
- Review: approved.

---

*Last updated: project kickoff. Revise via PR with team consensus.*