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
