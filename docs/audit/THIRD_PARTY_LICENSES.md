# Third-Party Licenses

All third-party NuGet and frontend dependencies bundled or referenced by **LibraManagement** are inventoried below with their verified licenses.

## 1. NuGet Packages (.NET 8.0)

| Package | Version | Relationship | License | Repository | Commercial Use & Redistribution |
|---|---|---|---|---|---|
| `Microsoft.EntityFrameworkCore.Sqlite` | `8.0.34` | Direct | `MIT` | https://github.com/dotnet/efcore | Permitted; retain copyright & MIT notice |
| `Microsoft.Data.Sqlite.Core` | `8.0.34` | Transitive | `MIT` | https://github.com/dotnet/efcore | Permitted; retain copyright & MIT notice |
| `Microsoft.EntityFrameworkCore` | `8.0.34` | Transitive | `MIT` | https://github.com/dotnet/efcore | Permitted; retain copyright & MIT notice |
| `Microsoft.EntityFrameworkCore.Abstractions` | `8.0.34` | Transitive | `MIT` | https://github.com/dotnet/efcore | Permitted; retain copyright & MIT notice |
| `Microsoft.EntityFrameworkCore.Analyzers` | `8.0.34` | Transitive | `MIT` | https://github.com/dotnet/efcore | Permitted; retain copyright & MIT notice |
| `Microsoft.EntityFrameworkCore.Relational` | `8.0.34` | Transitive | `MIT` | https://github.com/dotnet/efcore | Permitted; retain copyright & MIT notice |
| `Microsoft.EntityFrameworkCore.Sqlite.Core` | `8.0.34` | Transitive | `MIT` | https://github.com/dotnet/efcore | Permitted; retain copyright & MIT notice |
| `Microsoft.Extensions.Caching.Abstractions` | `8.0.0` | Transitive | `MIT` | https://github.com/dotnet/runtime | Permitted; retain copyright & MIT notice |
| `Microsoft.Extensions.Caching.Memory` | `8.0.1` | Transitive | `MIT` | https://github.com/dotnet/runtime | Permitted; retain copyright & MIT notice |
| `Microsoft.Extensions.Configuration.Abstractions` | `8.0.0` | Transitive | `MIT` | https://github.com/dotnet/runtime | Permitted; retain copyright & MIT notice |
| `Microsoft.Extensions.DependencyInjection` | `8.0.1` | Transitive | `MIT` | https://github.com/dotnet/runtime | Permitted; retain copyright & MIT notice |
| `Microsoft.Extensions.DependencyInjection.Abstractions` | `8.0.2` | Transitive | `MIT` | https://github.com/dotnet/runtime | Permitted; retain copyright & MIT notice |
| `Microsoft.Extensions.DependencyModel` | `8.0.2` | Transitive | `MIT` | https://github.com/dotnet/runtime | Permitted; retain copyright & MIT notice |
| `Microsoft.Extensions.Logging` | `8.0.1` | Transitive | `MIT` | https://github.com/dotnet/runtime | Permitted; retain copyright & MIT notice |
| `Microsoft.Extensions.Logging.Abstractions` | `8.0.2` | Transitive | `MIT` | https://github.com/dotnet/runtime | Permitted; retain copyright & MIT notice |
| `Microsoft.Extensions.Options` | `8.0.2` | Transitive | `MIT` | https://github.com/dotnet/runtime | Permitted; retain copyright & MIT notice |
| `Microsoft.Extensions.Primitives` | `8.0.0` | Transitive | `MIT` | https://github.com/dotnet/runtime | Permitted; retain copyright & MIT notice |
| `SQLitePCLRaw.bundle_e_sqlite3` | `2.1.13` | Transitive | `Apache-2.0` | https://github.com/ericsink/SQLitePCL.raw | Permitted; preserve Apache-2.0 & NOTICE |
| `SQLitePCLRaw.core` | `2.1.13` | Transitive | `Apache-2.0` | https://github.com/ericsink/SQLitePCL.raw | Permitted; preserve Apache-2.0 & NOTICE |
| `SQLitePCLRaw.lib.e_sqlite3` | `2.1.13` | Transitive | `Apache-2.0` | https://github.com/ericsink/SQLitePCL.raw | Permitted; preserve Apache-2.0 & NOTICE |
| `SQLitePCLRaw.provider.e_sqlite3` | `2.1.13` | Transitive | `Apache-2.0` | https://github.com/ericsink/SQLitePCL.raw | Permitted; preserve Apache-2.0 & NOTICE |
| `System.Memory` | `4.5.3` | Transitive | `MIT` | https://github.com/dotnet/corefx | Permitted; retain copyright & MIT notice |

## 2. Frontend Libraries (`wwwroot/lib/`)

| Library | Version | License | License File in Repo | Commercial Use & Attribution |
|---|---|---|---|---|
| Bootstrap | `4.6.2` | `MIT` | `wwwroot/lib/bootstrap/LICENSE` | Permitted; retain copyright & MIT notice |
| jQuery | `3.7.1` | `MIT` | `wwwroot/lib/jquery/LICENSE.txt` | Permitted; retain copyright & MIT notice |
| jQuery Validation | `1.21.0` | `MIT` | `wwwroot/lib/jquery-validation/LICENSE.md` | Permitted; retain copyright & MIT notice |
| jQuery Validation Unobtrusive | `3.2.11` | `Apache-2.0` | `wwwroot/lib/jquery-validation-unobtrusive/LICENSE.txt` | Permitted; preserve Apache-2.0 & NOTICE |

## 3. Container Base Images & Runtime

| Component | Tag | License Summary | Notes |
|---|---|---|---|
| .NET 8 SDK / ASP.NET Core Runtime | `mcr.microsoft.com/dotnet/sdk:8.0`, `mcr.microsoft.com/dotnet/aspnet:8.0` | .NET runtime/libraries `MIT` (base Debian/Linux OS packages under respective open-source licenses; Microsoft container image EULA applies to image distribution) | Used in `Dockerfile.vercel`; not redistributed as source in Git. |
| SQLite C library (bundled in `SQLitePCLRaw.lib.e_sqlite3`) | Built from SQLite `>= 3.50.x` in v2.1.13 | Public Domain (SQLite core) wrapped under `Apache-2.0` (`SQLitePCLRaw`) | Zero copyleft obligations. |

## 4. Copyleft Check

- **GPL / AGPL / LGPL / MPL dependencies found**: **None**. All verified direct and transitive dependencies use permissive `MIT` or `Apache-2.0` licenses.
