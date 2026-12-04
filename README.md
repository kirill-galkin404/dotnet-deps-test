# dotnet-deps-test

A small .NET solution for testing dependency inventory tools. It declares dependencies in every common .NET way and also carries third-party code that doesn't come from NuGet. [EXPECTED.md](EXPECTED.md) lists what a scanner should find.

## What's inside

| Path | What it shows |
| --- | --- |
| `global.json` | Pins the .NET SDK to 8.0.404 |
| `Directory.Build.props` | Shared `TargetFramework`, `LangVersion`, `Nullable` for SDK-style projects |
| `.config/dotnet-tools.json` | Local tool: `dotnet-ef` |
| `src/Api` | ASP.NET Core 8 web API. Exact, floating (`8.*`) and range (`[13.0,14.0)`) versions, a build-only analyzer, `packages.lock.json`, a vendored DLL, vendored jQuery and Bootstrap, CDN scripts, and an npm `package.json` |
| `src/Data` | Class library with central package management (`Directory.Packages.props`) and one `VersionOverride` |
| `src/Legacy` | Old-style .NET Framework 4.8 project with `packages.config` and `HintPath` references into `packages/` |
| `tests/Api.Tests` | xUnit tests with Moq and coverlet |
| `lib/Semver/2.3.0` | Vendored open-source DLL, with its license and checksums |
| `collateral/` | A second, older solution (.NET 6, netstandard2.0, net48) with versions in MSBuild properties and child elements, a private feed and no lockfile. See [collateral/README.md](collateral/README.md) |

Some packages are old on purpose (Newtonsoft.Json 9.0.1, log4net 2.0.8, EntityFramework 6.2.0, AutoMapper 12.0.1, jQuery 1.12.4, Bootstrap 3.4.1), so support and vulnerability checks have something to flag. Don't use this code as a template.

## Build

```sh
dotnet tool restore
dotnet build tests/Api.Tests/Api.Tests.csproj
dotnet test tests/Api.Tests/Api.Tests.csproj
```

Api, Data and Api.Tests build and test with the .NET 8 SDK on Linux and macOS. `src/Legacy` needs Windows with the .NET Framework 4.8 Developer Pack, plus `nuget restore` to fill `packages/`. That folder isn't committed. Building the whole `.sln` elsewhere fails on Legacy.

The front-end build is optional:

```sh
cd src/Api/ClientApp
npm ci
npm run build:css
```

## Licenses

All bundled third-party code keeps its original license: jQuery (MIT), Bootstrap (MIT) and Semver (MIT). The license headers are left in the files. The repository's own code is MIT, see [LICENSE](LICENSE).
