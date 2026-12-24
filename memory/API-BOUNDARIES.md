# API Controller Boundaries

Follow-up items for the Cars API chapter examples. No code changes are included
in this note.

## Controllers and repositories

Controllers should call the service layer rather than take a repository
dependency directly. Some controllers inject and call `ICarRepository`
themselves, while also injecting `ICarService`; for example, the list endpoint
in `Chapter03\Controllers\CarController.cs` and the list/detail endpoints in
`Chapter04\Controllers\CarController.cs`. The paging, validation, and
Chapter 8 examples also contain direct repository calls from controllers.

When revisiting these examples, route controller operations through the service
and keep repository access behind that service boundary.

## DTOs and entities at the HTTP boundary

The examples mix API DTOs (`CarDto`) and data entities (`Car`) in controller
inputs and outputs. A DTO is an API data-transfer shape, not specifically a
database-return type; entities are persistence/domain types. Exposing entities
couples the public API contract to internal data representation.

For a consistent API boundary, use request/response DTOs for all endpoints,
including list, detail, create, and update operations, and map between those
DTOs and entities within the application. In `Chapter08\DTO`, for example,
the detail GET maps to `CarDto`, but the list GET returns `Car` entities and
PUT accepts a `Car`. Its POST action also declares `ActionResult<Car>` while
returning a mapped `CarDto`; align the declared response type with the
response body when addressing this.
