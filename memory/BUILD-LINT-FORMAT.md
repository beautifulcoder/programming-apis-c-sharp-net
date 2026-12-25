# Build, lint, and format

Run these commands from the repository root.

## Build

```powershell
dotnet build ProgrammingAPIs.slnx --nologo
```

Build warnings include existing nullability and redundant package-reference
warnings.

## Forced rebuild findings

The non-nullable property initialization warnings were resolved by marking
required car entity and DTO string properties with `required`; the optional
options collection defaults to an empty list. The latest forced full-solution
build completes with 0 compiler warnings and 0 errors. Remaining nullable
contracts were corrected for missing car lookups, nullable orchestration
outputs, non-null `CarFlat` query results, and test configuration/service
resolution.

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

With the `.editorconfig` naming rule set to `hint`, the latest `jb inspectcode`
run reports 13 warnings and 148 suggestions. All 25 redundant `using`, 22
namespace, 11 unused local parameter, 6 redundant jump, and 5 nullable-API
condition warnings, plus 5 single-part partial type and 4 invalid XML
documentation warnings and 2 unresolved text references, have been resolved.
The only remaining warnings are 13 unused automatic property accessors. The
console sample's intentionally infinite entry point is marked `DoesNotReturn`;
its timestamp row keys use invariant culture. No compiler nullability warnings
remain.

Keep the 13 flagged accessors: seven getters on Azure Table Storage entities
are used for entity serialization, and six DTO setters are used by JSON
deserialization or AutoMapper. Static analysis can miss framework-driven
access; Dapper entity accessors also require care for database mapping.

The five nullable-API conditions were redundant POST body null checks in
`[ApiController]` actions. Chapter 3 was smoke-tested after their removal:
empty, JSON `null`, incomplete, and malformed bodies all returned HTTP 400.

Chapter 6, 7, and 9 Functions namespaces and the Cars `Program` namespaces now
match their project folders; Chapter 8 Table Storage namespaces are rooted at
`AzureTableStorage`. Related imports were updated. The generated XML report is
not kept in the repository.

## Format

Check formatting without modifying files:

```powershell
dotnet format ProgrammingAPIs.slnx --no-restore --verify-no-changes --verbosity minimal
```

Only fix formatting in files touched by the current changes. Do not let the
tool automatically reformat files. Reformat the entire solution only when
explicitly requested.
