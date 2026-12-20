# LibraryMini

A small ASP.NET Core (.NET 10) Web API for managing books, built to practise clean backend structure.

## Features
- Layered design: Controller → Service → EF Core DbContext, wired with dependency injection
- EF Core with SQLite and migrations
- Soft delete with a global query filter (`HasQueryFilter`)
- Request validation with DTOs and DataAnnotations (automatic 400 ProblemDetails)
- Proper status codes: 201 Created with Location header, 204, 404
- Custom middleware:
  - request timing (logs method, path, status code, elapsed ms)
  - global exception handling (logs the error, returns a 500 ProblemDetails without a stack trace)

## Run it
    dotnet ef database update
    dotnet run

Then open `/swagger`.

## Endpoints
| Method | Route | Result |
|---|---|---|
| GET | /api/books | 200, all books (soft-deleted ones hidden) |
| GET | /api/books/{id} | 200 or 404 |
| POST | /api/books | 201 with Location header, or 400 if invalid |
| DELETE | /api/books/{id} | 204 (soft delete) or 404 |
