# Manual Review & Testing Required

The following items cannot be fully automated or depend on the operator's real-world deployment intent and therefore require human developer, accessibility, or legal review:

## 1. Legal, Governance & Hosting Policy Review (Lawyer / Operator)
- **Vercel Hobby Plan Commercial-Use Eligibility**: Vercel Terms of Service Section 4 restricts the **Hobby** plan strictly to personal, non-commercial use. If LibraManagement is used by a school, business, paying library, or commercial venture—even without online payments—the operator must upgrade to **Vercel Pro** or migrate to an eligible host, or seek written clarification from Vercel.
- **Privacy Policy Placeholders**: Complete the bracketed operator name, address, and grievance/contact email in `PRIVACY_POLICY_DRAFT.md` and `Views/Home/Privacy.cshtml` before accepting real user data.
- **Indian Legal Applicability (IT Act 2000, DPDP Act 2023 & DPDP Rules 2025, CERT-In Directions 2022)**: Legal counsel must evaluate applicability based on the deploying entity's status, user base, and whether real personal data is stored (especially ahead of the staggered May 2027 commencement of core DPDP Rules 2025 compliance obligations).
- **International Privacy Laws (GDPR / UK GDPR / CCPA)**: Confirm whether targeted patrons reside in regulated jurisdictions if deployed publicly with real PII.

## 2. Security Architecture Decisions (Developer / Security Review)
- **Authentication & Role-Based Access Control (CRITICAL for real PII)**: The application currently has **no login or user roles**—all catalog, member, loan, CSV export, and JSON export routes are publicly accessible (currently protected on preview/deployment URLs only by the team's Vercel SSO Protection, while `libramanagement.vercel.app` may be configured publicly depending on domain protection). **Do not store real patron PII** until ASP.NET Core Identity (or OIDC/SSO) + RBAC is implemented.
- **Persistent Encrypted Database**: Replace ephemeral SQLite (`/tmp/library.db`) with a managed persistent database (e.g., PostgreSQL via Vercel Marketplace) before production operational use.
- **Bootstrap 4 -> Bootstrap 5 Upgrade**: Bootstrap 4.6.2 (MIT) resolves older 4.3.1 concerns and maintains full layout compatibility, but the Bootstrap 4 major branch is EOL. Plan a Bootstrap 5 migration in a future UI milestone.
- **Container Execution Verification (`USER $APP_UID`)**: Verify `Dockerfile.vercel` builds and runs cleanly under `$APP_UID` on Vercel upon pushing the updated commit (local Windows environment had no Docker daemon running).
- **Rate Limiter Stress Test**: HTTP `429` throttling threshold (`120 req/min`) was configured and compiled, but not load-tested at >120 req/min.

## 3. Manual Accessibility Testing (WCAG 2.2)
Automated static checks cannot certify WCAG 2.2 AA compliance. Manually test:
- Keyboard-only `Tab` / `Shift+Tab` / `Escape` navigation across the navbar collapse menu, Quick Borrow modal (`#quickBorrowModal`), and Delete Confirmation modal (`#globalConfirmModal`).
- Screen reader announcements (NVDA / VoiceOver) for dynamic modal titles (`#quickBorrowBookTitle`), `TempData` alert banners, and form validation errors.
- Color contrast ratios in both **Light** and **Dark** themes (`--lm-text-muted` on `--lm-surface` and `--lm-primary` button contrast).
- `wwwroot/favicon.ico` provenance: legacy template icon flagged `UNVERIFIED` in `ASSET_PROVENANCE.md`; replace with an original custom SVG/ICO asset if distributing commercially.
