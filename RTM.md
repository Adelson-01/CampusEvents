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

