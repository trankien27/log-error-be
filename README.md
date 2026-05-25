# CleanArchitecture Backend

Backend .NET project scaffolded with Clean Architecture boundaries.

## Projects

- `CleanArchitecture.Api`: HTTP controllers and API startup.
- `CleanArchitecture.Application`: use cases, DTOs, interfaces, mapping, and validation.
- `CleanArchitecture.Domain`: domain entities and business behavior.
- `CleanArchitecture.Infrastructure`: repository implementations and external integrations.

## Run

```bash
dotnet run --project src/CleanArchitecture.Api
```

## Example Endpoint

```http
GET /api/todos
POST /api/todos
GET /api/todos/{id}
PUT /api/todos/{id}
DELETE /api/todos/{id}
```

The current repository is in-memory so the API runs without database setup. Replace `InMemoryTodoRepository` with an EF Core repository when database requirements are defined.
