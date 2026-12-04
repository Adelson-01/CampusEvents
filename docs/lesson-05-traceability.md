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
