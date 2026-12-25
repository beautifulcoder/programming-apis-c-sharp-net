# Chapter 4: Cars API and Swagger

## Scope

Chapter 4 adds Swagger/OpenAPI documentation to the Cars API. The Swagger UI
and JSON document are enabled in Development. The HTTP launch profile listens
on `http://localhost:5283`.

## Build and run

From the repository root:

```powershell
dotnet build Chapter04\Cars.csproj --no-restore --nologo
dotnet run --no-build --launch-profile http --project Chapter04\Cars.csproj
```

Open `/swagger` for the UI or `/swagger/v1/swagger.json` for the OpenAPI
document. The examples that access car records still require the local SQL
Server database; start it with `.\setup-sqlserver.ps1`.

The `CarDto` string properties are declared `required`, matching the DTO's
non-null data contract.

The first database setup attempt raced SQL Server's recovery of the existing
`Cars` database: the connection probe succeeded before database recovery
finished, so schema initialization failed with “Database 5 cannot be
autostarted during server shutdown or startup.” The setup script now waits for
an existing `Cars` database to report `ONLINE` before initializing the schema;
it still allows a missing database so first-time setup can create it. The
updated script completed successfully against the existing volume.

## HTTP smoke test

Swagger UI and JSON both returned 200. `GET /car` returned the 398 active
dataset cars, and `GET /car/999999` returned 404. A temporary car was created
with `POST /car` (201), read back with its default `is_deleted: 0`, updated
with `PUT /car` (204), and soft-deleted with `DELETE /car/{id}` (204).
Chapter 4's single-car GET still returns a soft-deleted car with
`is_deleted: 1`; the temporary row was then physically removed. The database
was verified to retain 398 active rows.

The Chapter 4 API process and SQL Server container were stopped after testing.
The SQL Server data volume was left intact.

## API boundary smoke test

After the API boundary refactor, Chapter 4 was tested against SQL Server:

- Swagger JSON returned 200.
- `GET /car` returned 398 active dataset cars.
- `GET /car/999999` returned 404.
- `POST /car` returned 201 and an `id`-shaped `CarDto` response.
- `GET /car/{id}` returned the created DTO.
- `PUT /car` returned 204 and the updated DTO was returned by a follow-up GET.
- `DELETE /car/{id}` returned 204.
- The temporary row was physically removed; the database retained 398 active
  rows.

The Chapter 4 API process was stopped and SQL Server container
`programming-apis-cars-sqlserver-1` was stopped. Port 5283 was confirmed closed.

## Required DTO smoke test

After marking the DTO string fields `required`, Swagger UI and JSON returned
200, and POST with a missing required field returned 400. A complete POST
returned 201; GET, PUT, and soft-delete returned the expected 200, 204, and 204
responses, and the soft-deleted car remained readable. The temporary row was
physically removed and the active dataset count remained 398. The API process
and SQL Server container were stopped, and port 5283 was confirmed closed.
