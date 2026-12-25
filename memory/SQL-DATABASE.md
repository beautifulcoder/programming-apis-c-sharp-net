# Cars SQL Server reference

The Cars examples in chapters 3, 4, 5, and 8 use SQL Server 2025 Developer
in Docker. The database is named `Cars`; its tables are `dbo.Car` and
`dbo.Options`. The setup is defined in `compose.yaml` and
`Chapter02\initialize-docker.sql`.

The container is named `programming-apis-cars-sqlserver-1` and listens on
`127.0.0.1,14333`. Its data lives in the Docker volume
`programming-apis-cars_sqlserver-data-2025`, so it survives stopping or
removing the container. Removing the volume deletes the database data.

## Deletion flag

`dbo.Car.is_deleted` is a nullable SQL `int`: `0` is active and `1` is
soft-deleted. All Cars entities in Chapters 3, 4, 5, and 8 use `int?`;
the Chapter 5 and 8 DTOs also use `int?`. Send JSON numbers such as
`"is_deleted": 0`, not strings. Chapter 3's DTO has no deletion flag.

New cars default to active when the flag is omitted. SQL `NULL` remains
nullable on reads; Chapter 3 PUT preserves the stored flag because its DTO
does not expose it, while the later DTOs can supply it. The examples'
active-list queries only match `0`, so `NULL` rows are not listed as active.
The Chapter 5 Validation and
Chapter 8 Options POST validators require numeric `0`; they reject `1` and
`null`. Chapter 8 Options maps the flag from the joined car row into its DTO.
Chapter 3's single-car lookup excludes deleted and `NULL` rows; the other
examples' single-car lookups do not apply that filter.

After normalization, all six Cars projects built. SQL-backed checks exercised
creation, numeric updates, `NULL` updates, and soft deletion before the DTO
boundary refactor; the five later examples also returned `NULL` and `1`
correctly on individual reads. Chapter 3's DTO PUT now preserves the existing
flag. The two
validators rejected `1` and `null`. Test rows were removed, the 398 dataset
rows remained active, and SQL Server was stopped.

## Starting and stopping

With Docker running, start and configure the database from the project root:

```powershell
.\setup-sqlserver.ps1
```

The setup uses the existing volume and creates the database and tables only
if needed. It stores the local password in the ignored `.env` file and
configures .NET user secrets. Keep `.env` private: replacing it does not
change the password already stored in the volume. The APIs use these secrets
in the Development environment.

Stop the SQL Server container after running examples; do not leave containers
running. Stop any example application processes started for the task too.
The plan is to delete the SQL Server container, its persistent volume, and
the downloaded dataset and related Docker resources once finished with the
book. Keep them until then; deleting the container alone does not delete the
volume.

```powershell
docker stop programming-apis-cars-sqlserver-1
docker ps
```

## Dataset and import

The book's dataset is [Car information dataset on Kaggle](https://www.kaggle.com/datasets/tawfikelmetwally/automobile-dataset),
identified in [repository issue #5](https://github.com/PacktPublishing/Programming-APIs-with-C-Sharp-and-.NET/issues/5).
The downloaded CSV is `Chapter02\Automobile.csv` (19,285 bytes). It has
398 data rows; six have blank horsepower values, which were imported as empty
strings because the column is not nullable. The Kaggle page describes 399
rows, but the downloaded file has 398 data rows plus the header.

The CSV was read and converted to SQL `INSERT` values. The generated SQL
selected `Cars`, checked that `dbo.Car` was empty, inserted the data in a
transaction, and compared the inserted values with the CSV before committing.
The SQL was piped into `sqlcmd` inside the container:

```powershell
Get-Content -Raw -Encoding UTF8 $sqlFile |
  docker exec -i programming-apis-cars-sqlserver-1 bash -c '/opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$MSSQL_SA_PASSWORD" -C -b'
```

`$sqlFile` was a temporary generated file and has been deleted; this command
is a record of the import, not a standalone re-import script. The container's
environment supplies the password. SQL Server can accept connections before
the `Cars` database is ready, so wait for that database before querying it.

The 398 rows and six blank horsepower values were verified after restarting
the container. The container was then stopped.
