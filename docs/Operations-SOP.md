# Deployment standard operating procedure

| Stage | Operator action | Required handoff information |
| --- | --- | --- |
| Approve | Confirm change owner, reviewer, target, and deployment window | Approval, release commit, artifact SHA-256 |
| Preflight | Confirm SQL target identity, migration state, protected configuration, service principal and recovery point | Configuration/privilege references, backup decision and recovery owner |
| Change | Apply reviewed migration with the deployment principal; promote the approved Release artifact | Ordered steps, command/environment, change record |
| Verify | Check startup, public catalog, Organizer/Participant workflows, role permissions and persisted records | Smoke-test outcomes, schema version, correlation IDs |
| Respond | If promotion fails, decide rollback, redeploy, recovery or escalation | Trigger, responsible operator, preserved evidence and communications |

## Commands and evidence

1. Restore/build/test in Release on isolated SQL Server. Review migrations and dependency audit.
2. Obtain successful CI ZIP, commit, checksum and approval. Verify checksum before promotion.
3. Confirm target database and recovery point; authorized migration principal runs reviewed migration; runtime principal does not migrate.
4. Deploy unchanged ZIP with protected config; verify startup, HTTPS, catalog, account, registration, organizer and admin functions, and persistence.
5. On failure, halt promotion, retain sanitized evidence, decide rollback/redeploy with schema compatibility; a binary rollback does not restore rows. Escalate to DBA/security as appropriate.

Release approval / actor / date / commit / artifact digest / CI URL / target / migration version / backup / smoke observations / decision: pending.
