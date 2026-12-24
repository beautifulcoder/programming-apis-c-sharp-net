# Build, lint, and format

Run these commands from the repository root.

## Build

```powershell
dotnet build ProgrammingAPIs.slnx --nologo
```

Build warnings include existing nullability and redundant package-reference
warnings.

## Forced rebuild findings

A forced rebuild reported 111 repository-wide warnings. These findings are not
caused by the API boundary refactor:

- 184 `CS8618` warnings: non-nullable properties that are not initialized.
- 16 `CS8603` warnings: possible null reference returns.
- 10 `CS8619` warnings: nullability mismatches in test configuration dictionaries.
- 6 `CS0105` warnings: duplicate `using` directives.
- 6 `CS8602` warnings: possible null dereferences.

Incremental builds may report zero warnings when outputs are up to date. A
`dotnet build ProgrammingAPIs.slnx --no-restore --no-incremental` forced rebuild
is needed to expose the full warning set.

## Vulnerable packages

Automatically check for and upgrade vulnerable NuGet packages when building
or maintaining the solution, including transitive dependencies. Check the
advisory for a patched version, then restore, build, and test affected
functionality. A direct package reference can override a vulnerable transitive
dependency; check compatibility when the fix requires a major-version upgrade.
This is a maintenance instruction, not a configured automatic update service.

```powershell
dotnet list ProgrammingAPIs.slnx package --vulnerable --include-transitive
dotnet nuget why <project.csproj> <package-name>
```

In December 2026, `Microsoft.Azure.Functions.Worker.Extensions.OpenApi` pulled
in vulnerable YamlDotNet 12.0.1. The AzureTableStorage project now directly
references 18.1.2, the patched version for
[GHSA-r5w3-c3gf-w53h](https://github.com/advisories/GHSA-r5w3-c3gf-w53h).
The solution audit found no vulnerable packages after the upgrade, and the
OpenAPI YAML rendering test passed.

## Lint

Use JetBrains `jb inspectcode` and its XML report format:

```powershell
jb inspectcode ProgrammingAPIs.slnx --output=- --format=Xml --no-build --verbosity=OFF
```

To save a lint report temporarily instead of writing XML documentation:

```powershell
jb inspectcode ProgrammingAPIs.slnx --output=inspectcode.xml --format=Xml --no-build --verbosity=OFF
```

The lint run reported 447 issues. The largest groups were 96 `CS8618`
warnings, 76 properties that can be made init-only, and 51 unused automatic
property accessors. The generated XML report is not kept in the repository.

## Format

Check formatting without modifying files:

```powershell
dotnet format ProgrammingAPIs.slnx --no-restore --verify-no-changes --verbosity minimal
```

Only fix formatting in files touched by the current changes. Do not let the
tool automatically reformat files. Reformat the entire solution only when
explicitly requested.
