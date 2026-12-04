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

## Security

Development connection settings are stored using User Secrets.

Production credentials, passwords, local databases and
generated build files must not be committed to GitHub.