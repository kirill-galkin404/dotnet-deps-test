# Expected inventory

This is the answer key. The repository holds two solutions, and each has its own section:

- [Root solution](#dependencies): `dotnet-deps-test.sln`, modern .NET 8 with lockfiles.
- [Collateral solution](#collateral-solution-collateral): `collateral/Collateral.sln`, an older .NET 6 / netstandard2.0 / net48 codebase with no lockfile and a private feed.

Run a dependency scanner over the repository and compare its output with the tables in each section. The comparison rules below apply to both.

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
| 23 | htmx (htmx.org) | JavaScript (CDN) | 1.9.12 | — | external | runtime | src/Api/wwwroot/index.html (unpkg.com) | The npm name is in the URL: `htmx.org`. Licence 0BSD |
| 24 | Chart.js (chart.js) | JavaScript (CDN) | 4.4.1 | — | external | runtime | src/Api/wwwroot/index.html (cdn.jsdelivr.net) | |
| 25 | Font Awesome Free (@fortawesome/fontawesome-free) | CSS (CDN) | 6.5.1 | — | external | runtime | src/Api/wwwroot/index.html (cdnjs.cloudflare.com) | cdnjs calls it `font-awesome`, but the npm package `font-awesome` stops at 4.7.0. Record it as `@fortawesome/fontawesome-free`, whose licence is `CC-BY-4.0 AND MIT AND OFL-1.1` (Permissive) |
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

Runtime rows. A scanner that lists runtimes (net8.0, net48, the 8.0 SDK, and ASP.NET Core 8.0, which `Microsoft.NET.Sdk.Web` brings on net8.0) should show no package licence for them: "—", not "Unknown". ASP.NET Core 8 has the same support dates as .NET 8.

A Tech stack row named "ASP.NET Core 8" should read **ASP.NET Core 8.0**, even though no PackageReference names ASP.NET Core. A row named "Entity Framework Core 8" should read **8.0.11**, from `Microsoft.EntityFrameworkCore.Sqlite`. A row naming htmx should list **htmx 1.9.12** (`htmx.org`).

Support status to flag: .NET 8 is an LTS release whose support ended on 10 November 2026, so net8.0, the 8.0 SDK, ASP.NET Core 8 and EF Core 8 should all show as out of support. .NET Framework 4.8 is still supported as part of Windows.

---

## Collateral solution (`collateral/`)

`collateral/Collateral.sln` copies the shape of a real customer codebase where a scanner found only one package. The names are invented (Contoso). It has 11 projects: an ASP.NET Core 6 API, eight libraries (six multi-target `netstandard2.0;net48`), a library that only references private-feed packages, and an xUnit test project.

What makes it hard for a scanner, and where each case lives:

| Shape | Where | Packages |
| --- | --- | --- |
| Version as a child element, `<PackageReference Include="X"><Version>1.2.3</Version></PackageReference>` | Api, Messaging, Templates | Swashbuckle.AspNetCore, MassTransit, MassTransit.RabbitMQ, DotLiquid |
| Version from an MSBuild property set in `collateral/Directory.Build.props` | Api, Business, Logging | Autofac.Extensions.DependencyInjection (`$(AutofacExtensionsVersion)`), Autofac (`$(AutofacVersion)`), NLog (`$(NLogVersion)`) |
| Version from an MSBuild property in `collateral/build/Versions.props`, pulled in with `<Import>` | Data | Dapper, Dapper.Contrib, System.Data.SqlClient |
| Conditional `ItemGroup` per target framework | Business, Exports | Newtonsoft.Json (12.0.3 for net48, 13.0.1 for netstandard2.0), GemBox.Spreadsheet |
| `<Reference>` with a `HintPath` into `packages/` and no `packages.config` | Exports (net48 only) | GemBox.Spreadsheet. The only version clues are the folder name and the assembly `Version=` |
| Private feed in `collateral/nuget.config`, packages not on nuget.org | Clients | Contoso.Core.APIClient, Contoso.Core.OAuth |
| No packages at all | Domain (no references), Contracts (one `ProjectReference`) | none |
| No lockfile anywhere in `collateral/`, no `global.json` of its own | whole solution | all |

Two inherited files to keep in mind. `collateral/Directory.Build.props` stops MSBuild from importing the root `Directory.Build.props`, so the root's net8.0 settings don't apply here. The root `global.json` (SDK 8.0.404) does apply when you run `dotnet` from inside `collateral/`, because the SDK searches parent folders for it. The customer repo had no `global.json`, so a scanner should not report an SDK pin for this solution unless it says where the pin came from.

### Collateral dependencies

Resolved is `—` for every row because nothing in `collateral/` is locked. A scanner should still report the declared version: each one below is exact once the MSBuild property is expanded.

| # | Name | Declared | Expected version | Scope | File | Shape | Notes |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | Swashbuckle.AspNetCore | `<Version>6.2.3</Version>` | 6.2.3 | runtime | src/Contoso.Collateral.Api/Contoso.Collateral.Api.csproj | child element | |
| 2 | Microsoft.AspNetCore.Mvc.Versioning | 5.0.0 | 5.0.0 | runtime | src/Contoso.Collateral.Api/Contoso.Collateral.Api.csproj | attribute | Deprecated on nuget.org, replaced by Asp.Versioning.Mvc |
| 3 | Microsoft.AspNetCore.Mvc.Versioning.ApiExplorer | 5.0.0 | 5.0.0 | runtime | src/Contoso.Collateral.Api/Contoso.Collateral.Api.csproj | attribute | Deprecated on nuget.org |
| 4 | Autofac.Extensions.DependencyInjection | `$(AutofacExtensionsVersion)` | 7.2.0 | runtime | src/Contoso.Collateral.Api/Contoso.Collateral.Api.csproj | property, collateral/Directory.Build.props | |
| 5 | NLog.Web.AspNetCore | 4.14.0 | 4.14.0 | runtime | src/Contoso.Collateral.Api/Contoso.Collateral.Api.csproj | attribute | Old major, current is 6.x |
| 6 | IdentityServer4 | 4.1.2 | 4.1.2 | runtime | src/Contoso.Collateral.Api/Contoso.Collateral.Api.csproj | attribute | Deprecated (Legacy, CriticalBugs), replaced by Duende.IdentityServer. Restore reports a moderate advisory |
| 7 | Newtonsoft.Json | 13.0.1 | 13.0.1 | runtime | src/Contoso.Collateral.Api/Contoso.Collateral.Api.csproj | attribute | |
| 8 | AutoMapper | 10.1.1 | 10.1.1 | runtime | src/Contoso.Collateral.Business/Contoso.Collateral.Business.csproj | attribute | Restore reports a high advisory |
| 9 | Autofac | `$(AutofacVersion)` | 6.3.0 | runtime | src/Contoso.Collateral.Business/Contoso.Collateral.Business.csproj | property, collateral/Directory.Build.props | |
| 10 | Newtonsoft.Json | 12.0.3 | 12.0.3 | runtime (net48 only) | src/Contoso.Collateral.Business/Contoso.Collateral.Business.csproj | conditional ItemGroup, net48 | Restore reports a high advisory |
| 11 | Newtonsoft.Json | 13.0.1 | 13.0.1 | runtime (netstandard2.0 only) | src/Contoso.Collateral.Business/Contoso.Collateral.Business.csproj | conditional ItemGroup, netstandard2.0 | |
| 12 | Dapper | `$(DapperVersion)` | 2.0.123 | runtime | src/Contoso.Collateral.Data/Contoso.Collateral.Data.csproj | property, collateral/build/Versions.props via `<Import>` | |
| 13 | Dapper.Contrib | `$(DapperContribVersion)` | 2.0.78 | runtime | src/Contoso.Collateral.Data/Contoso.Collateral.Data.csproj | property, collateral/build/Versions.props via `<Import>` | |
| 14 | System.Data.SqlClient | `$(SqlClientVersion)` | 4.8.5 | runtime | src/Contoso.Collateral.Data/Contoso.Collateral.Data.csproj | property, collateral/build/Versions.props via `<Import>` | Restore reports a high advisory. Superseded by Microsoft.Data.SqlClient, though nuget.org doesn't mark it deprecated |
| 15 | MassTransit | `<Version>7.3.1</Version>` | 7.3.1 | runtime | src/Contoso.Collateral.Messaging/Contoso.Collateral.Messaging.csproj | child element | Old major, current is 9.x |
| 16 | MassTransit.RabbitMQ | `<Version>7.3.1</Version>` | 7.3.1 | runtime | src/Contoso.Collateral.Messaging/Contoso.Collateral.Messaging.csproj | child element | |
| 17 | DotLiquid | `<Version>2.2.692</Version>` | 2.2.692 | runtime | src/Contoso.Collateral.Templates/Contoso.Collateral.Templates.csproj | child element | |
| 18 | GemBox.Spreadsheet | 47.0.1418 | 47.0.1418 | runtime (netstandard2.0 only) | src/Contoso.Collateral.Exports/Contoso.Collateral.Exports.csproj | conditional ItemGroup, netstandard2.0 | Commercial license, no SPDX expression on nuget.org |
| 19 | GemBox.Spreadsheet | HintPath `packages\GemBox.Spreadsheet.47.0.1418\...` | 47.0.1418 | runtime (net48 only) | src/Contoso.Collateral.Exports/Contoso.Collateral.Exports.csproj | `<Reference>` + HintPath, conditional net48 | No package manifest. Version only from the folder name and `Version=47.0.0.1418` |
| 20 | NLog | `$(NLogVersion)` | 4.7.15 | runtime | src/Contoso.Collateral.Logging/Contoso.Collateral.Logging.csproj | property, collateral/Directory.Build.props | Old major, current is 6.x |
| 21 | OpenTracing | 0.12.1 | 0.12.1 | runtime | src/Contoso.Collateral.Logging/Contoso.Collateral.Logging.csproj | attribute | Deprecated on nuget.org (Legacy). OpenTracing was archived in favor of OpenTelemetry |
| 22 | Contoso.Core.APIClient | 3.3.0 | 3.3.0 | runtime | src/Contoso.Collateral.Clients/Contoso.Collateral.Clients.csproj | attribute, private feed | Should show **Not found in the registry** (support, license and CVE unknown) |
| 23 | Contoso.Core.OAuth | 2.1.0 | 2.1.0 | runtime | src/Contoso.Collateral.Clients/Contoso.Collateral.Clients.csproj | attribute, private feed | Should show **Not found in the registry** |
| 24 | Microsoft.NET.Test.Sdk | 16.11.0 | 16.11.0 | test | tests/Contoso.Collateral.Tests/Contoso.Collateral.Tests.csproj | attribute | |
| 25 | xunit | 2.4.1 | 2.4.1 | test | tests/Contoso.Collateral.Tests/Contoso.Collateral.Tests.csproj | attribute | |
| 26 | xunit.runner.visualstudio | 2.4.3 | 2.4.3 | test | tests/Contoso.Collateral.Tests/Contoso.Collateral.Tests.csproj | attribute | `PrivateAssets=all` |
| 27 | Moq | 4.16.1 | 4.16.1 | test | tests/Contoso.Collateral.Tests/Contoso.Collateral.Tests.csproj | attribute | |

All rows are ecosystem NuGet and origin `declared`, except row 19. Its origin is a DLL the build expects in `packages/`, which isn't committed, so report it as `bundled` or as an unresolved reference.

### Collateral counts

- 27 rows, 24 distinct names (Newtonsoft.Json has 3 rows, GemBox.Spreadsheet has 2).
- By scope: runtime 23, test 4.
- By shape: attribute 13, child element 4, property from Directory.Build.props 3, property from imported Versions.props 3, conditional ItemGroup 3 (rows 10, 11, 18), HintPath 1 (row 19, also conditional). The private-feed rows 22 and 23 are counted as attribute.
- Rows whose version comes from an MSBuild property: 6. A scanner that doesn't expand properties should still list these packages, with the version marked unresolved, never dropped.
- Not in the registry: 2 (Contoso.Core.APIClient, Contoso.Core.OAuth).
- Support or security flags: 9 rows. Deprecated on nuget.org: Microsoft.AspNetCore.Mvc.Versioning, Microsoft.AspNetCore.Mvc.Versioning.ApiExplorer, IdentityServer4, OpenTracing. Advisories reported by `dotnet restore` (SDK 8 audit): AutoMapper 10.1.1, Newtonsoft.Json 12.0.3, System.Data.SqlClient 4.8.5, IdentityServer4 4.1.2. Commercial license: GemBox.Spreadsheet (2 rows).
- Projects with no packages: Contoso.Collateral.Domain and Contoso.Collateral.Contracts. They shouldn't add rows.

### Collateral tech stack

| Technology | Expected version | Where it comes from |
| --- | --- | --- |
| .NET (target) | net6.0. Out of support since 12 November 2024 | Api and Tests `TargetFramework` |
| .NET Standard (target) | netstandard2.0 | `TargetFramework`/`TargetFrameworks` in all libraries |
| .NET Framework (target) | 4.8 (net48) | `TargetFrameworks` in Business, Data, Exports, Logging, Templates |
| C# | 10.0 | collateral/Directory.Build.props `LangVersion` |
| ASP.NET Core | 6 (controllers, API versioning, Swagger). Both solutions' ASP.NET Core must survive when a scanner merges the two: 8.0 for the root, 6.0 here | `Microsoft.NET.Sdk.Web` on net6.0 |
| .NET SDK | not pinned by this solution (see the note on the root `global.json` above) | none |
| SQL Server | version not declared | System.Data.SqlClient, Dapper, `ConnectionStrings` in src/Contoso.Collateral.Api/appsettings.json |
| RabbitMQ | version not declared | MassTransit.RabbitMQ 7.3.1, `RabbitMq:Host` in appsettings.json |
| Autofac | 6.3.0 | collateral/Directory.Build.props |
| AutoMapper | 10.1.1 | Business |
| Dapper | 2.0.123 | collateral/build/Versions.props |
| MassTransit | 7.3.1 | Messaging |
| NLog | 4.7.15 (NLog.Web.AspNetCore 4.14.0) | collateral/Directory.Build.props, Api |
| IdentityServer4 | 4.1.2 | Api |
| Swashbuckle | 6.2.3 | Api |
| xUnit | 2.4.1 | Tests |

Every versioned row in this table has a concrete version in the files. The original bug showed all of them as "not pinned" or "No version". That's the regression to check.
