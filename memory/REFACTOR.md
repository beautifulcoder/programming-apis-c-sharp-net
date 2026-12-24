# Refactor Follow-ups

Follow-up backlog for repository-wide cleanup. No implementation in this pass.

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

- The repository has virtually no unit test coverage; add focused tests for
  services and application behavior rather than relying mainly on integration
  tests.
- Prioritize tests that expose real behavior changes and are currently missing.

## Integration tests

- Add at least one integration test project or test suite per project file being
  integrated, so every runnable project has an integration coverage target.
- Integration tests should use Testcontainers instead of assumptions about
  local developer services or manually configured emulator processes.
- The current Table Storage integration projects do not reference Testcontainers.
- Current integration setup uses `UseDevelopmentStorage=true` and should be
  replaced or isolated with disposable container-backed infrastructure.
- Use container lifecycle and cleanup consistent with the repository's existing
  runtime cleanup guidance.
