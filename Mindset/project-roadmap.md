# SMS - Project Roadmap

> Phased execution plan. Adjust dates/scope with team. Status: Not Started / In Progress / Done.

---

## Phase 0 - Foundation (Week 1)
**Goal:** Repo, tooling, and conventions ready.
- [ ] Confirm tech stack (tech-stack.md open decisions).
- [ ] Initialize monorepo / FE, BE, Mobile skeletons.
- [ ] Set up linting, formatting, TypeScript, testing.
- [ ] CI/CD pipeline (build + test on PR).
- [ ] Env config + .gitignore + READMEs.
- [ ] DB setup + migration tooling.
- **Deliverable:** Empty app runs locally; CI green.

## Phase 1 - Core Setup & Auth (Weeks 2-3)
**Goal:** Users can register/login with roles.
- [ ] User model + RBAC (Admin, Teacher, Student, Parent).
- [ ] Auth endpoints: register, login, refresh, logout.
- [ ] Password hashing + JWT (access/refresh).
- [ ] Auth middleware/guards.
- [ ] Login UI (FE) + token handling.
- [ ] Mobile auth screens.
- [ ] Seed data for dev.
- **Deliverable:** Role-based login works on web + mobile.

## Phase 2 - Student & Teacher Modules (Weeks 4-5)
**Goal:** Manage students, teachers, classes.
- [ ] Student CRUD (profile, guardian, enrollment).
- [ ] Teacher CRUD (profile, subjects).
- [ ] Class/Section management.
- [ ] Academic year & terms.
- [ ] Enrollment flow (student <-> class/section).
- [ ] List/search/pagination + filters.
- [ ] FE screens + mobile views.
- **Deliverable:** Admin can manage students/teachers/classes.

## Phase 3 - Attendance (Week 6)
**Goal:** Record and view attendance.
- [ ] Attendance model (per student, per class, per date).
- [ ] Mark attendance (single + bulk).
- [ ] Attendance reports (by student/class/date range).
- [ ] FE/mobile attendance entry.
- [ ] Low-attendance alerts (optional).
- **Deliverable:** Teachers record attendance; parents/students view.

## Phase 4 - Grades & Report Cards (Weeks 7-8)
**Goal:** Enter and publish grades.
- [ ] Subjects & grade scales.
- [ ] Grade entry (by teacher, per term).
- [ ] GPA/average calculations.
- [ ] Report card generation (PDF).
- [ ] FE/mobile grade views.
- [ ] Lock/publish workflow.
- **Deliverable:** Grades entered and report cards downloadable.

## Phase 5 - Communication & Notifications (Week 9)
**Goal:** Keep stakeholders informed.
- [ ] Announcements (school-wide/class-specific).
- [ ] In-app notifications.
- [ ] Email/SMS integration (optional).
- [ ] Parent portal basics.
- **Deliverable:** Announcements + notifications live.

## Phase 6 - Reporting & Dashboards (Week 10)
**Goal:** Insights for admins/teachers.
- [ ] Admin dashboard (counts, trends).
- [ ] Attendance & grade analytics.
- [ ] Export (CSV/PDF).
- [ ] Audit log viewer.

## Phase 7 - Testing, Hardening & Deployment (Weeks 11-12)
**Goal:** Production-ready.
- [ ] E2E test suite for critical flows.
- [ ] Security review (OWASP top 10, RBAC audit).
- [ ] Performance testing + optimization.
- [ ] Accessibility audit (WCAG 2.1 AA).
- [ ] Production deploy + monitoring.
- [ ] User docs / onboarding.
- **Deliverable:** v1.0 released.

---

## Milestone Summary

| Milestone | Phase | Target |
|---|---|---|
| M0 - Foundation | 0 | Week 1 |
| M1 - Auth | 1 | Week 3 |
| M2 - Core Entities | 2 | Week 5 |
| M3 - Attendance | 3 | Week 6 |
| M4 - Grades | 4 | Week 8 |
| M5 - Comms | 5 | Week 9 |
| M6 - Reporting | 6 | Week 10 |
| M7 - Release v1.0 | 7 | Week 12 |

---

## Risks & Mitigations

- **Scope creep** -> strict phase gates; defer nice-to-haves.
- **Tech stack churn** -> decide in Phase 0; ADRs for changes.
- **Data model mistakes** -> review schema before Phase 2; migrations from start.
- **Offline mobile complexity** -> start online-first; add offline incrementally.
- **Security gaps** -> RBAC tests + review before release.

---

## Status Tracking

Update checkboxes as work completes. For detailed task tracking, use GitHub Issues/Projects linked to phases.

*Last updated: project kickoff. Revise via PR with team consensus.*