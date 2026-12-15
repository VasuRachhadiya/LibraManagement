# Privacy Policy Draft (Template for Operator Review)

> **Important Notice**: This document is a draft template tailored to **LibraManagement**'s actual technical behavior. Placeholder bracketed fields (`[...]`) must be completed by the deploying organization/operator and reviewed by qualified legal counsel before using this application with real personal data.

**Effective Date**: `[Insert Effective Date]`  
**Data Fiduciary / Controller**: `[Insert Organization / Institution Name]`  
**Contact / Grievance Officer Email**: `[Insert Official Contact Email]`  
**Registered Address**: `[Insert Official Physical Address]`

## 1. Information We Collect

When operated with real library patrons, LibraManagement processes the following categories of personal data:
- **Member Profile Data**: Full name, email address, optional phone number, membership code (`LIB-XXXX`), membership tier (`Standard`, `Student`, `Premium`), join date, and active status.
- **Circulation Data**: Books borrowed, borrow dates, due dates, return dates, calculated late fines, and optional librarian notes.
- **Author Directory Data**: Author name, optional email address, country, and short literary biography.
- **Technical / Security Data**: Server request logs (transiently processed by the hosting provider Vercel for routing/security) and strictly necessary HTTP cookies (`__Host-LM-Csrf` for CSRF protection, `LM.TempData` for flash messages). Optional UI preferences (`libramanagement-theme`, `libramanagement-books-view`) are stored locally in the user's browser `localStorage` and are not transmitted to third parties.

## 2. Purpose of Processing

Personal data is processed solely for:
1. Managing library catalog inventory and author records.
2. Issuing, tracking, renewing, and returning borrowed books and calculating late return fees.
3. Protecting form submissions against Cross-Site Request Forgery (CSRF) and rate-limiting abusive traffic.

## 3. Third-Party Sharing & External Requests

- LibraManagement does **not** sell personal data, embed third-party analytics, run advertising trackers, or load external font/script CDNs.
- The application is hosted on **Vercel** (`iad1` region by default), which acts as the infrastructure hosting provider.

## 4. Storage & Retention

- **Demo / Ephemeral Container Mode**: On Vercel's container deployment, data is stored transiently in `/tmp/library.db` and resets to seeded sample data upon container recycle/cold start.
- **Persistent Production Mode**: If deployed with persistent storage by an operator, records should be retained only for active membership plus `[Insert Retention Period, e.g., 1 year after final loan settlement]` and deleted or anonymized thereafter.

## 5. Your Rights (India DPDP Act, 2023 & International Equivalents)

Depending on applicable law, data principals/subjects may request:
- Access to and summary of personal data processed.
- Correction/updating of inaccurate profile details (supported via `Members/Edit`).
- Data export in machine-readable JSON format (supported via `Members/ExportData/{id}`).
- Erasure/deletion of member profile data (supported via `Members/Delete/{id}`, subject to settling active loans).
- Grievance redressal by contacting `[Insert Grievance Officer Email]`.
