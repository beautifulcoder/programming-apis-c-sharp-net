# Chapter 8: DTOs, options, and Table Storage

The Cars DTO and Options examples use the shared SQL Server database described
in [SQL-DATABASE](SQL-DATABASE.md). Both projects build successfully.

## Table Storage and Azurite

The shared Azurite container exposes Table Storage on `127.0.0.1:10002`; see
[Azurite](AZURITE.md) for setup and cleanup. Both sample applications now use
`UseDevelopmentStorage=true` by default, so their Table Storage calls target
the Docker emulator instead of Azure. The Functions sample also accepts
`AzureStorageConnectionString` from configuration, and the console sample
accepts the `AZURE_STORAGE_CONNECTION_STRING` environment variable.

- The Azure Functions sample's `RegisterStorageTableServices` reads
  `AzureStorageConnectionString` and defaults to `UseDevelopmentStorage=true`.
  The host binds `MasterFileOptions` at startup. Its only function is still a
  health check; there is no HTTP function that writes a table entity.
- The integration tests use Testcontainers Azurite containers and write unique
  entities to the `TestFile` table. Each suite starts and disposes its own
  container and service provider; no shared emulator or fixed
  `UseDevelopmentStorage=true` setup is required.
- The Functions smoke suite also checks `/api/healthz` in a disposable host;
  that endpoint does not itself test storage access.
- The console sample creates one client/service and repeatedly generates
  exceptions to write to the `ExceptionsTable`; stop it with Ctrl+C.

No Aspire references, packages, or setup were found in Chapter 8's source or
project configuration.

## Local run findings

The Functions host requires both `AzureWebJobsStorage=UseDevelopmentStorage=true`
and `FUNCTIONS_WORKER_RUNTIME=dotnet-isolated`. The first run without the worker
runtime setting exited with "Worker runtime cannot be 'None'." With both values
set, Core Tools started the host and `GET /api/healthz` returned HTTP 200 with
`Healthy`. The health function itself does not exercise Table Storage; it only
checks that it can return its response.

The console sample ran for seven seconds and wrote four entities to the
Azurite `ExceptionsTable` (all four upserts returned HTTP 204). Its loop is
continuous, so it was stopped after confirming writes. The shared Azurite
container was stopped afterward; its persisted data remains available on the
next start.

## Build findings

The DTO and Options projects, the Table Storage solution, and the console
project all built. Removed the unnecessary explicit `System.Net.Http`,
`System.Net.Primitives`, and `System.Text.RegularExpressions` references from
the .NET 10 Functions project. An earlier forced rebuild reported four
integration-test nullability warnings; those were subsequently resolved.
