# Chapter 3: Cars API

## Scope

Ran the Chapter 3 Cars API example against the existing local SQL Server 2025 database.

The project is `Chapter03\Cars.csproj`. Its HTTP launch profile listens on
`http://localhost:5283` and uses the Development environment.

## Setup

From the repository root:

```powershell
.\setup-sqlserver.ps1
```

The setup started `programming-apis-cars-sqlserver-1`, connected it to the
existing SQL Server data volume, and configured the Chapter 3 user secret.

## Build

```powershell
cd Chapter03
dotnet build --no-restore
```

The build succeeded with 21 warnings and no errors. The warnings included:

- `Microsoft.Extensions.DependencyInjection` is already available and was
  unnecessary as an explicit package reference.
- DTO and entity string properties do not use `required` or nullable
  initialization consistently.
- `CarService.Get` may return a null reference.
- An unused exception variable appears in `CarController.Insert`.

The running app also emitted an AutoMapper license warning for development and
testing.

The redundant `Microsoft.Extensions.DependencyInjection` package reference was
subsequently removed from the six Cars web projects; the web SDK supplies it.

## API run

```powershell
dotnet run --no-build --launch-profile http
```

The app listened on `http://localhost:5283`. The Swagger document was available
at `/swagger/v1/swagger.json`.

## Database observation

The initial database check found 400 rows: 398 dataset rows and 2 temporary test
rows left by an earlier smoke test. The dataset and test rows had
`is_deleted = NULL`, so `GET /car` returned no active cars because the repository
filters for `is_deleted = 0`.

Normalized the data without changing repository code:

```sql
UPDATE dbo.Car
SET is_deleted = 0
WHERE is_deleted IS NULL;

DELETE FROM dbo.Car
WHERE name LIKE N'Chapter03 test car%';
```

After normalization, `dbo.Car` had 398 active rows.

## HTTP smoke test

Commands used PowerShell `Invoke-WebRequest` and `Invoke-RestMethod`.

| Request | Result |
|---|---|
| `GET /swagger/v1/swagger.json` | 200 |
| `GET /car` | 200; 398 active cars |
| `GET /car/{first-id}` | 200 |
| `GET /car/999999` | 404 |
| `POST /car` | 201; test car created |
| `PUT /car` | 204 |
| `DELETE /car/{created-id}` | 204 |
| `GET /car/{deleted-id}` | 404 |

The `POST` body used the DTO property names (`Id`, `Name`, `Mpg`, `ModelYear`,
and similar names).

At the time, the `PUT` body used the entity property names and lower-case fields
(`id`, `name`, `mpg`, `model_year`, `origin`, and `is_deleted`). This is the
historical payload; the current API uses the DTO shape instead:

```json
{
  "id": 2005,
  "name": "Chapter03 test car updated",
  "mpg": "31",
  "cylinders": "4",
  "displacement": "100",
  "horsepower": "121",
  "weight": "2490",
  "acceleration": "14",
  "model_year": "2026",
  "origin": "USA",
  "is_deleted": 0
}
```

During the original run, the entity defined `is_deleted` as a nullable string,
so a numeric JSON value failed PUT validation. It is now `int?`, matching the
nullable SQL `int`; the DTO has no deletion flag. New Chapter 3 cars default
to `0` so they are visible to the repository's active-car filter.
After the change, a fresh POST was immediately readable with `is_deleted: 0`;
the then-current entity-based PUT, GET, DELETE, and final 404 all passed.
The test row was removed and the 398 dataset rows remained active.

## DTO update regression

The later DTO-boundary refactor made PUT map a DTO without an `is_deleted`
field to a new entity, causing updates to write NULL and disappear from active
reads. PUT now uses a dedicated SQL update that leaves `is_deleted` unchanged,
including for previously deleted or NULL-flagged rows, and does not insert a
missing row. `Tests\Chapter03.IntegrationTests` exercises POST, active PUT and
GET, DELETE, and PUT with deleted and NULL flags against disposable SQL Server.

The entity flag mismatch was also corrected in Chapter 4, Chapter 5 Paging
and Validation, and Chapter 8 DTO and Options. Chapter 4's DTO does not expose
the flag; the Chapter 5 and 8 DTOs use numeric flags. See `SQL-DATABASE.md`
for the shared behavior and verification.

## Cleanup

Removed the test cars and verified that 398 active dataset rows remained.

Stopped the Chapter 3 API process and SQL Server container:

```powershell
docker stop programming-apis-cars-sqlserver-1
docker ps
```
