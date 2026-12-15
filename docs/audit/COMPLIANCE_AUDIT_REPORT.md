# Compliance, Legal, Security & Technology Audit Report

**Project**: LibraManagement  
**Audit Date**: 2026-12-15  
**Baseline Commit**: `b4e76d8` (backup branch: `backup/pre-audit-baseline`)

> **Disclaimer**: This audit is a technical and preventive compliance review designed to identify and reduce preventable legal, licensing, security, privacy, and cost risks. It is not formal legal advice and cannot guarantee immunity from lawsuits, regulatory action, cyberattacks, or platform suspension. Uncertain legal questions must be reviewed by a qualified attorney in the relevant jurisdiction.

---

## A. Project Details

| Attribute | Details |
|---|---|
| **Project Name** | LibraManagement (`LibraryManagementSystem`) |
| **Technology Stack** | C# / ASP.NET Core 8.0 MVC (LTS), Entity Framework Core 8.0.34, SQLite (`Microsoft.EntityFrameworkCore.Sqlite`), Razor Views, Bootstrap 4.6.2, jQuery 3.7.1, jQuery Validation 1.21.0 |
| **Architecture** | Server-rendered MVC web application with relational EF Core schema (`Authors`, `Books`, `Members`, `Loans`), built-in .NET 8 Rate Limiting, Security Headers middleware, and JSON/CSV export endpoints |
| **Hosting & Deployment** | Vercel (`libramanagement.vercel.app`) running as an OCI Container Function via `Dockerfile.vercel` (`framework: "container"`), linked to GitHub (`VasuRachhadiya/LibraManagement`) |
| **Project Purpose** | Library catalog, author directory, patron membership, and book loan circulation management workspace (currently seeded with synthetic demo records) |

---

## B. External Resource Inventory

- **CDN Providers**: **None** (Google Fonts `fonts.googleapis.com` / `fonts.gstatic.com` removed during remediation).
- **Fonts**: Local OS system font stacks (`system-ui`, `Georgia`, `Cambria`).
- **External Scripts / Stylesheets**: **None** — Bootstrap `4.6.2`, jQuery `3.7.1`, jQuery Validation `1.21.0`, and jQuery Validation Unobtrusive `3.2.11` are all locally bundled in `wwwroot/lib/`.
- **APIs / SDKs / Analytics / AI / Payments / Trackers**: **None**.

---

## C. Cost Inventory

| Service | Plan | Billing / Card Risk | Free-Tier Limits | Commercial Eligibility | Alternative |
|---|---|---|---|---|---|
| **Vercel** | Hobby (Free) | No credit card required / pauses at cap | 100 GB bandwidth, 1M invocations, 4 hrs Active CPU, 360 GB-hrs/mo | **Personal/Non-Commercial ONLY** (Terms Sec. 4) | Upgrade to Vercel Pro ($20/seat/mo) or self-host Docker for commercial use |
| **GitHub** | Free | None | Public repo unlimited | Permitted | Self-hosted Git / GitLab |
| **SQLite** | Embedded OSS | None | Ephemeral `/tmp/library.db` in Vercel container | Permitted | Managed PostgreSQL if persistence needed |

---

## D. Intellectual Property & Licenses

- **NuGet Dependencies**: All 22 direct + transitive packages verified via `.nuspec` metadata (`MIT` for Microsoft EF Core / Extensions / `System.Memory`; `Apache-2.0` for `SQLitePCLRaw.* 2.1.13`). See `DEPENDENCY_INVENTORY.md` and `THIRD_PARTY_LICENSES.md`.
- **Client-Side Libraries**: `Bootstrap 4.6.2` (`MIT`), `jQuery 3.7.1` (`MIT`), `jQuery Validation 1.21.0` (`MIT`), `jQuery Validation Unobtrusive 3.2.11` (`Apache-2.0`). License files verified and preserved in `wwwroot/lib/`.
- **Copyleft Check**: Zero GPL/AGPL/LGPL/MPL dependencies detected.
- **Attribution & SBOM**: Generated `NOTICE`, `THIRD_PARTY_LICENSES.md`, `ASSET_PROVENANCE.md`, `sbom.cdx.json`, and `sbom.spdx.json`.
- **Unverified Asset Flag**: Legacy `wwwroot/favicon.ico` from template baseline is marked `UNVERIFIED` in `ASSET_PROVENANCE.md` (replace before commercial distribution).

---

## E. Security Assessment

- **Remediated Vulnerabilities**:
  - `GHSA-2m69-gcr7-jv3q` (High, `SQLitePCLRaw.lib.e_sqlite3 2.1.6`) -> resolved via EF Core `8.0.34` (`SQLitePCLRaw 2.1.13`).
  - `CVE-2021-21252` & `CVE-2021-43306` (High ReDoS, `jquery-validation 1.17.0`) -> resolved via upgrade to `1.21.0` (alongside `jquery 3.7.1` and `bootstrap 4.6.2`).
  - `CWE-1236` CSV Formula Injection in `Books/ExportCsv` -> resolved by prefixing leading `=`, `+`, `-`, `@`, `\t`, `\r` with `'`.
  - Missing Security Headers (`CSP`, `X-Frame-Options: DENY`, `nosniff`, `Referrer-Policy`, `Permissions-Policy`), server header leak, missing rate limiting, mass-assignment `[Bind]` gaps, and root Docker container execution -> resolved.
- **Remaining Risks**:
  - No authentication / RBAC in application code (critical if real patron PII is ever stored).
  - Bootstrap 4.x major branch is EOL (4.6.2 is safe for current usage, plan Bootstrap 5 migration).
  - Unencrypted SQLite & DataProtection keys inside Linux `/tmp` (acceptable only for non-sensitive demo data).
- **Test Evidence**: See `SECURITY_AUDIT_REPORT.md` (all Release build, NuGet scan, header, CSRF, CSV injection, and route tests `PASSED`; Docker `$APP_UID` runtime and 429 burst `NOT TESTED` locally).

---

## F. Legal & Regulatory Assessment

### Potentially Applicable Indian Frameworks (Legal Review Required if Deployed for Real Users)
- **Information Technology Act, 2000** (Sections 43A / 72A / 70B): Applies to security safeguards, unauthorized access, and wrongful disclosure of sensitive/personal information.
- **Digital Personal Data Protection (DPDP) Act, 2023 & DPDP Rules, 2025**: Officially notified in the Gazette on **November 13, 2025** with staggered commencement—Rules 1, 2, 17–21 immediate; Rule 4 (Consent Managers) Nov 13, 2026; core Data Fiduciary compliance rules (Rules 3, 5–16, 22–23 covering Notice, Rights, Safeguards, Breach Notification) commencing **May 2027** (18 months from Gazette publication).
- **CERT-In Directions (28 April 2022)**: 6-hour cyber incident reporting and 180-day India log retention obligations apply to covered entities/service providers/intermediaries in India.
- **Copyright Act, 1957 & Trade Marks Act, 1999**: Relevant to third-party code, icons, and branding (`wwwroot/favicon.ico` flagged for replacement).
- **Consumer Protection Act, 2019 / E-Commerce Rules, 2020**: Likely **NOT APPLICABLE** unless converted into a commercial consumer service/e-commerce platform.

### Potentially Applicable International Frameworks (Context-Dependent)
- **GDPR / UK GDPR / CCPA-CPRA**: Potentially applicable only if an operator deploys this application with real personal data targeting residents of the EEA, UK, or California and meets statutory thresholds.
- **EU AI Act / COPPA / CAN-SPAM**: Currently **NOT APPLICABLE** (no AI models, no child-directed service, no commercial email marketing).

### Hosting Platform Requirements
- **Vercel Hobby Plan**: Strictly personal/non-commercial. Any commercial/institutional deployment requires upgrading to Vercel Pro or moving to a compliant host.

---

## G. Changes Implemented

- **Files Modified**: `LibraryManagementSystem.csproj`, `Program.cs`, `Controllers/LibraryControllers.cs`, `Views/Shared/_Layout.cshtml`, `Views/Shared/Error.cshtml`, `Views/Home/Privacy.cshtml`, `Views/Members/Details.cshtml`, `wwwroot/css/site.css`, `Dockerfile.vercel`, `wwwroot/lib/{bootstrap,jquery,jquery-validation}/*`.
- **Files Created**: `NOTICE`, `THIRD_PARTY_LICENSES.md`, `DEPENDENCY_INVENTORY.md`, `ASSET_PROVENANCE.md`, `sbom.cdx.json`, `sbom.spdx.json`, `CDN_AND_EXTERNAL_SERVICES.md`, `API_AND_COST_INVENTORY.md`, `PRIVACY_POLICY_DRAFT.md`, `DATA_FLOW_MAP.md`, `DATA_RETENTION_POLICY.md`, `THIRD_PARTY_PROCESSORS.md`, `PRIVACY_COMPLIANCE_NOTES.md`, `SECURITY_POLICY.md`, `INCIDENT_RESPONSE_PLAN.md`, `REMEDIATION_CHANGELOG.md`, `MANUAL_REVIEW_REQUIRED.md`, `SECURITY_AUDIT_REPORT.md`, `COMPLIANCE_AUDIT_REPORT.md`.
- **Features Preserved**: Dashboard, Book Catalog (Grid/Table, filters, CSV export, stock adjustments, quick borrow), Loans (Borrow, Return, Renew, overdue fines), Members (CRUD + JSON export), Authors (CRUD), Dark/Light theme, and `/api/health`.

---

## H. Outstanding Issues

| Severity | Finding | Why It Matters | Recommended Solution | Review Needed |
|---|---|---|---|---|
| **HIGH** (if real PII) | Missing application authentication & RBAC | Anyone reaching public URLs can view/edit/delete member PII & circulation records | Add ASP.NET Core Identity + Admin/Librarian roles before entering real patron data | Developer + Security |
| **MEDIUM** | Vercel Hobby plan non-commercial restriction | Institutional or business use violates Vercel Terms Sec. 4 (risk of suspension) | Keep strictly personal/demo on Hobby, or upgrade to Vercel Pro | Operator / Legal |
| **MEDIUM** | Ephemeral `/tmp/library.db` & unencrypted container DB | Data resets on container cold start; lacks encryption at rest | Connect persistent encrypted DB (e.g., managed Postgres) for real operations | Developer |
| **LOW** | Bootstrap `4.6.2` branch is EOL | Future browser/scanner warnings | Plan migration to Bootstrap 5 | Developer |
| **LOW** | `wwwroot/favicon.ico` provenance unverified | Template icon origin undocumented | Replace with an original custom favicon | Developer |
| **INFORMATIONAL** | Manual WCAG 2.2 accessibility & `USER $APP_UID` container smoke test | Automated build checks cannot certify screen-reader usability or local Docker without Docker daemon | Perform manual keyboard/screen-reader audit; verify Vercel build upon push | Developer / QA |

---

## I. Final Assessment

| Audit Area | Assessment |
|---|---|
| **External CDNs & Zero-Cost Compliance** | **COMPLIANT WITH CHECKED REQUIREMENT** (zero external CDNs, zero paid APIs, zero hidden costs) |
| **Open-Source Dependency Licensing & SBOM** | **COMPLIANT WITH CHECKED REQUIREMENT** (`MIT` & `Apache-2.0` verified; `NOTICE`, `THIRD_PARTY_LICENSES.md`, CycloneDX & SPDX SBOMs generated; legacy `favicon.ico` flagged `UNVERIFIED`) |
| **Dependency Vulnerabilities** | **COMPLIANT WITH CHECKED REQUIREMENT** (`dotnet list package --vulnerable` = 0; `jquery-validation 1.21.0` & `jquery 3.7.1` upgraded) |
| **Application Security (Demo Scope)** | **POTENTIAL RISK** (CSRF, CSP, headers, parameterized queries, rate limiting, and CSV sanitization active; no login/RBAC if deployed with real PII) |
| **Privacy & Legal (India DPDP / International)** | **POTENTIAL RISK** (privacy notice & JSON export/deletion implemented for demo scope; operator must complete legal review, auth, and persistent storage before real PII) |
| **Hosting Terms (Vercel Hobby)** | **COMPLIANT WITH CHECKED REQUIREMENT** for personal/educational demo use; **NON-COMPLIANT** if used commercially without upgrading to Pro |
| **Accessibility (WCAG 2.2)** | **NOT VERIFIED** (requires manual keyboard, contrast, and screen-reader testing) |
