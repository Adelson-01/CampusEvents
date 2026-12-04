# Lesson 10 — Deployment runbook (.NET 10 / PowerShell)

Status: authored, not executed in Azure. Hybrid deployment selected to satisfy capstone CI/CD. Review with the course authority before creating resources. The automated IaC and agent-assisted provisioning paths are not implemented here; the lesson describes these as advanced exercises. Do not create multiple environments. No migration changes are introduced in this patch.

## 1. Azure student subscription and cost

Go to https://azure.microsoft.com/free/students/ and https://portal.azure.com. Verify **Azure for Students** (not Starter), active subscription, credit, permitted region and budget. Create alerts ($5, $10 if permitted); they are not spending caps. Confirm free SKUs before creation; stop if unavailable. Resource group example `rg-cems-adelson` (choose permitted region). Use a single group, with all resources in the same approved region if possible.

## 2. SQL and Web App

* SQL databases > Create: `cemsdb`, create unique logical server, SQL authentication and private non-`sa` admin. Select genuine free offer General Purpose/serverless and auto-pause until next month when the free limit is exhausted; do not authorize overages. Empty database. Disable optional paid add-ons. Network: public endpoint, selected networks, add only your current client public IP. No broad Azure-services firewall exception. Record actual server FQDN.
* App Services > Create > Web App: unique name, Code, Windows, .NET 10, Free F1, HTTPS Only, same approved resource group, no paid monitoring. Confirm price before Create. Record actual Default domain from Overview (may contain an additional suffix). Use the actual HTTPS URL, not an assumed hostname.
* Web App > Properties: copy current outbound IPv4 addresses; in SQL server > Networking > firewall add exact single-IP rules for each. Save. Keep client rule only for authorized migrations/bootstrap; remove when finished. Review App Service Data Protection persistent key behavior, key access and retention and verify cookies across restart. Confirm with professor time policy: proposed Puerto Rico `SA Western Standard Time` (Windows), UTC-04 year-round; configure only after approval.

## 3. Review migrations and apply to empty Azure database

Run in local PowerShell from solution root (after local tests). Never use live DB for test fixtures. Confirm existing migrations are committed. Generate script and review for Identity, Events, Categories, Registrations, constraints and history. Stop if unexpected data deletion. Confirm the target and approval, backup/restore plan (initial empty DB; later releases need backup and review).

```powershell
dotnet tool restore
New-Item -ItemType Directory -Force artifacts | Out-Null
dotnet ef migrations script --idempotent --project src/CampusEvents --startup-project src/CampusEvents -o artifacts/cems-idempotent.sql
```

In the Azure SQL Query editor or connected VS Code SQL editor as the SQL administrator, check `SELECT DB_NAME() AS DatabaseName;` and confirm `cemsdb` on the verified server. Execute the reviewed SQL using that client or EF CLI below. Set the temporary **migrator** connection string privately; do not use User Secrets for production or put the value in history. Use TLS Encrypt=True, TrustServerCertificate=False. Use the actual verified server and database. Connection string format `Server=tcp:<server>.database.windows.net,1433;Initial Catalog=cemsdb;User ID=<migrator>;Password=<private>;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;` (use proper connection-string escaping for special characters).

```powershell
$env:ApplicationTime__TimeZoneId = 'SA Western Standard Time'
$secure = Read-Host 'Azure SQL migrator connection string (private)' -AsSecureString
$env:ConnectionStrings__DefaultConnection = [System.Net.NetworkCredential]::new('', $secure).Password
try {
  dotnet ef database update --project src/CampusEvents --startup-project src/CampusEvents -- --environment Production
  if ($LASTEXITCODE -ne 0) { throw 'Migration failed. Stop.' }
} finally {
  Remove-Item Env:ConnectionStrings__DefaultConnection -ErrorAction SilentlyContinue
  Remove-Item Env:ApplicationTime__TimeZoneId -ErrorAction SilentlyContinue
  Remove-Variable secure -ErrorAction SilentlyContinue
}
```

Verify `__EFMigrationsHistory` and schema. Do not rerun a failed operation blindly. Never drop a cloud database to fix a migration.

## 4. Limited runtime SQL user and approved administrator bootstrap

In the verified Azure SQL `cemsdb`, SQL administrator runs (replace the placeholder privately with a unique strong password; do not save the query with a real password in the repo):

```sql
CREATE USER [cems_runtime] WITH PASSWORD = '<unique-private-runtime-password>';
ALTER ROLE db_datareader ADD MEMBER [cems_runtime];
ALTER ROLE db_datawriter ADD MEMBER [cems_runtime];
```

Use only runtime DML, never db_owner or DDL. Obtain course approval for the provided **offline one-time** administrator bootstrap; it is not a public endpoint or Development seeder. Before deploying the app, run locally using the runtime connection string to the verified `cemsdb` (same TLS format above, `User ID=cems_runtime`). It creates a new admin and required roles, refuses existing administrators/accounts, never starts HTTP. Do not share credentials or record this portion. Use a new fictional/demo email and unique private password of 16+ characters including uppercase, lowercase and digits. If it fails, diagnose privately rather than grant broader privileges.

```powershell
$env:ApplicationTime__TimeZoneId = 'SA Western Standard Time'
$secure = Read-Host 'Azure SQL runtime connection string (private)' -AsSecureString
$env:ConnectionStrings__DefaultConnection = [System.Net.NetworkCredential]::new('', $secure).Password
$env:CEMS_BOOTSTRAP_EMAIL = Read-Host 'New production admin email'
$pw = Read-Host 'New production admin password (private)' -AsSecureString
$env:CEMS_BOOTSTRAP_PASSWORD = [System.Net.NetworkCredential]::new('', $pw).Password
try {
  dotnet run --project src/CampusEvents -c Release --no-launch-profile -- --environment Production --bootstrap-admin
  if ($LASTEXITCODE -ne 0) { throw 'Bootstrap failed. Stop.' }
} finally {
  Remove-Item Env:ConnectionStrings__DefaultConnection,Env:CEMS_BOOTSTRAP_EMAIL,Env:CEMS_BOOTSTRAP_PASSWORD,Env:ApplicationTime__TimeZoneId -ErrorAction SilentlyContinue
  Remove-Variable secure,pw -ErrorAction SilentlyContinue
}
```

Never set bootstrap credentials on the public host. In Web App > Settings > Environment variables > App settings, set `ASPNETCORE_ENVIRONMENT=Production`, `ApplicationTime__TimeZoneId=SA Western Standard Time` (after approval), and `ConnectionStrings__DefaultConnection` to the private runtime connection string. Save and restart. Do not enable Development. Verify SQL firewall and delete temporary client rule after operator work. After deployment, sign in as Administrator and create categories, register fictional participants and organizers through UI, grant Organizer via admin workflow, create future published events. Do not reuse classroom credentials or real participant data.

## 5. CI and CD

`cems-ci.yml` uses .NET 10, isolated SQL LocalDB and generates ZIP + checksum. `cems-deploy-azure.yml` requires that same commit's CI and SHA-256 verification. Deploys only main with OIDC, no SQL migration or SQL secret. In GitHub verify Actions permissions and repository visibility. Run lesson-10 CI; review TRX and package. Configure Azure Deployment Center > GitHub > correct repo > main > GitHub Actions > User-assigned identity (OpenID Connect); verify only app-scoped deploy permissions and exact main federation subject. If portal requires a preexisting main branch, create it from the accepted code only after cloud config; or have authorized operator configure federation manually. Do not enable a generated ungated workflow: remove/disable it before using it, retain only CEMS workflows, and verify no concurrent deployment. If the portal cannot configure trust safely, use the authorized manual OIDC setup or request help; never switch to a long-lived secret. Microsoft guide: https://learn.microsoft.com/en-us/azure/app-service/deploy-github-actions?tabs=openid

GitHub Settings > Secrets and variables > Actions: verify secrets `AZURE_CLIENT_ID`, `AZURE_TENANT_ID`, `AZURE_SUBSCRIPTION_ID` identify the scoped OIDC identity. Variables `AZURE_WEBAPP_NAME` (resource name), `AZURE_WEBAPP_URL` (exact HTTPS default domain from Overview, no /Events). No SQL secrets in GitHub. After configuring, open PR lesson-10 to main if main exists; merge only after CI succeeds. If main does not exist, create it from lesson-10 after configuration (or bootstrap it under authorized process), set default branch and verify CI. Actions > CEMS Azure Deploy > Run workflow > main if needed. Confirm CI passed, digest verified, Azure deploy succeeded and HTTPS catalog responds. An HTTPS 200 alone is not acceptance evidence.

## 6. Evidence and final delivery

Record actual CI/CD URLs, SHA, TRX counts, digest, real HTTPS URL in RTM, Project1-Traceability.md and Operations-SOP.md; replace the README pending URL. Verify all eight UCs on live host, persistence after restart/redeploy, safe error responses, no secret or roster leakage, and disposable-branch failed CI gate (never merge deliberately failing change). Use rubric: demo 5–7 minutes, code walkthrough 10–15 minutes with webcam and no script reading; both YouTube videos public/unlisted with checked CC. Public GitHub; verify links in private browser. Keep free resources available until grading; do not tear down before then. Review approved recovery and costs; no paid overages. Document unexecuted manual/automated paths honestly.
