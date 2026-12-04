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
