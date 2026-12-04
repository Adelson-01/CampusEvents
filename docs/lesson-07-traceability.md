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
