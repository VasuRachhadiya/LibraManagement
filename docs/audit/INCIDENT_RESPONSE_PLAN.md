# Incident Response Plan

## 1. Scope

This plan covers security incidents affecting the **LibraManagement** application, GitHub repository (`VasuRachhadiya/LibraManagement`), and Vercel container deployment (`libramanagement.vercel.app`).

## 2. Severity Classification

| Severity | Examples | Response Target |
|---|---|---|
| **Critical / High** | Unauthorized data exposure of real user PII, secret/credential leak, RCE/container compromise, supply-chain compromise | Immediate triage & containment (< 1 hour); evaluate statutory reporting deadlines |
| **Medium** | Application availability degradation, rate-limit bypass, non-trivial XSS/CSRF bug | Triage within 24 hours; patch & redeploy |
| **Low** | Minor header/configuration hardening gap, informational dependency notice | Schedule in next maintenance update |

## 3. Response Phases

1. **Detection & Triage**: Inspect Vercel runtime logs (`vercel logs` / `get_runtime_logs`), deployment history, and GitHub commit history (`git log`).
2. **Containment**:
   - Enable Vercel Attack Challenge Mode or IP blocks via Vercel Firewall if under active abuse.
   - Roll back compromised deployment (`vercel rollback`) or pause project (`pause_project`) if active exploitation is suspected.
   - Revoke/rotate any exposed GitHub/Vercel tokens immediately.
3. **Eradication & Recovery**: Patch root cause on a branch, verify `dotnet build -c Release` and `dotnet list package --vulnerable --include-transitive`, push to `main`, and verify `/api/health` and logs post-deploy.
4. **Notification & Statutory Check (India / International)**:
   - **India CERT-In Directions (28 April 2022)**: If operated by a covered body corporate / service provider / intermediary in India and a reportable cyber security incident (Annex I, e.g., data breach, unauthorized access, DoS) occurs, CERT-In mandates reporting within **6 hours** of noticing or being brought to notice (verify applicability with legal counsel).
   - **India DPDP Act, 2023 / DPDP Rules, 2025**: Breach notification obligations under Rule 7 / Section 8(6) (commencing May 2027 per staggered Gazette timeline — verify current effective status with legal counsel).
   - **EU/UK GDPR**: If applicable to EU/UK data subjects, 72-hour supervisory authority notification may apply for personal data breaches.
5. **Post-Incident Review**: Document root cause, timeline, affected records, and preventive controls in `REMEDIATION_CHANGELOG.md`.
