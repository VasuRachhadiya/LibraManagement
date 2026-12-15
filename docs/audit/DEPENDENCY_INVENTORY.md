# Dependency Inventory

Generated from `dotnet list LibraryManagementSystem.csproj package --include-transitive`, `dotnet list LibraryManagementSystem.csproj package --vulnerable --include-transitive`, and direct inspection of `wwwroot/lib/`.

## Direct NuGet Dependencies

| Package | Requested | Resolved | Framework | License | Known Vulnerabilities |
|---|---|---|---|---|---|
| `Microsoft.EntityFrameworkCore.Sqlite` | `8.0.34` | `8.0.34` | `net8.0` | `MIT` | None reported (`dotnet list package --vulnerable`) |

## Transitive NuGet Dependencies

| Package | Resolved | License | Known Vulnerabilities |
|---|---|---|---|
| `Microsoft.Data.Sqlite.Core` | `8.0.34` | `MIT` | None |
| `Microsoft.EntityFrameworkCore` | `8.0.34` | `MIT` | None |
| `Microsoft.EntityFrameworkCore.Abstractions` | `8.0.34` | `MIT` | None |
| `Microsoft.EntityFrameworkCore.Analyzers` | `8.0.34` | `MIT` | None |
| `Microsoft.EntityFrameworkCore.Relational` | `8.0.34` | `MIT` | None |
| `Microsoft.EntityFrameworkCore.Sqlite.Core` | `8.0.34` | `MIT` | None |
| `Microsoft.Extensions.Caching.Abstractions` | `8.0.0` | `MIT` | None |
| `Microsoft.Extensions.Caching.Memory` | `8.0.1` | `MIT` | None |
| `Microsoft.Extensions.Configuration.Abstractions` | `8.0.0` | `MIT` | None |
| `Microsoft.Extensions.DependencyInjection` | `8.0.1` | `MIT` | None |
| `Microsoft.Extensions.DependencyInjection.Abstractions` | `8.0.2` | `MIT` | None |
| `Microsoft.Extensions.DependencyModel` | `8.0.2` | `MIT` | None |
| `Microsoft.Extensions.Logging` | `8.0.1` | `MIT` | None |
| `Microsoft.Extensions.Logging.Abstractions` | `8.0.2` | `MIT` | None |
| `Microsoft.Extensions.Options` | `8.0.2` | `MIT` | None |
| `Microsoft.Extensions.Primitives` | `8.0.0` | `MIT` | None |
| `SQLitePCLRaw.bundle_e_sqlite3` | `2.1.13` | `Apache-2.0` | None (upgraded from `2.1.6` which had `GHSA-2m69-gcr7-jv3q`) |
| `SQLitePCLRaw.core` | `2.1.13` | `Apache-2.0` | None |
| `SQLitePCLRaw.lib.e_sqlite3` | `2.1.13` | `Apache-2.0` | None (patched in `2.1.13`) |
| `SQLitePCLRaw.provider.e_sqlite3` | `2.1.13` | `Apache-2.0` | None |
| `System.Memory` | `4.5.3` | `MIT` | None |

## Bundled Client-Side Libraries (`wwwroot/lib/`)

| Asset | Version | License | Remediation Status |
|---|---|---|---|
| `wwwroot/lib/bootstrap/` | `4.6.2` | `MIT` | Upgraded from `4.3.1` (note: Bootstrap 4 branch is EOL; Bootstrap 5 migration recommended for long-term support) |
| `wwwroot/lib/jquery/` | `3.7.1` | `MIT` | Upgraded from `3.5.1` |
| `wwwroot/lib/jquery-validation/` | `1.21.0` | `MIT` | Upgraded from `1.17.0` (resolves `CVE-2021-21252` & `CVE-2021-43306` ReDoS) |
| `wwwroot/lib/jquery-validation-unobtrusive/` | `3.2.11` | `Apache-2.0` | Retained; verified Apache-2.0 license |
