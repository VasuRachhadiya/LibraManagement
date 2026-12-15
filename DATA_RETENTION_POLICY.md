# Data Retention Policy

## 1. Current Technical Behavior

- **Vercel Container Deployment (`/tmp/library.db`)**: Ephemeral container storage. All user-created/modified records in the live demo persist only for the active container instance lifetime (containers scale to zero after ~5 minutes of idle time in production or ~30 seconds in preview) and reset to the seeded synthetic dataset on cold start.
- **Local Development (`library.db`)**: Persists on the developer workstation until manually deleted or modified via UI CRUD actions.
- **DataProtection Keys (`/tmp/libramanagement-dpkeys`)**: Persisted in container `/tmp` for AntiForgery token validation across requests within the same container instance; purged on container recycle.
- **Application Logs**: Standard ASP.NET Core stdout/stderr logs in Vercel (retained up to 1 hour on Hobby plan per Vercel platform limits). No database dumps or sensitive personal payloads are intentionally logged by application code.

## 2. Recommended Policy for Real Production Deployment

Before storing real patron PII in a persistent database:
1. **Active Member & Loan Records**: Retain while membership is active and until all borrowed books/fines are settled.
2. **Inactive / Deleted Members**: Hard-delete personal identifiers (`FullName`, `Email`, `Phone`) upon account deletion request (already implemented in `MembersController.Delete`), retaining anonymized aggregate loan statistics only if legally required.
3. **Audit & Security Logs**: Configure persistent log retention aligned with organizational policy and applicable law (e.g., 180 days under CERT-In Directions if applicable to the deploying entity in India).
4. **Automated Purge Schedule**: Implement a scheduled cleanup job for stale/inactive member records older than `[Operator-defined retention window]`.
