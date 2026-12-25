# Refactor Follow-ups

Follow-up backlog for repository-wide cleanup.

## API boundaries

- Controllers must use the service layer for application operations and must not
  inject or call repository interfaces directly.
- HTTP request and response shapes must use DTOs rather than persistence entities.
- Map between request/response DTOs and entities in the application or
  service/mapping layer, not through controller leakage of entity types.
- Every action should declare the same DTO type as the response it returns.
- This pass refactors the Cars API examples across Chapters 3, 4, 5, and 8
  where controllers and DTO/entity boundaries are inconsistent.
- Refactor completed: Cars controllers no longer inject or call
  `ICarRepository`; list and detail operations now route through `ICarService`.
- Refactor completed: list, detail, and update actions in the Cars examples now
  use DTO shapes; update actions map DTOs to entities in the application layer.
- Chapter 4 now has a `CarDto` and manual controller mapping so it has an
  explicit HTTP boundary despite not using AutoMapper.

## Primary constructors

- Primary constructors should be used across the code base where a class currently
  has a constructor whose only purpose is dependency injection or field assignment.
- Replace separate `private readonly` fields plus explicit constructors with
  primary constructor parameters and use them directly.
- Name primary constructor instance dependencies with underscore-prefixed names
  such as `_carRepository`, `_logger`, and `_tableServiceClient`.
- Preserve existing constructor behavior, parameter validation, and accessibility
  when converting constructors with initialization logic beyond simple assignment.
- Start with the first pass in this session; defer unrelated API and test cleanup.
- Remove dependencies and local variables that are demonstrably unused during
  primary-constructor refactoring. Current cleanup removed unused controller
  logger dependencies, unused Product options dependencies, unused HTTP request
  bindings, and unused exception catch variables.
- Targeted JetBrains inspection found no remaining:
  - `NotAccessedPrimaryConstructorParameterCompiler` hints
  - `UnusedParameter.Global` hints
  - `UnusedVariable.Compiler` hints
  - `UnusedParameter.Local` hints

## Unit tests

- Six isolated Cars unit-test projects cover service behavior across Chapters 3,
  4, 5, and 8, plus the Chapter 5 Validation and Chapter 8 Options validators.
  Their shared, conditionally compiled tests are in `Tests\Shared`.
- Prioritize tests that expose real behavior changes and are currently missing.
- Cars controllers, mapping, and client apps remain unit-test candidates. The
  simple Functions examples are better covered by host smoke tests. Run the
  existing Cars unit tests without infrastructure using
  `dotnet test ProgrammingAPIs.slnx --filter "FullyQualifiedName~CarsUnitTests"`.
- The Table Storage test projects contain three container-backed upsert tests
  and one isolated OpenAPI YAML rendering test.
- Cars chapters use separate `Cars.csproj` projects and overlapping `Cars`
  namespaces; isolate their test targets to avoid assembly/type collisions.

## Integration tests

- Full suite: `dotnet test ProgrammingAPIs.slnx -m:1 --nologo` passed all
  109 tests on December 25, 2026, with none skipped. Docker is required;
  `-m:1` runs test projects sequentially to limit container memory use.
- Add at least one integration test project or test suite per project file being
  integrated, so every runnable project has an integration coverage target.
- Integration tests should use Testcontainers instead of assumptions about
  local developer services or manually configured emulator processes.
- Six isolated Cars integration projects share `Tests\Shared\CarsApiSmokeTests.cs`.
  They exercise create, list, detail, delete, and missing-car HTTP requests
  against disposable SQL Server 2025 containers using `Chapter02\initialize-docker.sql`.
  Run sequentially with
  `dotnet test ProgrammingAPIs.slnx --filter "FullyQualifiedName~CarsIntegrationTests" -m:1`.
- Chapter 3 PUT now uses an update that leaves the stored `is_deleted` flag
  unchanged. Its integration smoke test checks active, deleted, and NULL flags,
  and its service unit test checks a missing car is not inserted.
- The Table Storage integration projects now reference Testcontainers.Azurite
  and start disposable `mcr.microsoft.com/azure-storage/azurite:3.35.0`
  containers with unique entity keys.
- Their service providers and containers are disposed through xUnit
  `IAsyncLifetime`; they no longer use `UseDevelopmentStorage=true`.
- `Tests\Functions.IntegrationTests` runs each Chapter 6, 7, 8, and 9 Functions
  host in a disposable .NET 10 Functions container with isolated Azurite. It
  checks an HTTP route in each host and completes the Chapter 7 orchestration
  after sending an event. Local settings are excluded from container copies;
  Chapter 9's test does not cover authentication.
- Use container lifecycle and cleanup consistent with the repository's existing
  runtime cleanup guidance.
