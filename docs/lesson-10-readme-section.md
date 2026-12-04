## Deployment (Azure App Service / Azure SQL)

The production deployment uses the existing .NET 10 application, Windows App Service Free F1, Azure SQL free offer (subject to eligibility), and the gated CI/CD workflows in `.github/workflows`. See `docs/lesson-10-deployment.md` for provisioning, reviewed migrations, restricted SQL access, one-time administrator bootstrap and OIDC setup.

Live deployment URL: **PENDING — replace with the actual verified HTTPS URL before submission.**

CI: `CEMS CI` (Release build, isolated SQL tests, ZIP and SHA-256). CD: `CEMS Azure Deploy` (same commit CI gate, checksum, OIDC, ZIP deployment, HTTPS smoke test). Production credentials are configured privately in App Service; never commit them. Do not run automated migrations during web startup or point tests at production.
