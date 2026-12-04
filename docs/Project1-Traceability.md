# Project 1 — CEMS traceability and acceptance evidence

## Requirement status legend

- PLANNED: requirement-related implementation is scheduled.
- DEFERRED: requirement-related work has an explicit approved deferral.
- PARTIAL: only part of the required scope is complete or supported by observed results.
- IMPLEMENTED—UNVERIFIED: implementation exists; the relevant observed check is outstanding.
- VERIFIED FOR LESSON SLICE: a bounded behavior has been observed successfully.
- FAILED: an executed check did not meet its expected result.

Place pending procedures in the verification/evidence field and enter their observed results after execution.

## Inherited evidence

See [root RTM](../RTM.md) and Lesson 03–08 traceability records. Preserve original dates and results. Do not replace observed evidence with estimates.

## Requirement and acceptance records

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| `UC-001`, `FR-SRH-001`–`FR-SRH-009`, `AC-001` | Public `EventsController`, `EventSearchViewModel`, Index/Details Razor, SQL query | Inherited catalog tests; final filter, 10/25/50, boundary and deployed checks: NOT EXECUTED in Lesson 9 | PARTIAL | Reconcile existing observed tests and live browse evidence; do not replace paging with fixed ten rows. |
| `UC-002`, `FR-ACC-001`–`FR-ACC-007`, `AC-002` | Identity controllers, login/registration/Logout, cookie configuration | Inherited Identity HTTP tests; actual cumulative run and deployed login: NOT EXECUTED | PARTIAL | Use generic invalid-login messages and local return behavior. |
| `UC-005`, `FR-EVT-001`–`FR-EVT-011`, `BR-EVT-001`–`BR-EVT-010`, `AC-003` | Event forms, owner-scoped actions, lifecycle transitions | Inherited lifecycle tests; local browser scenarios: NOT EXECUTED; deployment deferred to Lesson 10 | PARTIAL | Preserve eligible Edit, Publish, Cancel, Draft delete, and time rules. |
| `UC-003`, `UC-004`, `FR-REG-001`–`FR-REG-008`, `AC-004` | Registration service/controller, My Registrations | Inherited service/HTTP tests; final refresh and live test: NOT EXECUTED | PARTIAL | Includes duplicate, status, start-time, and cancellation refusal. |
| `BR-REG-002`–`BR-REG-004`, `BR-EVT-009`, `BR-CAT-001`–`BR-CAT-002`, `AC-005` | SQL Server constraints, Registration transaction, Category migration and guard | Existing relational tests; final execution: NOT EXECUTED | PARTIAL | Record separate forced-contention evidence if performed. |
| `UC-006`, `FR-REG-009`, `FR-REG-010`, `AC-006` | Organizer Registration view and authorized Event-first query | Owner/foreign/dual-role HTTP test; final browser checks: NOT EXECUTED | PARTIAL | Explicit SRS dual-role exception. |
| `UC-007`, `UC-008`, `FR-ADM-001`–`FR-ADM-007`, `AC-007` | Administrator Events, user-role, and Category modules | Existing admin tests; local checks: NOT EXECUTED; deployed checks deferred to Lesson 10 | PARTIAL | Confirm case-insensitive uniqueness, role refresh, owner retained. |
| `NFR-REL-001`, `AC-008` | EF Core persisted state and migration history | Refresh/restart or approved redeploy persistence: NOT EXECUTED | PARTIAL | Record the database-backed result across refresh or approved restart. |
| SRS §11, `NFR-SEC-005`, `AC-009` | Controlled form/business/authorization responses; shared Error view/handler | Negative tests and non-Development fault check: NOT EXECUTED | PARTIAL | Separate expected refusals from unexpected exceptions. |
| `AC-010` | `tests/CampusEvents.Tests/` cumulative critical tests | Full test run; discovered case and pass/fail counts: NOT EXECUTED | IMPLEMENTED—UNVERIFIED | Actual execution mandatory; include capacity and authorization-sensitive cases. |
| `NFR-SEC-001` | Role and owner guards on protected endpoints | Direct HTTP and browser role/owner tests: NOT EXECUTED | IMPLEMENTED—UNVERIFIED | Enforce server role and ownership checks on every protected route. |
| `NFR-SEC-002` | ASP.NET Core Identity password handling | Framework/config review and authentication tests: NOT EXECUTED | IMPLEMENTED—UNVERIFIED | No plaintext password persistence. |
| `NFR-SEC-003` | Anti-forgery form/tag-helper validation | Missing-token mutation tests/audit: NOT EXECUTED | IMPLEMENTED—UNVERIFIED | Check *all* applicable state-changing forms. |
| `NFR-SEC-004` | User secrets, ignored local configuration, host-provided production settings | Repository and deployment secret review: NOT EXECUTED | PARTIAL | No credential values in source control/evidence. |
| `NFR-PER-001` | Normal public browse/Details routes | Approved dataset up to 500 Events/2,000 Registrations; elapsed measurements: NOT EXECUTED | PARTIAL | Approximately two seconds under specified single-user conditions. |
| `NFR-PER-002` | Database-composed filtered/paged public query | Query review and SQL/HTTP observation: NOT EXECUTED | IMPLEMENTED—UNVERIFIED | Page size 10/25/50, filtering before materialization. |
| `NFR-USA-001`–`NFR-USA-004` | Role navigation, validation and operation feedback, confirmation forms | Actor/browser task matrix: NOT EXECUTED | PARTIAL | Observe actual usability and clear feedback. |
| `NFR-ACC-001`–`NFR-ACC-003` | Semantic Razor labels/headings and paging controls | Markup + keyboard focus/operation checks: NOT EXECUTED | PARTIAL | Include public page state and keyboard pagination. |
| `NFR-REL-002`, `NFR-REL-003` | Validation/authorization guards and transactional capacity | SQL/HTTP negative cases and final-seat evidence: NOT EXECUTED | PARTIAL | Rejected changes must be atomic; count must not exceed capacity. |
| `NFR-COM-001`, `NFR-COM-002` | Razor responsive pages and project-owned CSS | Two browsers and mobile/laptop viewport check: NOT EXECUTED | PARTIAL | Record versions and widths. |
| `AC-011` | Security, usability, accessibility, reliability, compatibility checks above | Final combined NFR results: NOT EXECUTED | PARTIAL | Mark this criterion met after the corresponding quality checks have been observed. |
| `AC-012` | Release artifact and approved deployment | Release handoff: record actual CI evidence; live URL, migration, startup and smoke checks: NOT EXECUTED | PARTIAL | Complete deployed verification in Lesson 10. |
| `AC-013` | Root `README.md`, repository layout and test/database instructions | README readability, commands/path review: NOT EXECUTED | IMPLEMENTED—UNVERIFIED | Validate actual prerequisites, TargetFramework, and setup steps. |

## Lesson 09 observed evidence

- Date / environment: Pending
- Discovered / passed / failed / skipped: Pending
- Build / launch: Pending
- CI run URL / commit / artifact SHA-256: Pending
- Manual scenarios / browser / viewport / performance: Pending
- Deployment verification: Pending (Lesson 10)

See [Production readiness](Production-Readiness.md).
