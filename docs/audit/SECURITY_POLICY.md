# Security Policy

## Supported Versions

| Version | Target Framework | Status |
|---|---|---|
| `main` (current) | `.NET 8.0` (LTS) | Actively maintained |
| Legacy baseline | `.NET 5.0` (EOL May 2022) | **Unsupported / Upgraded to `.NET 8.0`** |

## Built-In Security Controls

- **Parameterized Queries**: Entity Framework Core 8.0.34 LINQ queries prevent SQL injection (`Books`, `Authors`, `Members`, `Loans`). Note: `DbInitializer.EnsureNewTablesExist` runs static DDL (`CREATE TABLE IF NOT EXISTS ...`) with zero user input.
- **CSRF Protection**: `[ValidateAntiForgeryToken]` on all mutating `POST` controller actions (`Create`, `Edit`, `Delete`, `AdjustStock`, `QuickBorrow`, `Return`, `Renew`) with `HttpOnly`, `SameSite=Lax`, `SecurePolicy=SameAsRequest` cookie settings (`__Host-LM-Csrf`).
- **XSS & Content Security Policy**: Razor automatic HTML encoding plus strict CSP (`default-src 'self'; script-src 'self'; style-src 'self' 'unsafe-inline'; object-src 'none'; frame-ancestors 'none'; base-uri 'self'; form-action 'self'`).
- **CSV Formula Injection Mitigation**: `BooksController.ExportCsv` prefixes leading `=`, `+`, `-`, `@`, `\t`, `\r` characters with `'`.
- **Mass-Assignment Protection**: `[Bind(...)]` attributes on `AuthorsController` and `MembersController`, and dedicated ViewModels (`BookCreateViewModel`, `BookEditViewModel`, `LoanCreateViewModel`) for Books and Loans.
- **Security Headers**: `X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY`, `Referrer-Policy: strict-origin-when-cross-origin`, `Permissions-Policy`, and Kestrel `AddServerHeader = false`.
- **Rate Limiting**: Global fixed-window limiter (120 requests/minute per IP).
- **Least-Privilege Container**: `Dockerfile.vercel` runs as non-root `$APP_UID`.

## Reporting a Vulnerability

Please report security issues privately via the repository owner's contact channel (`[Insert Security Contact Email]`) or GitHub private vulnerability reporting on `VasuRachhadiya/LibraManagement` rather than opening a public issue with exploit details.
