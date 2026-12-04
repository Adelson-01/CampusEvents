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
