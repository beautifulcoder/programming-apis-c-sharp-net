# Chapter 5: Pagination and POST Validation

## Pagination

The paging example now accepts `showDeleted`, `pageNumber`, and `pageSize` as
query parameters. Defaults are `showDeleted=false`, `pageNumber=1`, and
`pageSize=10`.

The repository calculates SQL Server's row offset as
`(pageNumber - 1) * pageSize` and passes that value to
`OFFSET @Offset ROWS`. Passing `pageNumber` directly was incorrect because it
skips the wrong number of rows after the first page.

The controller rejects `pageNumber` or `pageSize` values below 1 with 400.
`GET /car?pageNumber=2&pageSize=5` was verified to return the second five-row
page, and `GET /car?pageNumber=0&pageSize=5` returned 400.

## POST validation

The FluentValidation rule for `Is_Deleted` is now an error, not a warning:

```csharp
RuleFor(car => car.Is_Deleted)
    .Cascade(CascadeMode.Stop)
    .NotNull()
    .Equal(0)
    .WithMessage("Car must have value zero");
```

`POST /car` with `is_Deleted: 1` returned 400 and the validation error payload.
A valid POST with `is_Deleted: 0` returned 201; the temporary row was then
soft-deleted and physically removed.

## Verification

Both Chapter 5 projects build with 0 warnings and 0 errors. SQL Server was
initialized from `Chapter02\initialize-docker.sql`, the SQL Server container
was stopped after testing, and the Chapter 5 API processes were stopped.
