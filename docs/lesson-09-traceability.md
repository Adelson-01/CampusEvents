# Lesson 09 — Hardening, Regression Testing, and Release Engineering

See [Project1-Traceability](Project1-Traceability.md) and [Production-Readiness](Production-Readiness.md).

- Date / environment: Pending
- Build and cumulative tests: Pending
- CI / artifact: Pending
- Audit / manual checks: Pending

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

## Manual

Work in two phases: verify local hardening and regression behavior using disposable records, then evaluate user experience and performance in the specified test environments. Live deployment verification belongs to Lesson 10. For each scenario, record the actor, database, clock, inputs, expected outcome, actual result and evidence reference. Use the scenario matrices and setup procedures below.

### Local hardening and regression

| Scenario | Prerequisites, inputs, and steps | Expected result and evidence |
| --- | --- | --- |
| Generic unexpected-error response | Disposable local non-Development run with verified local SQL connection; inject then remove a temporary `HomeController.Index()` fault, and test `/Home/Error` directly. | HTTP 500 for actual fault **and direct Error route**; generic error page without diagnostic leakage; cleaned source and rebuilt solution. |
| Public catalog eligibility | Visitor; seeded future Published, Draft, and Cancelled Events. Open `/Events`. | Only Published upcoming Events in normal browse; chronological ordering with tie-break; screenshot and known record IDs. |
| Search, filter, and bounded pagination | Enough matching Events for multiple pages; search title/location, select Category, choose 10/25/50, navigate First/Previous/Next/Last. | Criteria and size retained, current page/total indicated, no duplicates or unexpectedly loaded full result set; URLs and request/query evidence. |
| Invalid/out-of-range page and no-results | Request malformed, zero, negative, beyond-last pages and no-match filters. | First/last normalization as SRS §11 specifies, no-results message without page links, criteria preserved; captured paths and page state. |
| Published and Cancelled Details | Open future Published Event and known Cancelled direct URL. | Details include required data/availability; Cancelled record remains visible by direct link and unavailable for registration. |
| Visitor authentication transition | Open Participant route anonymously, authenticate, then logout via protected form. | Login flow with local return when practical; signed-out user cannot reuse protected route; response/redirect trace. |
| Participant Registration and duplicate | Participant on eligible future Published Event with available seat; register, then repeat. | First Registration persists and confirms; duplicate refused with feedback and no extra row. |
| Participant cancellation and persistence | Cancel own future Registration, refresh and revisit; optionally restart/redeploy through approved process. | Registration removed from current count; results persist after refresh and supported restart; before/after rows. |
| Last-seat and capacity guard | Use isolated controlled test data; normal full-event submission and any separately authorized concurrency demonstration. | Controlled full result, no capacity oversubscription; database count, environment, exact test method recorded. |
| Organizer ownership and lifecycle | Two Organizers owning distinct Events; create/edit Draft, Publish, edit Published, Cancel, delete eligible Draft. | Status/owner remain consistent with rules; direct foreign-ID request refused and no protected mutation. |
| Organizer Registration oversight | Owner reads list; foreign Organizer requests same Event ID; dual-role Organizer+Administrator requests it. | Owner/dual-role exception see correct names/counts; ordinary foreign Organizer receives established refusal; no data leakage. |
| Administrator access, authority, and Event cancellation | Anonymous Visitor and Participant attempt admin URLs; Administrator opens the same routes, lists multi-owner Events, and cancels another owner's future Published Event. | Visitor challenged for login, Participant redirected to Access Denied, Administrator access succeeds; eligible Event Cancelled with original `OrganizerId`; request/SQL evidence. |
| Organizer role grant/removal | Administrator changes `Organizer` membership of existing account; target signs out and in after each. | Fresh login reflects role; unrelated roles/account ID and prior Event owner keys preserved. |
| Category uniqueness and deletion | Administrator attempts case-variant Category name, edit of own unchanged name, in-use deletion, and unused deletion. | Correct validation/uniqueness; referenced Category and Events persist; unused Category may be deleted. |
| Form feedback and protected POSTs | Invalid Event form, capacity below active count, missing anti-forgery token on a safe test POST. | Understandable messages, valid values retained, missing token rejected, persisted rows unchanged. |


| Account POST request budget | Submit a permitted login/account-create POST with anti-forgery, then exhaust the test-specific policy and retry after replenishment. | Allowed request follows normal Identity response; refusal is HTTP 429 with retry guidance; rejected account creation writes no user row. |
| HTTP metadata logging and redaction | On an isolated host with the middleware logging category enabled, capture a public GET, a 429 account POST and a handled 500 fault; inspect restricted output using fictional secrets. | Method, path, final status and duration appear; request/response bodies, headers, cookies, tokens, query values and roster content do not; record sanitized evidence. |
| Identity lockout and account-policy review | Inspect `PasswordSignInAsync` parameters and Identity options; exercise a bounded invalid-login path. | Generic login feedback and documented lockout behavior; no account enumeration through response detail. |
| Dependency and tracked-input review | Run SDK-supported NuGet advisory listing and inspect tracked configuration/export files. | Findings and remediation decisions recorded; secrets, database dumps and roster exports absent from tracked evidence. |
| Restricted log and data review | Use fictional users for a denied roster request, role grant and controlled unexpected error; inspect diagnostics. | Only bounded actor/action/trace metadata where intended; no credentials, cookies or participant roster bodies. |
| Isolated database-outage handling | Interrupt test SQL availability in a disposable non-Development instance; invoke a database-backed view. | Generic browser fault response, restricted correlation metadata and recovery runbook route. |

### Accessibility, compatibility, and performance

| Scenario | Prerequisites, inputs, and steps | Expected result and evidence |
| --- | --- | --- |
| Navigation and keyboard access | Visitor/Participant/Organizer/Administrator; use Tab, Shift+Tab, Enter, Space through navigation, forms, pagination, and confirmations. | All core tasks possible without mouse-only interaction; meaningful labels, headings, page state, visible focus, operable controls. |
| Responsive and browser coverage | Two current major desktop browsers; representative common mobile and laptop widths. | Core page content usable without horizontal scrolling; record browser versions, widths, and representative screenshot evidence. |
| Requirement-level performance | Up to 500 Events and 2,000 current Registrations; approved single-user test environment. Time normal browse and Details with approved tool over repeated requests. | Approximate two-second target evaluated using actual durations, data volume, method, and context; mark pending when unavailable. |

### Deployment and persistence handoff

Record the local persistence results, Release artifact and required host configuration. Leave the live URL, production schema check and deployed smoke-test results pending for Lesson 10. Do not mark `AC-012` as met based on a local run or successful CI alone.

### Production security and operational readiness review

Perform the following checks only in a suitable isolated environment. Where a row requires the actual production host, record `PENDING — LESSON 10` and carry the check forward. Do not deploy CEMS for this lesson.


Review the following controls as a preparation checklist. Perform applicable checks locally using disposable credentials and an isolated database. Carry host-dependent checks forward to Lesson 10 and record them as NOT EXECUTED until observed. Record evidence and unresolved decisions in `docs/Production-Readiness.md`.

| Scenario | Procedure | Expected observation or decision |
| --- | --- | --- |
| HTTPS, cookie and proxy settings | Inspect the deployed response, scheme forwarding, `Secure`/`HttpOnly`/`SameSite` cookie attributes, and trusted-proxy configuration | Browser transport and session settings match the approved host's policy; no client-controlled forwarded-address trust |
| Authentication ticket after restart | Sign in, perform an approved restart, and access a protected view with the existing cookie | Expected continuity according to the key-ring/session policy; investigate unexpected sign-out or invalid tickets |
| Browser response headers | Inspect CSP/frame protection, `X-Content-Type-Options`, referrer exposure and HSTS in the approved HTTPS response | Header policy fits Razor forms and static assets; security headers do not disrupt core navigation |
| HTTP request diagnostics | Inspect metadata-only middleware configuration and approved sink; if enabled on the host, verify safe status/duration entries and access restrictions | No credential/body disclosure; field selection, retention and sink ownership documented, or explicit pending host decision |
| SQL Server runtime privilege | Connect with a safe test identity matching the runtime role, exercise authorized CEMS operations, and test a prohibited schema/instance action | Runtime queries succeed; administrative or migration operations are refused |
| Deployment migration authority | Inspect the approved migration step and actor; compare permissions with runtime identity | Migration identity is distinct and available only through the controlled release path |
| SQL outage | In an isolated host, interrupt the test SQL connection and request a normal page | Generic non-Development error, useful restricted correlation, and an incident runbook path |
| Recovery | Restore an authorized isolated backup to a separate database and inspect Events, Registrations, Identity, Category and migration records | Data at the chosen recovery point is usable and relationally consistent |
| Privileged identity incident | Walk through an Administrator self-grant followed by foreign roster access | Named containment owner, metadata preservation, session/credential decision, privacy escalation, restoration of controlled access |
| Vulnerability and sensitive-data review | Examine package-audit record, security-event samples, browser errors and stored evidence | Findings have decisions; no credential, cookie or roster-body disclosure in operational evidence |

For the restore case, capture the database identity, backup point, restore target and read-back queries. For a tabletop, capture which operator would run each step, the approval required, and any unanswered dependency. Compare deployment SOP, outage runbook and incident playbook: an operator should be able to locate the appropriate procedure directly from the observed situation.

### Verify the production-safe unexpected-error boundary

The isolated non-Development HTTP test `AccountBudget_RejectsExcessPosts_Recovers_AndDoesNotInsertRejectedAccount` registers a test-only fault controller, asserts the HTTP 500 generic error and excludes the fault marker and sensitive values from captured metadata logs. Run it with `dotnet test --filter FullyQualifiedName~AccountBudget_RejectsExcessPosts`. Inspect the actual result; never add a temporary throw or test endpoint to the deployed app. If the instructor requires a separate live local fault demonstration, use an isolated disposable database, set an explicitly approved `ApplicationTime__TimeZoneId` for Production, and remove temporary fault code before committing. Record actual evidence.

### Review usability, accessibility, and browser compatibility

Move through the matrix as a user rather than a source-code reader. Check primary links in each actor's navigation, a meaningful page heading, associated labels for every sampled form control, visible validation summaries/field messages, and keyboard-usable confirmation forms. Confirm that destructive actions occur only after a deliberate POST, not on GET or ordinary navigation. Check the page's current-number/total state and navigation for the chosen page size. Inspect longer content and administration tables at representative narrow widths; confirm neither content nor required action controls become unreachable.

For `NFR-COM-001`, record **at least two major desktop browsers** and the actual versions used. For `NFR-COM-002`, record the approximate tested viewport widths and whether normal content requires horizontal scrolling. Exercise both selected browsers independently as well as the representative viewport widths.

> **Screenshot placeholder — public pagination and preserved criteria**
>
> **Illustration needed:** Browser catalog with selected Category and search input, page size 25, current/total page state, and a Last/Previous navigation example.
>
> **Expected visible result:** Preserved criteria, readable paging state and visible keyboard focus on an available navigation control.
>
> **Application state:** Development or approved deployment seeded with sufficient matching Published future Events; selected page size 25.
>
> ![Expected public Event catalog with preserved filter, page size, and accessible paging controls](images/lesson-09/pagination-state.png)

### Measure the performance contract in its specified context

`NFR-PER-001` specifies an approximate two-second target under the approved scale and environment. Use the approved dataset and method. Record the relevant Event and current Registration counts, single-user condition, environment, browser/tool version, URL, repeated durations, and any warm-up or server startup effect. Treat browse and Details as separate measurements. Compare observed typical results against **approximately two seconds**; do not rewrite the SRS target into a different percentile or guarantee.

| Measurement context | Actual value |
| --- | --- |
| Approved environment and date | Pending |
| Event/current Registration counts | Pending |
| Browser or timing instrument | Pending |
| Browse URL and repeated request durations | NOT EXECUTED |
| Details URL and repeated request durations | NOT EXECUTED |
| Interpretation, caveats, and evidence location | Pending |

Record the query-composition review under `NFR-PER-002` and the measured durations, dataset, and environment under `NFR-PER-001`.

### Verify the Release handoff

Confirm the successful CI run, source commit, Release package and checksum. A checksum is a value calculated from the file contents; matching SHA-256 values help confirm that the package has not changed. Record the local actor-workflow and persistence evidence, and list any unresolved configuration or recovery decisions. In Lesson 10, use this record to deploy CEMS, verify the live workflows and prepare the midterm demonstration.
