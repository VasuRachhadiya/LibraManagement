# Privacy Compliance Notes

## Summary of Data Protection Posture

1. **Personal Data Minimized & Synthetic in Demo**:
   - The seeded dataset in `Data/LibraryDbContext.cs` uses fictional/sample reader profiles (`LIB-1001` through `LIB-1004`) and synthetic placeholder email domains (`readerclub.org`, `university.edu`, `mail.com`, `literary.io`).
   - Author emails in `SeedCatalog` are synthetic classic-author placeholders (`orwell@classicauthors.org`, etc.).
2. **External Tracking & CDN Leakage Eliminated**:
   - Removed Google Fonts (`fonts.googleapis.com` / `fonts.gstatic.com`), eliminating passive IP/User-Agent disclosure to Google on every page load.
   - Zero analytics scripts, cookies banners for ad-tech, or third-party pixels exist.
3. **User Rights Controls Implemented**:
   - **Transparency**: Dedicated `Home/Privacy` notice page linked in the footer.
   - **Correction**: `Members/Edit` and `Authors/Edit`.
   - **Portability / Access**: `Members/ExportData/{id}` exports a member's profile and loan history as JSON.
   - **Erasure**: `Members/Delete/{id}` permanently deletes the member record and cascading loans (after restoring shelf counts for active loans).
4. **Critical Gaps for Real-World PII Deployment**:
   - **No Authentication / Access Control**: Currently all endpoints (`/Members`, `/Loans`, `/Members/ExportData/{id}`, `/Books/ExportCsv`) are publicly accessible without login or role checks. **Do NOT enter real personal data** into the public demo deployment without first adding authentication/RBAC (e.g., ASP.NET Core Identity) and a persistent encrypted database.
   - **No Encryption at Rest**: SQLite in `/tmp/library.db` is unencrypted on container disk; acceptable only for synthetic demo data.
