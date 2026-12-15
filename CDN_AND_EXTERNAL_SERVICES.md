# CDN and External Services Audit

## Executive Summary

During Phase 1 discovery, **LibraManagement** was found to load Google Fonts (`fonts.googleapis.com` and `fonts.gstatic.com`) in `Views/Shared/_Layout.cshtml`. Those external `<link>` tags have been **removed** and replaced with zero-request local OS/system font stacks (`system-ui` / `Georgia` serif).

All CSS and JavaScript libraries (`bootstrap`, `jquery`, `jquery-validation`, `jquery-validation-unobtrusive`, `site.css`, `site.js`) are locally bundled in `wwwroot/`.

## External Resources Inventory (Before vs. After Remediation)

| Resource | Provider | Purpose | License & Terms | Data Transmitted | Remediation Action |
|---|---|---|---|---|---|
| Google Fonts (`Newsreader`, `Plus Jakarta Sans`) | Google (`fonts.googleapis.com`, `fonts.gstatic.com`) | Web typography | SIL OFL 1.1 (fonts); Google Fonts API Terms | Client IP address, User-Agent, Referer on every page load | **REMOVED** — replaced with local system font stacks in `wwwroot/css/site.css` |
| Bootstrap (`4.6.2`) | Locally bundled (`wwwroot/lib/bootstrap/`) | UI grid, modals, forms | `MIT` | None (same-origin) | Upgraded from `4.3.1` to `4.6.2`; local bundle retained |
| jQuery (`3.7.1`) | Locally bundled (`wwwroot/lib/jquery/`) | DOM & Bootstrap JS dependency | `MIT` | None (same-origin) | Upgraded from `3.5.1` to `3.7.1`; local bundle retained |
| jQuery Validation (`1.21.0`) | Locally bundled (`wwwroot/lib/jquery-validation/`) | Client-side form validation | `MIT` | None (same-origin) | Upgraded from `1.17.0` to `1.21.0` (fixes ReDoS CVEs); local bundle retained |
| jQuery Validation Unobtrusive (`3.2.11`) | Locally bundled (`wwwroot/lib/jquery-validation-unobtrusive/`) | ASP.NET Core unobtrusive validation | `Apache-2.0` | None (same-origin) | Local bundle retained |
| Microsoft ASP.NET Core Docs link (`Views/Home/Index.cshtml`) | Microsoft | Static HTML boilerplate link (unused; `Home/Index` redirects to `Dashboard`) | N/A (not navigated unless directly rendered) | None unless clicked | Retained harmlessly; `HomeController.Index()` redirects to `/Dashboard` |

## Current Runtime External Network Calls

- **Browser runtime**: **0** external CDN, font, analytics, ad, CAPTCHA, map, or widget requests.
- **Server runtime**: **0** outbound API calls (all database queries run against embedded SQLite via `Microsoft.EntityFrameworkCore.Sqlite`).
- **Build time**: NuGet restore from `api.nuget.org` and Docker base images from `mcr.microsoft.com/dotnet/*`.
