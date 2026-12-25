# API Controller Boundaries

The Cars API examples in Chapters 3, 4, 5, and 8 route application operations
through `ICarService`; controllers do not call repositories directly.

Their HTTP requests and responses use `CarDto` rather than persistence entities.
Mapping occurs in the application layer. Chapter 4 maps manually; the other
examples use AutoMapper. Chapter 3's DTO does not expose `is_deleted`, so PUT
preserves the stored flag.

See [Refactor follow-ups](REFACTOR.md) for the completed refactor and tests.
