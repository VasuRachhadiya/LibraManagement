# Asset Provenance

Inventory of all static, visual, typographic, icon, and dataset assets in **LibraManagement**.

| Asset / Path | Type | Source / Origin | License / Rights | Verification Status |
|---|---|---|---|---|
| `Views/Shared/_Layout.cshtml` (inline SVG book icon) | SVG Icon | Original inline vector path authored for this project | Project license | VERIFIED (original) |
| `wwwroot/favicon.ico` | Favicon | Original/template ASP.NET Core MVC favicon from repository baseline | UNVERIFIED (legacy template artifact; replace with custom favicon if publishing commercially) | UNVERIFIED |
| `wwwroot/css/site.css` | Stylesheet | Original CSS authored for LibraManagement | Project license | VERIFIED (original) |
| `wwwroot/js/site.js` | Script | Original JS authored for LibraManagement | Project license | VERIFIED (original) |
| Typography (`system-ui`, `Georgia`, `Cambria`, etc.) | System Fonts | Local OS/browser system font stacks (external Google Fonts CDN removed) | OS-provided system fonts; zero external font distribution | VERIFIED |
| `wwwroot/lib/bootstrap/` (`4.6.2`) | CSS/JS Vendor | Official `bootstrap@4.6.2` npm package | `MIT` (`wwwroot/lib/bootstrap/LICENSE`) | VERIFIED |
| `wwwroot/lib/jquery/` (`3.7.1`) | JS Vendor | Official `jquery@3.7.1` npm package | `MIT` (`wwwroot/lib/jquery/LICENSE.txt`) | VERIFIED |
| `wwwroot/lib/jquery-validation/` (`1.21.0`) | JS Vendor | Official `jquery-validation@1.21.0` npm package | `MIT` (`wwwroot/lib/jquery-validation/LICENSE.md`) | VERIFIED |
| `wwwroot/lib/jquery-validation-unobtrusive/` (`3.2.11`) | JS Vendor | Repository baseline (`Microsoft.jQuery.Unobtrusive.Validation`) | `Apache-2.0` (`wwwroot/lib/jquery-validation-unobtrusive/LICENSE.txt`) | VERIFIED |
| `Data/LibraryDbContext.cs` (`SeedCatalog`, `SeedMembersAndLoans`) | Sample Data | Publicly known bibliographic metadata (titles/authors/ISBNs) and synthetic sample member names/emails (`example`/`readerclub.org` placeholders) | Bibliographic facts are non-copyrightable; author bio blurbs are original short summaries | VERIFIED |
| Unicode UI glyphs (`📚`, `📖`, `👥`, `💎`, `☾`, `☀`, `☰`) | Text Symbols | Standard Unicode characters rendered by the user's OS | No external icon pack or font file required | VERIFIED |
