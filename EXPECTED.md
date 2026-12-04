# Expected inventory

This is the answer key. Run a dependency scanner over the repository and compare its output with the two tables below.

## Rules for comparing

- **Direct dependencies only.** Each row is something a file in this repo declares or bundles by hand.
- **One row per declaring file.** Newtonsoft.Json shows up twice, once in `src/Api` (13.x) and once in `src/Legacy` (9.0.1). A scanner that merges them into one row has lost information.
- **Resolved** comes from a lockfile. `src/Api/packages.lock.json` covers Api and, through its project reference, Data. `src/Api/ClientApp/package-lock.json` covers npm. `—` means no lockfile records a version: `packages.config` is exact by design, and bundled or CDN code has no resolver.
- **Origin:** `declared` = a package manager restores it; `bundled` = the file is committed to the repo; `external` = loaded from a CDN at runtime.
- **Scope:** `runtime`, `dev` (build-time only, not shipped), `test`, `tool`.

Fine to report, but not counted as misses or extras:

- Transitive packages. `src/Api/packages.lock.json` lists 50 packages for net8.0 (7 direct, 43 transitive), plus the Data project entry. `package-lock.json` lists 19 packages, including the 2 direct ones.
- The shared framework `Microsoft.AspNetCore.App` and `Microsoft.NETCore.App`, implied by `Microsoft.NET.Sdk.Web`.
- .NET Framework assemblies in `src/Legacy/Legacy.csproj` (`System`, `System.Data`, `System.Core` and so on).
- Project references (Api → Data, Api.Tests → Api). They're first-party code.

Should **not** appear:

- Microsoft.Data.Sqlite at 8.0.11 for Data. That's the central default, and Data overrides it to 8.0.10.
- An AutoMapper DI extension package. The Api wires up AutoMapper by hand.

## Dependencies

| # | Name | Ecosystem | Declared | Resolved | Origin | Scope | File | Notes |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | Serilog.AspNetCore | NuGet | 8.0.1 | 8.0.1 | declared | runtime | src/Api/Api.csproj | |
| 2 | Swashbuckle.AspNetCore | NuGet | 6.5.0 | 6.5.0 | declared | runtime | src/Api/Api.csproj | |
| 3 | FluentValidation | NuGet | 11.9.0 | 11.9.0 | declared | runtime | src/Api/Api.csproj | |
| 4 | AutoMapper | NuGet | 12.0.1 | 12.0.1 | declared | runtime | src/Api/Api.csproj | `dotnet restore` reports 3 high-severity advisories (NU1903) |
| 5 | Microsoft.AspNetCore.OpenApi | NuGet | 8.* (floating) | 8.0.34 | declared | runtime | src/Api/Api.csproj | |
| 6 | Newtonsoft.Json | NuGet | [13.0,14.0) (range) | 13.0.1 | declared | runtime | src/Api/Api.csproj | 13.0.0 doesn't exist, so NuGet picks 13.0.1 (warning NU1603) |
| 7 | StyleCop.Analyzers | NuGet | 1.1.118 | 1.1.118 | declared | dev | src/Api/Api.csproj | `PrivateAssets=all`, analyzer only |
| 8 | Microsoft.EntityFrameworkCore.Sqlite | NuGet | 8.0.11 (central) | 8.0.11 | declared | runtime | src/Data/Data.csproj + src/Data/Directory.Packages.props | |
| 9 | Dapper | NuGet | 2.1.35 (central) | 2.1.35 | declared | runtime | src/Data/Data.csproj + src/Data/Directory.Packages.props | |
| 10 | Microsoft.Data.Sqlite | NuGet | 8.0.10 (VersionOverride; central says 8.0.11) | 8.0.10 | declared | runtime | src/Data/Data.csproj | |
| 11 | EntityFramework | NuGet | 6.2.0 | — | declared | runtime | src/Legacy/packages.config | EF6 is superseded by EF Core; 6.5.x is the current EF6 line |
| 12 | log4net | NuGet | 2.0.8 | — | declared | runtime | src/Legacy/packages.config | CVE-2018-1285, fixed in 2.0.10 |
| 13 | Newtonsoft.Json | NuGet | 9.0.1 | — | declared | runtime | src/Legacy/packages.config | Below 13.0.1, affected by GHSA-5crp-9r3c-p9vr |
| 14 | Microsoft.NET.Test.Sdk | NuGet | 17.11.1 | — | declared | test | tests/Api.Tests/Api.Tests.csproj | |
| 15 | xunit | NuGet | 2.9.2 | — | declared | test | tests/Api.Tests/Api.Tests.csproj | |
| 16 | xunit.runner.visualstudio | NuGet | 2.8.2 | — | declared | test | tests/Api.Tests/Api.Tests.csproj | |
| 17 | Moq | NuGet | 4.20.72 | — | declared | test | tests/Api.Tests/Api.Tests.csproj | |
| 18 | coverlet.collector | NuGet | 6.0.2 | — | declared | test | tests/Api.Tests/Api.Tests.csproj | |
| 19 | dotnet-ef | NuGet (.NET tool) | 8.0.11 | — | declared | tool | .config/dotnet-tools.json | |
| 20 | Semver | DLL (from NuGet package semver 2.3.0) | 2.3.0 | — | bundled | runtime | lib/Semver/2.3.0/Semver.dll, referenced by HintPath in src/Api/Api.csproj | Assembly version 2.1.0.0. MIT |
| 21 | jQuery | JavaScript | 1.12.4 | — | bundled | runtime | src/Api/wwwroot/lib/jquery/jquery-1.12.4.js | 1.x is end of life. Affected by CVE-2019-11358, CVE-2020-11022, CVE-2020-11023 |
| 22 | Bootstrap | JavaScript + CSS | 3.4.1 | — | bundled | runtime | src/Api/wwwroot/lib/bootstrap/css/bootstrap.css, src/Api/wwwroot/lib/bootstrap/js/bootstrap.js | Bootstrap 3 is end of life. Two files, one dependency |
| 23 | htmx (htmx.org) | JavaScript (CDN) | 1.9.12 | — | external | runtime | src/Api/wwwroot/index.html (unpkg.com) | |
| 24 | Chart.js (chart.js) | JavaScript (CDN) | 4.4.1 | — | external | runtime | src/Api/wwwroot/index.html (cdn.jsdelivr.net) | |
| 25 | Font Awesome Free | CSS (CDN) | 6.5.1 | — | external | runtime | src/Api/wwwroot/index.html (cdnjs.cloudflare.com) | |
| 26 | dayjs | npm | ^1.11.10 | 1.11.23 | declared | runtime | src/Api/ClientApp/package.json | |
| 27 | sass | npm | 1.77.8 | 1.77.8 | declared | dev | src/Api/ClientApp/package.json | |

### Counts

- 27 rows, 26 distinct names (Newtonsoft.Json appears twice).
- By ecosystem: NuGet 19 (18 packages + 1 tool), npm 2, bundled 3, CDN 3.
- By origin: declared 21, bundled 3, external 3.
- By scope: runtime 19, dev 2, test 5, tool 1.
- Rows with a lockfile-resolved version: 12 (10 NuGet from `packages.lock.json`, 2 npm from `package-lock.json`).
- Rows that should get a support or security flag: 6 (AutoMapper 12.0.1, EntityFramework 6.2.0, log4net 2.0.8, Newtonsoft.Json 9.0.1, jQuery 1.12.4, Bootstrap 3.4.1). The .NET 8 stack below should be flagged too.

## Tech stack

| Technology | Expected version | Where it comes from |
| --- | --- | --- |
| .NET SDK | 8.0.404, `rollForward: latestFeature` | global.json |
| .NET (target) | net8.0 | Directory.Build.props, used by Api, Data, Api.Tests |
| .NET Framework (target) | 4.8 (net48) | src/Legacy/Legacy.csproj `TargetFrameworkVersion v4.8` |
| C# | 12.0 for SDK-style projects, 7.3 for Legacy | Directory.Build.props, src/Legacy/Legacy.csproj |
| ASP.NET Core | 8 | `Microsoft.NET.Sdk.Web` on net8.0 |
| Entity Framework Core | 8.0.11 | src/Data/Directory.Packages.props |
| Entity Framework 6 | 6.2.0 | src/Legacy/packages.config |
| SQLite | via Microsoft.Data.Sqlite 8.0.10 | src/Data |
| SQL Server (LocalDB) | via System.Data.SqlClient and EF6 | src/Legacy/App.config |
| Serilog | 8.0.1 (Serilog.AspNetCore) | src/Api/Api.csproj |
| Swagger / OpenAPI | Swashbuckle 6.5.0 | src/Api/Api.csproj |
| xUnit | 2.9.2 | tests/Api.Tests/Api.Tests.csproj |
| Node.js | >=20 (`engines`) | src/Api/ClientApp/package.json |
| npm lockfile | lockfileVersion 3 | src/Api/ClientApp/package-lock.json |
| Sass | 1.77.8 | src/Api/ClientApp/package.json |
| jQuery, Bootstrap | 1.12.4, 3.4.1 | src/Api/wwwroot/lib |
| htmx, Chart.js, Font Awesome | 1.9.12, 4.4.1, 6.5.1 | src/Api/wwwroot/index.html |
| Visual Studio solution | Format 12.00, VS 17 | dotnet-deps-test.sln |

Support status to flag: .NET 8 is an LTS release whose support ended on 10 November 2026, so net8.0, the 8.0 SDK, ASP.NET Core 8 and EF Core 8 should all show as out of support. .NET Framework 4.8 is still supported as part of Windows.
