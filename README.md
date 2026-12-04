# Campus Events Management System (CEMS)

Course Project #1 — COMP2052

Server-rendered ASP.NET Core MVC application for managing campus events.

## Prerequisites

- .NET 10 SDK
- Git
- SQL Server Express LocalDB (Windows)

## Development setup

Run the following commands from the solution root.

```powershell
dotnet restore
dotnet tool restore
sqllocaldb start MSSQLLocalDB
```

## Database configuration

```powershell
dotnet user-secrets init --project src/CampusEvents
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\MSSQLLocalDB;Database=CampusEventsDb;Trusted_Connection=True" --project src/CampusEvents
```

## Lesson 04 — local classroom accounts

The Development startup needs two distinct classroom accounts. Configure them in the existing User Secrets store before running the app. Use strong, unique local passwords; the values below are placeholders, never literal passwords to use. Do not commit credentials.

```powershell
dotnet user-secrets set "SeedAccounts:Administrator:Email" "admin@campus.local" --project src/CampusEvents
dotnet user-secrets set "SeedAccounts:Organizer:Email" "organizer@campus.local" --project src/CampusEvents
$adminPassword = [System.Net.NetworkCredential]::new("", (Read-Host "Administrator password" -AsSecureString)).Password
dotnet user-secrets set "SeedAccounts:Administrator:Password" $adminPassword --project src/CampusEvents
$organizerPassword = [System.Net.NetworkCredential]::new("", (Read-Host "Organizer password" -AsSecureString)).Password
dotnet user-secrets set "SeedAccounts:Organizer:Password" $organizerPassword --project src/CampusEvents
Remove-Variable adminPassword,organizerPassword
```

Use a private terminal. User Secrets is local Development storage, not a production secret vault. Existing classroom passwords are preserved by seeding; subsequent changes require authorized password reset. The Organizer retains the original `seed-organizer-001` ID.

For the Lesson 04 upgrade, generate `AddIdentityAuthentication` only if it has not already been created, inspect the generated migration, then apply it. Preserve existing rows and the Events organizer FK; do not drop the Development database.

## Apply database migrations

```powershell
dotnet ef database update --project src/CampusEvents --startup-project src/CampusEvents -- --environment Development
```

## Build, test and run

```powershell
dotnet build
dotnet test
dotnet run --project src/CampusEvents
```

## Current features

### Lesson 01

- ASP.NET Core MVC architecture
- Shared navigation and custom CSS
- Home, Privacy and Events pages
- xUnit testing

### Lesson 02

- Entity Framework Core
- SQL Server relational database
- Database migrations
- Development seed data
- Published upcoming event catalog
- Individual event details
- Controlled HTTP 404 responses
- Isolated SQL Server regression tests

### Lesson 03

- Search by Event title or location and filter by Category.
- Database-side pagination (10, 25 or 50 Events per page), deterministic ordering and result ranges.
- Filter-preserving First, Previous, Next and Last navigation; clear and empty states.
- Controlled HTML HTTP 400 for invalid page sizes.
- Isolated SQL Server controller and HTTP regression tests (including retained seed tests).

Run the suite from the solution root with `dotnet test`. LocalDB is the default test endpoint; the tests use their own GUID-named databases. Do not point `CEMS_TEST_SQLSERVER` at an application or production database. See [Lesson 03 verification](docs/lesson-03-traceability.md) and [RTM](RTM.md).

No new EF migration is required for Lesson 03.

### Lesson 04

- ASP.NET Core Identity accounts, registration and login.
- Authenticated Participant area; independent Organizer and Administrator roles.
- Development-only role/account seeding preserving existing Event ownership.
- Antiforgery-protected Logout POST, local return URL checks and access-denied page.
- Real HTTP regression tests using isolated SQL Server databases, plus migration-preservation and seed-conflict checks.

Run account scenarios through HTTPS:

```powershell
dotnet dev-certs https --trust
dotnet run --project src/CampusEvents --launch-profile https
```

See [Lesson 04 evidence and checks](docs/lesson-04-traceability.md) and [RTM](RTM.md). The generated `AddIdentityAuthentication` migration and model snapshot must be committed before repository handoff.

### Lesson 05

- Organizer-only management list and Create/Edit forms.
- Draft creation with server-assigned owner, status and creation time.
- Owned-Draft editing, validation, retained input and antiforgery protection.
- Isolated SQL Server HTTP regressions for role, ownership and persistence.

No new migration is required. Sign in with the configured Development Organizer account and open Organizer Events. See [Lesson 05 verification](docs/lesson-05-traceability.md).

### Lesson 06

- Organizer lifecycle commands: publish a future Draft, cancel a future Published Event, and permanently delete an owned Draft after confirmation.
- Owned Draft and Published editing; Cancelled Events cannot be edited or republished.
- Cancelled Event Details remain accessible by direct link while the public catalog excludes Cancelled Events.
- POST antiforgery, ownership and state/time guards; redirect feedback and lifecycle HTTP regression tests.

No new migration or package is required. Registration-dependent deletion and capacity checks remain pending for Lesson 07. See [Lesson 06 verification](docs/lesson-06-traceability.md).

### Lesson 07

- Current registrations, participant registration/cancellation, My Registrations and live availability.
- SQL Server transaction and Event row locks serialize registration capacity decisions with Organizer capacity edits; a unique User/Event index prevents duplicate current registrations.
- Draft deletion is refused while registrations exist. Existing authentication, catalog and lifecycle behavior retained.
- Generate and inspect the `AddParticipantRegistrations` EF migration on the existing Lesson 06 branch baseline before applying it. Do not drop the development database.
- See [Lesson 07 verification](docs/lesson-07-traceability.md).

### Lesson 08

- Organizer registration oversight is owner-scoped; foreign registrations require both Organizer and Administrator roles. Administrator-only users cannot access participant details.
- Administration supports all-Event oversight with pagination and current registration counts, eligible cancellation, existing-user Organizer role membership, and Category CRUD.
- Before generating `EnforceCategoryNameUniqueness`, run [Category preflight SQL](docs/lesson-08-category-preflight.sql) on the intended Development database. Inspect the migration: `Categories.Name` becomes non-null `nvarchar(100)` with explicit case-insensitive collation and a unique index. Preserve existing relationships and data.
- See [Lesson 08 verification](docs/lesson-08-traceability.md). Role changes require a fresh sign-in for deterministic session verification. Concurrent lifecycle coordination is addressed in Lesson 09.

## Security

Development connection settings are stored using User Secrets.

Production credentials, passwords, local databases and
generated build files must not be committed to GitHub.


## Lesson 09 — Release engineering

The application targets .NET 10; use its actual SDK and project paths rather than the lesson's renamed .NET 11 example. The new changes do not require an EF migration. For Production configure an approved `ApplicationTime:TimeZoneId`, protected SQL runtime connection, persistent Data Protection keys and host TLS/proxy policy. Development seed accounts remain Development only.

```powershell
dotnet restore .\CampusEvents.slnx
dotnet build .\CampusEvents.slnx -c Release --no-restore
dotnet test .\tests\CampusEvents.Tests\CampusEvents.Tests.csproj -c Release --no-build
dotnet package list .\src\CampusEvents\CampusEvents.csproj --vulnerable --include-transitive
dotnet package list .\tests\CampusEvents.Tests\CampusEvents.Tests.csproj --vulnerable --include-transitive
dotnet publish .\src\CampusEvents\CampusEvents.csproj -c Release --no-build -o .\artifacts\CampusEvents-Release
```

CI `.github/workflows/cems-ci.yml` checks the lesson-09 push and PRs to main, and is reusable by CD. It builds, runs actual SQL Server LocalDB tests, publishes a Release ZIP and records SHA-256 only after success. No Azure secrets in CI.

- [Final traceability](docs/Project1-Traceability.md) and [root RTM](RTM.md)
- [Production readiness](docs/Production-Readiness.md)
- [Operations SOP](docs/Operations-SOP.md)
- [Recovery and incident response](docs/Recovery-and-Incident-Response.md)
- [Lesson 09 procedures](docs/lesson-09-traceability.md)

Record actual test results, advisory review, CI URL, source commit and SHA-256. Production approvals and deployment remain pending.

## Deployment (Azure App Service / Azure SQL)

The production deployment uses the existing .NET 10 application, Windows App Service Free F1, Azure SQL free offer (subject to eligibility), and the gated CI/CD workflows in `.github/workflows`. See `docs/lesson-10-deployment.md` for provisioning, reviewed migrations, restricted SQL access, one-time administrator bootstrap and OIDC setup.

Live deployment URL: **Cloud deployment: Not performed. The application is verified in the local development environment.**

CI: `CEMS CI` (Release build, isolated SQL tests, ZIP and SHA-256). CD: `CEMS Azure Deploy` (same commit CI gate, checksum, OIDC, ZIP deployment, HTTPS smoke test). Production credentials are configured privately in App Service; never commit them. Do not run automated migrations during web startup or point tests at production.

