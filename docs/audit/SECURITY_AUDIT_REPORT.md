# Security Audit Report

**Project**: LibraManagement  
**Baseline Commit**: `b4e76d8` (backup branch `backup/pre-audit-baseline`)  
**Methodology**: OWASP ASVS / OWASP Web Security Testing Guide (WSTG) inspection, NuGet vulnerability scanning (`dotnet list package --vulnerable --include-transitive`), static pattern scanning, and live HTTP verification against the Release build.

> **Disclaimer**: No security audit can guarantee 100% security or immunity from cyberattacks. Findings reflect observed code, dependencies, and test runs at the time of inspection.

---

## 1. Findings & Remediations

| ID | Category (OWASP) | Severity | Finding | Status |
|---|---|---|---|---|
| **SEC-01** | A01 Broken Access Control | **CRITICAL** (if used for real PII) / **LOW** (synthetic demo) | No user authentication or role-based access control (RBAC) in application code; `/Members`, `/Loans`, `/Books/ExportCsv`, and `/Members/ExportData/{id}` are unauthenticated endpoints. | **OPEN — Documented** in `MANUAL_REVIEW_REQUIRED.md` (requires architectural auth decision before real PII use). |
| **SEC-02** | A06 Vulnerable & Outdated Components | **HIGH** | Transitive NuGet package `SQLitePCLRaw.lib.e_sqlite3 2.1.6` affected by `GHSA-2m69-gcr7-jv3q` (`CVE-2025-6965`). | **REMEDIATED** — Upgraded `Microsoft.EntityFrameworkCore.Sqlite` to `8.0.34` (`SQLitePCLRaw.* 2.1.13`); NuGet vulnerability scan now reports **0 vulnerable packages**. |
| **SEC-03** | A06 Vulnerable & Outdated Components | **HIGH** | Bundled `jquery-validation 1.17.0` affected by ReDoS `CVE-2021-21252` and `CVE-2021-43306`; legacy `jquery 3.5.1` and `bootstrap 4.3.1` bundled. | **REMEDIATED (Partial for BS4 EOL)** — Upgraded bundled assets to `jquery-validation 1.21.0`, `jquery 3.7.1`, and `bootstrap 4.6.2`. Bootstrap 5 migration noted as future work. |
| **SEC-04** | A05 Security Misconfiguration | **MEDIUM** | Missing CSP, `X-Content-Type-Options`, `X-Frame-Options: DENY`, `Referrer-Policy`, `Permissions-Policy`, and Kestrel `Server` header suppression; `Error.cshtml` exposed internal `ASPNETCORE_ENVIRONMENT` advice. | **REMEDIATED** — Added security headers middleware, `AddServerHeader = false`, and sanitized `Error.cshtml`. |
| **SEC-05** | A03 Injection (CWE-1236) | **MEDIUM** | `BooksController.ExportCsv` did not neutralize spreadsheet formula prefixes (`=`, `+`, `-`, `@`, `\t`, `\r`). | **REMEDIATED** — Escaping now prefixes formula triggers with `'`; verified with `=1+1` -> `"'=1+1"`. |
| **SEC-06** | A04 Insecure Design / Mass Assignment | **MEDIUM** | `AuthorsController` and `MembersController` bound directly to EF entities without `[Bind]`; `AdjustStock` accepted unbounded `delta`. | **REMEDIATED** — Added explicit `[Bind]` property whitelists and clamped `AdjustStock` `delta` to `[-10, 10]`. |
| **SEC-07** | A05 Container Hardening | **MEDIUM** | `Dockerfile.vercel` runtime stage executed as `root`. | **REMEDIATED (Pending Vercel redeploy)** — Added `USER $APP_UID`. |
| **SEC-08** | A04 Rate Limiting / DoS | **MEDIUM** | No application-level rate limiting on routes. | **REMEDIATED** — Configured `.NET 8` `AddRateLimiter` fixed-window policy (`120 req/min` per IP). |
| **SEC-09** | A02 Cryptographic Failures | **LOW** | SQLite `/tmp/library.db` and container DataProtection keys in `/tmp/libramanagement-dpkeys` are unencrypted at rest inside Linux container. | **PARTIALLY MITIGATED** — Enabled `.ProtectKeysWithDpapi()` on Windows; documented container KMS/DB encryption requirement for non-demo production use. |

---

## 2. Verification Evidence

| Check | Command / Method | Result |
|---|---|---|
| Production Release Build | `dotnet build LibraryManagementSystem.csproj -c Release` | **PASSED** (`0 Warning(s)`, `0 Error(s)`) |
| NuGet Vulnerability Scan | `dotnet list LibraryManagementSystem.csproj package --vulnerable --include-transitive` | **PASSED** (0 vulnerable packages) |
| Secret & External CDN Scan | `Select-String` across source, views, configs, Dockerfile | **PASSED** (0 matches) |
| Live HTTP Routes & CSP / Headers | `Invoke-WebRequest` against `127.0.0.1:5098` | **PASSED** (`200 OK` on all 8 routes; CSP, `X-Frame-Options: DENY`, `nosniff`, `Referrer-Policy`, `Permissions-Policy` present; `googleFonts=False`) |
| CSRF Enforcement | Unauthenticated `POST /Books/Delete/1` without token | **PASSED** (`400 Bad Request` rejected) |
| CSV Formula Injection | Create book `=1+1`, export `/Books/ExportCsv` | **PASSED** (`"'=1+1"`) |
| Rate Limit Stress (`429`) | Configured `120 req/min`; >120 req burst not executed | **NOT TESTED** |
| Docker Non-Root Image Build | `Dockerfile.vercel` (`USER $APP_UID`) | **NOT TESTED** locally (no Docker daemon on Windows host; will verify on Vercel push) |
