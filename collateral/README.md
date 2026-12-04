# Collateral (test fixture)

An older .NET solution with invented names (Contoso). It copies the shape of a codebase where a dependency scanner found almost nothing: versions in child elements and MSBuild properties, per-framework conditions, a HintPath into `packages/`, a private NuGet feed, and no lockfile. The expected results are in the "Collateral solution" section of [EXPECTED.md](../EXPECTED.md).

## Build

`Contoso.Core.APIClient` and `Contoso.Core.OAuth` come from a private feed that doesn't exist, so a plain `dotnet restore Collateral.sln` fails for every project (NU1301). To build the public part:

```sh
dotnet restore Collateral.sln --ignore-failed-sources
dotnet build tests/Contoso.Collateral.Tests
dotnet test tests/Contoso.Collateral.Tests
```

That restores and builds every project except Contoso.Collateral.Clients and Contoso.Collateral.Api, which depend on the private packages. The net48 build of Contoso.Collateral.Exports warns that it can't find `GemBox.Spreadsheet.dll` in `packages/` (MSB3245). That's expected.
