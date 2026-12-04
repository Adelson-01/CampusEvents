# Production readiness — Lesson 09

Status: NOT VERIFIED. Local tests do not establish production readiness. Actual target framework is net10.0; EF Core and Identity 10.0.13. Named roles below are responsible positions; actual names and approvals are pending.

## Configuration inventory

| Configuration or asset | Development source | Production owner or source | Required review |
| --- | --- | --- | --- |
| `ConnectionStrings:DefaultConnection` | User secrets/local protected configuration | Hosting secret store or approved managed identity | Correct target, encrypted transport, least-privilege account |
| `SeedAccounts:*` | Lesson 4 Development-only user secrets | No Development seed credentials deployed | Development seeding remains gated by environment |
| `ASPNETCORE_ENVIRONMENT` | Local launch profile | Host deployment configuration | Expected middleware and error behavior |
| Application time-zone identifier | Approved application time-zone policy | Host config and policy owner | Same interpretation on every server; DST rules |
| Identity application cookie | Identity cookie configuration | Application/deployment owner | Secure transport, `HttpOnly`, lifetime and renewal |
| ASP.NET Core Data Protection key ring | Local developer profile | Protected persistent storage and key custodian | Survives restart and is shared when multiple instances serve the same app |
| Proxy, TLS, ports, SQL network access | Local development host | Infrastructure operator | Only trusted forwarding sources; encrypted external traffic; restricted SQL access |

## Authority / privilege separation

| Authority | CEMS responsibility | Privileges that belong elsewhere |
| --- | --- | --- |
| Application runtime SQL principal | Execute the EF Core/Identity queries and writes required by normal requests | Server administration, schema migration, unrestricted `db_owner`, `sa` |
| Migration/deployment SQL principal | Apply reviewed EF Core migrations during authorized releases | Everyday web request processing |
| SQL Server instance administrator / DBA | Manage instance, provision protected accounts, coordinate backups and restore privileges | Automatic use as the application's connection identity |
| Identity/security authority | Approve privileged-user provisioning and role governance when independent separation is required | Automatic equivalence with CEMS Organizer or Administrator |
| Data/privacy owner | Approve access to registration information, retention, disclosure and incident decisions | Authority merely because a person knows the database password |

Runtime account: grant only reviewed CEMS table DML; test Identity, categories and registrations; no migration/DDL or SQL instance administration. Separate migrator applies reviewed scripts; DBA authorizes backup/restore. No `sa` or blanket production db_owner for runtime. Host process needs only app, key and log access.

## Cookie, proxy and time policy

HTTPS-only HttpOnly SameSite=Lax cookie, 8-hour sliding expiry; verify TLS and HSTS at host. Persistent encrypted Data Protection key ring, sharing, rotation and access owner: pending host approval. Do not accept arbitrary forwarded headers. `ApplicationTime:TimeZoneId` is mandatory in Production; validate configured zone, select DST handling with policy owner. Local fallback uses host zone; no approved institutional zone/DST policy yet (BLOCKED—POLICY UNDECIDED).

## Account controls

5 POSTs per route and remote IP per minute; no queue, generic 429, Retry-After. Shared NAT can share quota. Identity lockoutOnFailure remains false per lesson; MFA/recovery/confirmation and production budget require approval. HTTP logging allowlist: method, path, response status and duration only; development enabled. Production sink, access and retention pending.

## Data and security events

| Data | Purpose / access | Retention owner |
|---|---|---|
| Identity names/emails/password hashes | Authentication and authorized account management; no password disclosure | Privacy / security |
| Registration rows and roster | Capacity and authorized owner or dual-role oversight; participant own registrations | Privacy |
| Event/category fields | Public eligible catalog and protected management | Application |
| Security logs | Actor ID, target ID, action, outcome, trace ID; restricted operator access | Security |
| SQL backups and Data Protection keys | Recovery, separate protected storage | DBA / host security |

Do not log roster contents, credentials, tokens, query strings or cookies. Retention/disclosure policy and incident contacts pending.

## Operational controls

| Control | Owner | Artifact or host evidence | Status | Next action |
| --- | --- | --- | --- | --- |
| `OPS-ACCOUNT` — abuse prevention and Identity policy | Application maintainer | HTTP 429, allowed/recovered requests, lockout settings | NOT VERIFIED | Confirm policy budget and tests |
| `OPS-HTTP-LOG` — metadata-only request diagnostics | Application/host operator | GET/429/500 log and redaction evidence; approved log category/sink/retention | NOT VERIFIED | Verify logged fields and decide host access/retention |
| `OPS-PRIV` — SQL and privileged identity separation | Deployment/DB/security owner | Runtime/migrator/DBA matrix and scoped permission check | NOT VERIFIED | Obtain principal approval |
| `OPS-SECRETS` — secret, session and proxy protection | Host operator | Secret/key custodian, cookie/TLS/proxy review | NOT VERIFIED | Inspect host configuration |
| `OPS-DATA` — data inventory and security events | Data/privacy owner | Roster exposure map and negative redaction test | NOT VERIFIED | Set retention/access decision |
| `OPS-SUPPLY` — advisory and artifact audit | Release maintainer | NuGet report, commit, SHA-256 digest | NOT VERIFIED | Review findings |
| `OPS-RECOVERY` — backup, SOP, runbook and playbook | DBA/operations/security owner | Restore rehearsal or tabletop; document references | NOT VERIFIED | Approve RPO/RTO and response owners |

## Evidence and release decision

- Account limiter / HTTP log / negative disclosure: not executed here.
- Dependency review (SDK, feeds, package advisory IDs/severity, action, retest): pending.
- Recovery RPO/RTO, restore rehearsal / tabletop date and result: pending approval and execution.
- Commit / CI URL / SHA-256: pending.
- Host principal, secrets, keys, proxy, and privacy controls: pending.
- Deployment decision: pending; resolve essential controls in Lesson 10.
