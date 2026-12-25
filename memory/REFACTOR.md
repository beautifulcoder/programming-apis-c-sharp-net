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
- Cars controllers and mapping, Functions, and client apps still need focused
  unit tests. Run the existing Cars unit tests without infrastructure using
  `dotnet test ProgrammingAPIs.slnx --filter "FullyQualifiedName~CarsUnitTests"`.
- The existing Table Storage test projects contain three emulator-dependent
  upsert tests and one isolated OpenAPI YAML rendering test.
- Cars chapters use separate `Cars.csproj` projects and overlapping `Cars`
  namespaces; isolate their test targets to avoid assembly/type collisions.

## Integration tests

- Add at least one integration test project or test suite per project file being
  integrated, so every runnable project has an integration coverage target.
- Integration tests should use Testcontainers instead of assumptions about
  local developer services or manually configured emulator processes.
- The current Table Storage integration projects do not reference Testcontainers.
- Current integration setup uses `UseDevelopmentStorage=true` and should be
  replaced or isolated with disposable container-backed infrastructure.
- Existing storage tests write to the fixed `TestFile` table and do not clean
  up their rows; do not run them against a shared emulator without isolation.
- Use container lifecycle and cleanup consistent with the repository's existing
  runtime cleanup guidance.
