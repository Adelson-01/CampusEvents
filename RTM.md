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