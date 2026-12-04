# Recovery and incident response

## SQL outage / HTTP 500 runbook
1. Operator checks health, deployed commit, HTTP reference, restricted logs, network and database identity without exposing secrets.
2. DBA verifies connectivity and migration history using approved diagnostic privileges; do not drop or recreate live data. Check whether an authorized migration is missing and whether application/schema versions match.
3. Escalate to DBA or host owner. Preserve evidence and stop unsafe writes. Confirm approved recovery point, RPO/RTO and target. Restore backup to a separate isolated database with restricted access; compare sample Events, current Registrations, Identity users/roles, Categories and `__EFMigrationsHistory`. Validate before any approved production recovery.
4. Verify all workflows, communicate status via approved channels, record recovery decision. Binary rollback is not a data restore.

## Privileged identity incident playbook
Scenario: Administrator grants itself Organizer and accesses a foreign roster. Detect using bounded action logs, correlate UTC timestamp/actor/target/trace, preserve restricted evidence; contain account and revoke sessions using approved Identity/security procedures. Investigate other role changes and roster access; rotate affected credentials/keys only through authorized custodian. Notify security and privacy owner; follow institution-approved disclosure/retention policy. Restore appropriate role membership, verify owner/dual-role boundaries, review controls and obtain approval before resuming normal access.

## Rehearsal record
Date / isolated environment / operator / scenario / observations / result / RPO/RTO / decisions: NOT EXECUTED. Perform authorized restore or tabletop and record actual evidence; do not claim a rehearsal occurred.
