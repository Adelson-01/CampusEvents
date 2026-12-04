# Requirements Traceability Matrix (RTM)

## Lesson 01 — SRS to MVC

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status |
| --- | --- | --- | --- |
| SRS §3.1–3.2 | MVC solution, Program.cs, shared CSS, xUnit, Git | Initial build and application startup observed; broader acceptance remains open | PARTIAL |
| SRS §9.2 | GET /Events, controller, Razor, HTML | Record original Lesson 01 browser response evidence if available; later regression checks recorded below | PARTIAL |

## Lesson 02 — Relational Data and Public Event Catalog

| Requirement | Implementation | Verification | Status |
| --- | --- | --- | --- |
| UC-001 | Events catalog and Details | Browser inspection | PARTIAL |
| FR-SRH-001 / BR-EVT-005 | Published upcoming event query | Catalog automated test passed | VERIFIED |
| FR-SRH-002 | Chronological and ID ordering | Ordering automated test passed | VERIFIED |
| FR-SRH-003 | Event Details and HTTP 404 | Draft and missing event test passed; verify published Details manually | PARTIAL |
| FR-SRH-004 | Event details and configured capacity | Details view | PARTIAL |
| FR-SRH-008 | Cancelled event direct access | Future lesson | DEFERRED |
| BR-EVT-001 / BR-EVT-003 / BR-EVT-004 | Database constraints and foreign keys | Migration inspection | IMPLEMENTED-UNVERIFIED |
| BR-CAT-001 | Category name uniqueness | Future lesson | DEFERRED |
| BR-CAT-002 | Restricted category deletion | EF Core relationship mapping | IMPLEMENTED-UNVERIFIED |
| NFR-SEC-004–005 | User Secrets and controlled errors | Configuration review | PARTIAL |
| NFR-ACC-002–003 / NFR-COM-002 | Semantic HTML and responsive CSS | Browser inspection | PARTIAL |
| NFR-PER-001–002 | SQL filtering and ordering | EF Core SQL logs | PARTIAL |
| AC-001 / AC-005 / AC-008–011 / AC-013 | Persistence, migrations and tests | Regression suite | PARTIAL |

### Verification evidence

- Date: December 4, 2026
- Operating system: Windows
- Framework: .NET 10
- Database: SQL Server Express LocalDB
- Initial regression tests: 2 passed, 0 failed, 0 skipped
- Initial test duration: 11.3 seconds
- Build: Successful

## Lesson 03 — Search, Filtering, Pagination, and View-Specific Models

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| UC-001 | Events Index and retained Details | Browser catalog and Details scenarios: Not executed | PARTIAL | Registration availability and Cancelled Details remain open |
| FR-SRH-001–002 | EventsController.Index | SQL Server eligibility and ordering regression: Not executed | IMPLEMENTED—UNVERIFIED | Retained baseline; record regression output |
| FR-SRH-003 | Details action and View | Details 404 test and link walk: Not executed | IMPLEMENTED—UNVERIFIED | Retained behavior requires observed evidence |
| FR-SRH-004 / FR-SRH-008 | Details scope | Availability and Cancelled direct-link behavior pending | PARTIAL | Complete availability calculations and previously Published Cancelled-event Details visibility |
| FR-SRH-005–006 | Index predicates and GET form | Combined-filter test and browser criteria: Not executed | IMPLEMENTED—UNVERIFIED | Confirm intersection and public eligibility |
| FR-SRH-007 | Index empty state | Zero-match assertion and HTTP 200 browser check: Not executed | IMPLEMENTED—UNVERIFIED | Record response and visible message |
| FR-SRH-009 | Count, bounds, and navigation | Page cases and navigation checks: Not executed | IMPLEMENTED—UNVERIFIED | Record range, links, and carried criteria |
| SRS §11 | Page normalization | Boundary tests and malformed GET: Not executed | IMPLEMENTED—UNVERIFIED | Verify first, last, and empty page policies |
| NFR-PER-002 | Database query | Query inspection and bounded-row assertions: Not executed | PARTIAL | No measured performance evidence yet |
| NFR-ACC-001–003 / NFR-COM-002 | Razor and site.css | Keyboard and narrow-viewport inspection: Not executed | PARTIAL | Record actual accessibility and responsive observations |
| AC-001 / AC-010 | Catalog and automated checks | Full acceptance evidence: Not available | PARTIAL | Final-system acceptance remains open |

### Lesson 03 execution evidence

- Build: NOT EXECUTED
- Test suite: NOT EXECUTED (20 expected: 14 controller, 3 HTTP, 3 retained seed cases)
- Browser checks: NOT EXECUTED
- Date / host / endpoint / commit: record actual values after verification.
- Manual evidence procedure: [Lesson 03 verification](docs/lesson-03-traceability.md).

## Lesson 04 — Identity, Authentication, Roles, and Protected Access

Date: <execution-date>
Branch / commit: <reference-after-commit>
Application / test target: net10.0
Database environment: <sanitized Development endpoint or per-test LocalDB/SQL Server endpoint type>
Automated results: NOT EXECUTED (expected 30 cases if Lesson 03 baseline has 20). Record discovered / executed / passed / failed / skipped.
Manual observations: <browser and date, without secrets>

| SRS reference | Implementation | Check | Result |
| --- | --- | --- | --- |
| UC-002, FR-ACC-001–002 | Register action and Identity store | Registration and duplicate email | NOT EXECUTED |
| FR-ACC-003–004 | Login and SignInManager | Valid and invalid credentials | NOT EXECUTED |
| FR-ACC-005, NFR-SEC-003 | Logout POST | Logout and CSRF protection | NOT EXECUTED |
| FR-ACC-006, BR-AUT-001, BR-AUT-004 | Protected endpoints | Anonymous and role access | NOT EXECUTED |
| FR-ACC-007 | Local return URL processing | Local and external return URL | NOT EXECUTED |
| NFR-SEC-001–002 | Identity configuration and roles | Migration and protected access | NOT EXECUTED |
| NFR-SEC-004–005 | Secrets and safe error responses | Source review and UI errors | NOT EXECUTED |
| AC-002, AC-010 | Account and regression suites | HTTP, database and browser checks | NOT EXECUTED |

Migration upgrade: <user key and Event foreign-key comparison>


Additional verification (record actual results, never passwords or cookies):

- Migration: inspect `AddIdentityAuthentication` Up/Down, preserve `AspNetUsers.Id`, `Events.OrganizerId`, existing Event/Category rows and constraints. Compare before and after using the read-only SQL below.
- Automated: inherited controller, HTTP and seed tests; eight authentication HTTP cases; two additional tests for populated-schema upgrade and legacy administrator-email conflict. Check isolated database cleanup.
- Manual: Register with a disposable account, check duplicate/invalid forms, sign in, verify generic invalid-login feedback, verify signed-in identity on `/Participant`, Logout and repeat anonymous access, check AccessDenied HTTP 403 while signed in, and recheck public catalog/search/paging/Details/404.
- Test Organizer and Administrator separately; both may access `/Participant`, and only the appropriate role label appears. Check keyboard navigation and mobile viewport.
- Record execution date, endpoint type (LocalDB), build/test summary and sanitized browser observations.

Read-only migration comparison (run against your authorized Development database before and after):

```sql
SELECT Id, DisplayName FROM dbo.AspNetUsers WHERE Id = 'seed-organizer-001';
SELECT Id, OrganizerId FROM dbo.Events WHERE OrganizerId = 'seed-organizer-001' ORDER BY Id;
SELECT COUNT(*) AS UsersCount FROM dbo.AspNetUsers;
SELECT COUNT(*) AS CategoriesCount FROM dbo.Categories;
SELECT COUNT(*) AS EventsCount FROM dbo.Events;
```

After running Development seeding, an additional Administrator account is expected; compare migration before startup separately from seeding.


## Lesson 05 — Organizer Event Forms, Validation, and Ownership

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| `UC-005`, `FR-EVT-001–003` | `EventsController.Create`, `EventInputModel`, `Create.cshtml` | Create POST/Manage GET; persisted owner, Draft status, and created timestamp | `PARTIAL` | Draft creation and server-assigned ownership implemented; additional UC-005 management behavior remains tracked |
| `FR-EVT-005`, `BR-AUT-002` | `Manage`, `Manage.cshtml` | Unauthorized requests denied; owned list excludes foreign Events | `IMPLEMENTED—UNVERIFIED` | Owner-scoped query and role restriction |
| `FR-EVT-004`, `BR-EVT-001`, `BR-EVT-003–004` | `EventInputModel`, Category lookup, Create/Edit POST | Rejected required/whitespace, chronology, capacity and Category inputs; unchanged Event rows | `PARTIAL` | Field, time, capacity, and Category validation implemented for Draft Create/Edit |
| `FR-EVT-006`, `BR-AUT-004` | Edit GET/POST with ownership and Draft predicates | Owned Draft edit persists approved fields; foreign/Published/Cancelled GET/POST leave rows unchanged | `PARTIAL` | Owned-Draft Edit implemented; the wider FR-EVT-006 lifecycle scope remains tracked |
| `NFR-SEC-003`, `NFR-REL-001–002` | Antiforgery, guarded assignments and save | Tokenless POST rejected; valid write persists; rejected mutations leave rows unchanged | `IMPLEMENTED—UNVERIFIED` | Cross-feature security and reliability remain continuing obligations |
| `NFR-USA-002`, `NFR-ACC-001–003`, `NFR-COM-002` | Organizer Razor views and stylesheet | Keyboard focus, responsive layouts, labels, error feedback, and retained input values | `IMPLEMENTED—UNVERIFIED` | Accessible form recovery |
| `FR-SRH-009`, `FR-ACC-001–007`, `AC-010` | Inherited catalog, Identity and cumulative test suite | Search/pagination and authentication regression outcomes | `PARTIAL` | Retained catalog and account contracts |

### Observed evidence (complete after running)

- Date: pending
- Build: not executed
- Tests: not executed (record passed/failed/skipped and fixture cleanup)
- Manual: not executed (Organizer Manage, Create/Edit, invalid forms, denied access, catalog/account regression, keyboard and narrow viewport).

### Guided exercises

- Location added to the owned-event definition list; inspect desktop/mobile rendering.
- Equal start/end independent regression and tokenless Create regression included.
- Tampering: existing HTTP tests attempt a foreign Edit route and forged Create owner/status. Record actual results after execution.

### Decision paths

Create: Organizer role → antiforgery → input binding and validation → Category exists → resolve current owner → assign Draft, owner and timestamp on server → save → redirect to Manage. Invalid input returns the populated form; token or access failure prevents mutation.

Edit: Organizer role → antiforgery → resolve owner → query by ID, owner and Draft status → validate input and Category → update allowlisted fields only → save → redirect to Manage. Foreign or ineligible ID returns 404. Database foreign keys and timing/capacity checks remain the last integrity boundary.

Possible refactoring: extract common field mapping and validation helpers, but keep owner/status checks at the individual mutation boundary. Rerun all public catalog, account, ownership, validation and persistence tests after such a change.


# Lesson 06 — Event Lifecycle, Business Rules, and Protected Mutations

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| `UC-005`, `FR-EVT-007`, `BR-EVT-002` | `EventsController.Publish`, Manage POST form, injected clock | Publish success, status mismatch, exact/past start, own/foreign ID tests; SQL snapshots | IMPLEMENTED—UNVERIFIED | Verify actual current-state eligibility and persisted transition |
| `FR-EVT-008`, `BR-EVT-005`, `FR-SRH-001–002`, `FR-SRH-009` | Inherited Index `search/categoryId/page/pageSize` query | Search/filter/page-size tests before/after Publish and Cancel; browser records | IMPLEMENTED—UNVERIFIED | Preserve 10/25/50 page-size behavior and deterministic ordering |
| `FR-EVT-009`, `BR-EVT-006` | `EventsController.Cancel`, Manage POST form | Cancel success, repeated request, exact/past start, ownership tests | IMPLEMENTED—UNVERIFIED | Must compare saved row before/after each refusal |
| `FR-EVT-010`, `FR-SRH-008`, `BR-EVT-007` | Persisted Cancelled state; Details accepts Published/Cancelled only | Direct link HTTP 200, visible cancellation notice, catalog exclusion, republish refusal | IMPLEMENTED—UNVERIFIED | Cancelled is terminal; Draft Details returns 404 |
| `FR-EVT-011`, `BR-EVT-008` | Delete confirmation GET; guarded `DeleteConfirmed` POST | GET-no-write, valid Draft POST, wrong-state and foreign-ID checks | PARTIAL | Requires a current-Registration count check |
| `FR-EVT-004`, `FR-EVT-006`, `BR-EVT-009–010` | Draft/Published Edit GET/POST; original input/Category validation; Cancelled rejection | Valid Published update, forged fields, invalid Category, Cancelled Edit tests | PARTIAL | Requires an authoritative current-Registration count and capacity floor |
| `FR-EVT-005`, `FR-ACC-006`, `BR-AUT-001–002`, `BR-AUT-004` | Owned Manage and per-action role/ownership checks | Real HTTP auth, ownership and direct POST tests | PARTIAL | This implementation secures the Organizer endpoints; the SRS also covers Participant and Administrator endpoints |
| `NFR-SEC-001`, `NFR-SEC-003` | Role and owner guards; POST antiforgery | Missing-token, anonymous, non-Organizer, forged-ID requests | IMPLEMENTED—UNVERIFIED | Confirm checks remain server-enforced even without UI control |
| `NFR-USA-003–004`, `NFR-ACC-001–003` | Confirmation View; error/status messages; semantic controls and CSS | Keyboard, focus, viewport, accessibility and feedback observations | IMPLEMENTED—UNVERIFIED | Record focus order, announcement behavior, and clarity of destructive controls |
| `NFR-REL-001–002`, `AC-003`, `AC-005`, `AC-009–010` | Guarded mutations, persisted Event entity, cumulative test suite | Test output, SQL row comparisons, manual browser observations | PARTIAL | Lifecycle checks address one authorization-sensitive workflow; the SRS also requires registration/capacity coverage |

## Verification evidence (record actual results)

- Date / environment: pending
- Build result: pending
- Test count / passed / failed / skipped: pending
- Manual observations: pending
- SQL row comparison: pending

## Manual

Use an authorized Development database with clearly identified disposable Events and the existing seeded Organizer. For ownership checks, use a second, separately authenticated Organizer account created in an approved local test environment. Record Event IDs, initial persisted states, application-local time, browser responses, actual observed feedback, and resulting persisted fields. Use disposable Event IDs, send direct HTTP requests for protected operations, and inspect the resulting persisted state.

| Scenario | Prerequisites, inputs, and steps | Expected result and evidence |
| --- | --- | --- |
| Publish a future Draft | Sign in as owner; create a valid Draft starting after the current application-local time; open Manage and submit Publish | POST redirects to Manage; success feedback; status persisted as Published. Record ID, before/after database state, and browser capture |
| Published discovery with existing pagination | Prepare at least 26 Published upcoming Events matching the same search text and Category, including the newly Published Event; open `/Events` with those filters and page size 25; use Next and Previous | Two or more pages are available; eligible Events appear on the expected pages, and search, Category, and page-size selections persist across navigation |
| Refuse nonfuture publication | Use an owned Draft starting exactly at now or earlier; send an authorized Publish POST directly with real token | Controlled refusal and unchanged Draft row; record request response and persisted snapshot |
| Refuse repeated Publish | Publish once, then submit another valid POST to the same ID | Controlled refusal; status remains Published; no new transition |
| Cancel a future Published Event | Use owned future Published Event, submit Cancel POST | Status becomes Cancelled, original ID/other columns remain, feedback appears; record database snapshot |
| Check Cancelled direct Details | Copy URL before cancellation; after Cancel, open known `/Events/Details/{id}`; search public catalog for same Event | Details shows Cancelled with HTTP 200; public browse/search excludes it. Capture both results |
| Refuse invalid cancellation | Submit Cancel on an owned Draft, Cancelled Event, and Published Event exactly at or after its start | Controlled refusal; no deletion or status change. Record each starting state and actual outcome |
| Safe deletion confirmation | Open Delete on an owned Draft; inspect title/status/irreversibility message; choose Keep Event | Confirmation GET does not write; Event remains; leaving page is safe |
| Confirm Draft deletion | Reopen the confirmation and submit **Permanently Delete Draft** | POST redirects with feedback; the exact Draft ID is absent from the database; unrelated rows remain |
| Reject wrong-state deletion | Send Delete GET and DeleteConfirmed POST for owned Published and Cancelled IDs | GET is not found; POST refuses mutation; each row remains in its previous status |
| Published Edit | Edit owned Published Event's title/location/capacity using valid fields; forge extra `Status` and `OrganizerId` keys for an additional direct POST probe | Allowed fields update; original owner, Published status, and CreatedAt stay unchanged; Category validation still applies |
| Invalid Published Edit | Submit nonexistent Category or invalid end-before-start values | Form returns validation feedback with attempted values and Category options; no partial persistence |
| Reject Cancelled Edit and republish | Attempt Edit GET/POST and Publish POST on owned Cancelled Event | Controlled refusal; no status change or data update |
| Enforce ownership | Sign in as Organizer B; alter route IDs to Organizer A's Draft/Published Events across Publish, Cancel, Delete, and Edit POSTs | Each target is refused; no Event A mutation. Capture URL, resulting status, and unchanged database snapshot |
| Enforce authentication and forgery protection | As anonymous visitor and signed-in non-Organizer, try lifecycle endpoints; as Organizer, submit POST without antiforgery token | Expected authentication/authorization redirects or refusal and token rejection; no state change |
| Retain authentication and Create | Verify Registration, Login, generic invalid-login response, POST Logout, Create validation, and server-assigned Draft owner/status | Existing Lesson 4–5 behavior remains; record the actual outcomes |
| Retain catalog and Details boundaries | Test 10/25/50 page sizes, ordering, search retention, invalid page size, Draft Details, and nonexistent Details ID | Previously supported catalog controls still work; public Draft and missing Details remain 404 |
| Accessible interaction and responsive display | Use keyboard only on Manage and Delete; inspect focus, form labels, buttons, notices, narrow viewport, and screen reader if available | All actions discoverable and operable; destructive language explicit; feedback readable and visibly associated with the outcome |

For equality and one-second time boundaries, use the fixed-clock test host and isolated database. In the Development browser, choose known future or past times, inspect the POST, antiforgery token, redirect or refusal response, and subsequent GET, and compare the persisted Event state.

<br>

## Note

For a safe GET to the POST-only DeleteConfirmed route, MVC may report 404 or 405. The regression accepts either rejection status and requires the persisted row to remain unchanged. No registration-dependent safeguards are claimed until Lesson 07.


# Lesson 07 — Participant Registration, Capacity, and Reliability

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| `UC-003`; `FR-REG-001`–`FR-REG-005`; `BR-REG-001`–`BR-REG-004` | `Registration`, `RegistrationService`, protected Register POST, SQL Server indexes/transaction | Relational outcomes, successful and rejected HTTP POSTs, SQL rows; Not executed | IMPLEMENTED—UNVERIFIED | Capacity and final-seat claims require observed relational evidence |
| `UC-004`; `FR-REG-006`–`FR-REG-008`; `BR-REG-005`–`BR-REG-006` | Mine, owner-scoped Cancel, derived counts | HTTP ownership test, cancellation browser/SQL checks; Not executed | IMPLEMENTED—UNVERIFIED | Verify exact-start and Cancelled Event scenarios |
| `FR-SRH-004`; `FR-SRH-008` | Details view model and persisted counts; retained Cancelled visibility | Direct and HTTP Details tests, manual UI; Not executed | IMPLEMENTED—UNVERIFIED | Keep public Catalog predicates and 10/25/50 paging unchanged |
| `FR-EVT-011`; `BR-EVT-008` | Transactional Draft Delete POST and Registration existence check | HTTP anomalous Draft test; Not executed | IMPLEMENTED—UNVERIFIED | Retain ownership and Draft status guard |
| `FR-EVT-004`; `FR-EVT-006`; `BR-EVT-009` | Owned Edit transaction and current Registration count floor | Published Capacity floor, ordered and competing Register/Edit HTTP tests; Not executed | IMPLEMENTED—UNVERIFIED | Revalidate previously inherited Edit behavior |
| `NFR-REL-001`–`NFR-REL-003`; `AC-005`; `AC-009` | SQL Server persistence, constraints, coordinated writers, controlled rejections | Relational and contention procedures; Not executed | PARTIAL | Check successful, rejected, and competing writes against the persisted invariant |
| `AC-004` | Participant Register, Mine, Cancel | End-to-end browser and database scenarios; Not executed | IMPLEMENTED—UNVERIFIED | Lesson-slice registration flow needs real evidence |
| `AC-010` | Existing cumulative test suite plus added registration tests | Full suite and independent discovery output; Not executed | PARTIAL | Record cumulative critical behavior and authorization cases from the actual runner |
| `FR-ACC-006` | Participant/Organizer authorization retained | Prior tests plus new role/ownership scenarios; Not executed for new slice | PARTIAL | Current scope covers Participant and Organizer operations; full acceptance includes Administrator scope |

## Verification evidence (record actual results)

- Date / environment: pending
- Build result: pending
- Migration inspection and application: pending
- Test count / passed / failed / skipped: pending
- Manual observations: pending
- SQL lock observation: pending

## Manual

Use an authorized Development dataset with known Event IDs and at least two separately authenticated users. For each scenario record the Event status, start time in application-local time, initial Registration rows, HTTP result or visible message, final persisted rows, and the actual observation date. Do not perform destructive or contention scenarios on production data.

| Scenario | Prerequisites, inputs, and steps | Expected result and evidence |
| --- | --- | --- |
| Registration — valid enrollment and availability | Published Event starting in the future, Capacity 2, zero Registrations; sign in as Participant A, open Details, submit Register | Details redirect with confirmation; one persisted row, current 1, remaining 1; record Details and database state |
| Registration — duplicate enrollment | Same signed-in Participant A, same Event; submit another authorized Register POST | Controlled duplicate feedback and one current User/Event row; record HTTP response and unique-index query |
| Registration — full Event | Register Participant B for last place; attempt as a third distinct signed-in user | No new Registration; full-capacity message and persisted count 2; record Event and Registration rows |
| Registration — ineligible Event | Use distinct Draft, Cancelled, and started Event IDs; attempt authenticated Register POST directly with a valid token | Events catalog displays the unavailable alert; zero new rows, including equality at start time; Draft Details remains protected |
| Security — anonymous or tokenless POST | Send Register POST without authentication; then signed-in POST without antiforgery token | Login redirect or HTTP 400 respectively; no persisted row |
| Ownership — My Registrations scope | Prepare two users with separate Registrations; sign in as each and open Mine | Each sees only their own rows; browser captures and SQL scope check |
| Cancellation — own row before start | Sign in as owner of a current Registration; submit Cancel | Redirect with success; owned row removed; next Details count decreases; capture before/after |
| Cancellation — foreign Registration ID | As Participant A, POST Cancel using Participant B's Registration ID with a valid token | Not found; Participant B's row remains; record HTTP and SQL state |
| Cancellation — started Event | Use owned Registration whose Event start equals or precedes controlled now; POST Cancel | Controlled refusal; row remains |
| Cancellation — Cancelled Event before start | Sign in as current Registration owner for a Cancelled Event with future scheduled start; POST Cancel | Allowed cancellation and removed row, even though no new registration may be created |
| Organizer — Draft deletion guard | Insert a current test Registration for owned Draft directly into disposable data; submit DeleteConfirmed | Controlled refusal; both Event and Registration survive |
| Organizer — Published Capacity floor | Own Published Event with 2 Registrations; submit Edit with Capacity 1 | Field-level error and unchanged persisted Event; confirm previously valid fields are retained |
| Organizer — valid Capacity update | Same owned Event, submit Edit with Capacity 2 or higher | Accepted edit; persisted owner/status unchanged; count remains within Capacity |
| Concurrency — competing final seat | Future Published Capacity 1 Event, two independently authenticated participants, separate requests released together | Exactly one new Registration persists and the other request receives Full; record both outcomes and final rows |
| Concurrency — Register versus Edit | With Capacity 2 and one current Registration, simultaneously submit a Register POST and an Edit to Capacity 1 | Final count and Capacity both equal 1 or both equal 2; inspect the corresponding feedback and SQL rows |
| Regression — public and lifecycle | Browse with search, Category, page sizes 10/25/50; open known Cancelled Details; verify Organizer lifecycle and POST Logout | Previously accepted routes, state-specific access, pagination/filter retention, and feedback remain intact |
| Interface — semantic and keyboard | Navigate Details, login link, Register, My Registrations, and Cancel using keyboard and accessible names | Focus visible, descriptive buttons, native POST forms, status/alert text; record browser observations |

> **Screenshot placeholder — registration confirmation and capacity change**
>
> **Illustration needed:** Details immediately after an authenticated successful Register POST and redirected message.
>
> **Expected visible result:** Registration confirmation, current registration count increased, remaining count decreased, and View My Registrations available for the signed-in user.
>
> **Application state:** Development, future Published Capacity 2 Event, authenticated successful registrant, successful database insert.
>
> ![Expected confirmation on Event Details after a committed registration](images/lesson-07/registration-confirmation.png)

### Observe SQL Server lock coordination with two sessions

Use an **authorized disposable SQL Server test database** containing an eligible future Published Event, at least one available place, and an authenticated Participant who has not registered for it. Session A is a SQL query connection; session B is the application's Register request, using a different database connection.

**Session A — acquire and hold the Event lock.** Identify the Event ID in the disposable database, substitute it below, and execute these statements in one SQL query connection. Confirm that the `SELECT` returns the expected Event row. Keep this connection open with its transaction active.

```sql
-- Session A: replace 17 with the verified Event ID in the disposable database.
DECLARE @EventId int = 17;
BEGIN TRANSACTION;
SELECT [Id], [Capacity] FROM [Events] WITH (UPDLOCK, HOLDLOCK) WHERE [Id] = @EventId;
```

**Session B — observe the competing request.** In a separately authenticated browser session or HTTP client, submit a valid antiforgery-protected `POST /Registrations/Register/{id}` for the same Event. Observe that the pending request waits for session A's lock. Keep session A's transaction open while recording the wait.

**Session A — release the lock.** Execute this statement in **the same query connection** that acquired the lock, after observing session B's pending request:

```sql
COMMIT TRANSACTION;
```

**Session B — confirm the result.** Observe the redirect and registration confirmation for an eligible Event with available capacity, then query committed Registrations and Event Capacity using a fresh connection. Record the Event ID, blocker and waiter sessions, lock release, HTTP result, and resulting rows. If the experiment is interrupted, roll back session A's still-active transaction in its original connection before ending the session.

## Scope

The simultaneous-start tests check outcomes and persisted invariants, not proof of lock waiting. Later Lesson 09 coordinates additional lifecycle and cancellation interleavings.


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


## Lesson 10 — Cloud Deployment and Midterm Delivery

| Requirement | Implementation / Evidence | Status |
| --- | --- | --- |
| UC-001–UC-008; AC-001–AC-007 | Deployed HTTPS actor workflows | Pending live verification |
| NFR-SEC-001–005; AC-009 | HTTPS, OIDC, scoped SQL identity, protected configuration | Pending host verification |
| NFR-REL-001–003; AC-008 | SQL persistence and concurrency regressions | Pending live and CI evidence |
| AC-010 | CEMS CI test TRX | Pending CI run |
| AC-011 | Production readiness and host-dependent checks | Pending |
| AC-012 | Deployed URL and release evidence | Pending |
| AC-013 | README and operations SOP | Pending verified instructions |

Record actual date, commit SHA, CI/CD run URLs, TRX test counts, SHA-256, deployment URL, schema migration approval, live results, key persistence, and any blockers. Do not include credentials or real participant data.

