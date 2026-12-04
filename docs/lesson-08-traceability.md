# Lesson 08 — Organizer Oversight and Administrator Workflows

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| `UC-006`, `FR-REG-009`, `FR-REG-010` | Registration projection, authorized Event lookup, read-only Razor view | New owner/foreign/dual-role HTTP cases and manual count: Not executed | IMPLEMENTED—UNVERIFIED | Includes SRS exception for Organizer+Administrator. |
| `FR-ADM-001`, `BR-AUT-003`, `BR-AUT-004` | Three Administrator-protected controller classes | Non-admin/anonymous direct HTTP requests: Not executed | IMPLEMENTED—UNVERIFIED | Verify authorization with real HTTP role/anonymous requests. |
| `FR-ADM-002`, `UC-007` | Existing-user Organizer grant/remove commands | Membership and fresh-session checks: Not executed | IMPLEMENTED—UNVERIFIED | Only Organizer role changes. |
| `FR-ADM-003`, `UC-008` | All-Event Administrator query and complete Razor view | Cross-owner/status HTTP and browser observations: Not executed | IMPLEMENTED—UNVERIFIED | Public and Organizer query scopes preserved. |
| `FR-ADM-004`, `FR-EVT-010`, `UC-008` | Cross-owner cancellation POST with `TimeProvider` | Eligible/ineligible state and unchanged owner tests: Not executed | IMPLEMENTED—UNVERIFIED | Exact-start boundary retained. |
| `FR-ADM-005`, `FR-ADM-006`, `BR-CAT-001` | Category forms, controller pre-check, explicit collation and unique index migration | SQL Server migration/duplicate-name tests: Not executed | IMPLEMENTED—UNVERIFIED | Migration must be inspected/applied to target database. |
| `FR-ADM-007`, `BR-CAT-002` | Confirmation GET, guarded POST, inherited Restrict foreign key | In-use and unused deletion tests: Not executed | IMPLEMENTED—UNVERIFIED | SQL Server FK is final relational backstop. |
| `FR-ACC-006`, `AC-006`, `AC-007` | Participant and Organizer protection retained; Administrator operations added | Cross-role HTTP and ownership matrix: Not executed for Lesson 8 | PARTIAL | Prior evidence must be reconciled before final project-wide status. |
| `AC-005`, `AC-009`, `AC-010` | Database constraints, controlled refusals, new/retained tests | Migration and cumulative suite results: Not executed | PARTIAL | Record observed outcomes for critical business, integrity, and access-control cases. |

## Verification evidence (record actual results)

- Date / environment: pending
- SQL preflight and migration: pending
- Build: pending
- Tests (total / passed / failed / skipped): pending
- Manual observations: pending

## Manual

Use distinct existing accounts for Organizer A, Organizer B, Administrator, ordinary Participant, and a dual-role Organizer/Administrator. Prepare at least one future Published Event with current Registrations, one Draft, one Cancelled, one already-started Published Event, an unused Category, and an Event-referenced Category. A controlled signed-in browser session and a fresh database query are complementary evidence sources.

| Scenario | Prerequisites, inputs, and steps | Expected result and evidence |
| --- | --- | --- |
| Owned registration view | Organizer A opens Registrations for an owned Event with two rows and Capacity 4. | Names/emails visible to A; current count 2, remaining 2; no write occurs. Observe the page values and persisted row count. |
| Forged ownership | Organizer A requests B's Event ID directly. | Established not-found response; no participant names/emails. URL/response and row check. |
| SRS dual-role exception | Account with Organizer+Administrator accesses another owner's Registration URL. | Allowed view for foreign Event; ordinary Organizer remains denied. |
| Role-protected routes | Anonymous/Participant/Organizer directly visit `/Admin`, `/Admin/Events`, `/AdminUsers`, `/AdminCategories`. | Login for anonymous; Access Denied for authenticated non-admin; no admin data. |
| Cross-owner cancellation | Administrator POSTs with token for future Published Event owned by B. | Status Cancelled; `OrganizerId` unchanged; original Event remains. Before/after row. |
| Ineligible cancellation | Administrator submits Draft, Cancelled, exact-start, and past Published IDs. | Controlled refusal; state and owner unchanged. Fixed-clock evidence where appropriate. |
| Anti-forgery rejection | Authenticated Administrator submits Cancel Event POST without a verification token. | HTTP 400; persisted Event status and `OrganizerId` remain unchanged. |
| Organizer grant and removal | Administrator grants then removes Organizer for an existing Participant; target signs out/in after each. | New session changes protected Organizer access; target identity and existing Event owner keys persist. |
| Category uniqueness | Create `Technology`; attempt `technology`; create `Arts`, rename first to `ARTS`; repeat unchanged-name Edit. | Case-variant conflicts rejected with field message; unchanged-name Edit accepted. SQL index retained. |
| Category deletion | Try Delete GET and direct POST on referenced Category; then delete a genuinely unused one. | GET never deletes; referenced Category and Events remain; unused Category deleted after valid POST. |
| Inherited regressions | Revisit catalog filters/10-25-50 pagination, Cancelled Details, Participant Register/Mine/Cancel, Organizer Edit/Publish/Cancel/Delete. | Earlier behavioral contracts retained with useful feedback and correct persisted state. |
| Accessibility spot check | Keyboard through list links, forms, feedback, and confirmation on narrow viewport. | Focus is visible, controls labeled, status/error text readable and usable without a UI library. |

Record the actual browser URLs, actor roles, SQL Server record IDs, observed outcomes, and diagnosed failures. Enter `Not executed` for any scenario that could not run.



## Additional exercise

The Administrator list projects current Registration counts in SQL using a row view model. Compare the count with a fresh database query.
