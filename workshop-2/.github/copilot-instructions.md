# Project Instructions — AllPhi.ProjectManager

Training sample project for the AllPhi "AI For Developers" workshops. It is a local-only
ASP.NET Core Web API for managing projects, tasks, and comments. Keep changes consistent with
the patterns below — this codebase is used to teach conventions, so convention drift is a defect.

## Architecture

CQRS with MediatR:

- **Commands** are writes (create, update, delete, complete, archive). **Queries** are reads.
- Every Command has a matching FluentValidation validator.
- Validation runs automatically via `ValidationBehaviour` in the MediatR pipeline — handlers do
  not validate their own input.
- Controllers are thin: dispatch to MediatR, return an HTTP result, nothing else.
- Business logic lives in domain entity methods or in handlers. Never in controllers, never in
  the DbContext.

## Solution structure

- `AllPhi.ProjectManager.Api` — controllers, middleware, `Program.cs`
- `AllPhi.ProjectManager.Application` — MediatR handlers, validators, DTOs
- `AllPhi.ProjectManager.Domain` — entities, enums
- `AllPhi.ProjectManager.Infrastructure` — EF Core DbContext, migrations, seed data

`Application` does **not** reference `Infrastructure`. This is enforced by the project graph, so
a handler typed against a concrete Infrastructure type will not compile.

## Conventions

- **Entities** live in `Domain/Entities/`. Private setters, private parameterless constructor for
  EF Core, static `Create(...)` factory methods, behaviour exposed as instance methods
  (`Update`, `Complete`, `Delete`). Collections are backed by a private `List<T>` and exposed as
  `IReadOnlyCollection<T>`.
- **Handlers** live in `Application/[Entity]/Commands/[CommandName]/` or
  `Application/[Entity]/Queries/[QueryName]/`. Each slice gets its own folder holding the
  request record, the handler, and (for commands) the validator.
- **Commands and Queries** are positional records: `public record ArchiveProjectCommand(Guid Id) : IRequest;`
- **DTOs** are property-style records with `required ... { get; init; }` members and an XML doc
  comment on every member. DTOs **project enums to `string`** (`Status = p.Status.ToString()`).
  Do not expose enum-typed members on a DTO, and do not use positional records for DTOs.
- **Naming:** PascalCase for public members, `_camelCase` for private fields.
- **XML doc comments** on all public types and members.
- **Language/runtime:** `net10.0`, C# 14, nullable reference types enabled.
- **Testing:** xUnit + Moq + FluentAssertions.

## Data access rules

These are the rules most often broken, and the breakages pass the unit test suite:

- **Handlers inject `IApplicationDbContext`**, never the concrete `ApplicationDbContext`. The
  interface is at `Application/Common/Interfaces/IApplicationDbContext.cs` and exposes
  `Projects`, `TaskItems`, `Comments`, and `SaveChangesAsync`.
- **Use an explicit `join` when a query projects data from a related entity** — for example a
  task projection that needs the project name. Do not rely on `Include` + navigation property:
  `Include` is silently discarded when the query projects to a non-entity type, and there is
  deliberately no `TaskItem.Project` navigation property. `Include` is correct only when you are
  loading entities to mutate them (e.g. loading a project with its tasks in order to archive them).
- **Anything SQLite cannot evaluate per row must be computed after `ToListAsync()`** — never
  inside the projection. This includes `TimeSpan.TotalDays`, `DateTimeOffset` arithmetic, and
  ISO week numbers (`System.Globalization.ISOWeek`).
- **Do not use computed entity properties inside a query.** `TaskItem.IsOverdue` is computed in
  memory and cannot be translated to SQL. Use it in business logic and tests; in query handlers
  write the equivalent explicit comparison (`DueDate < now && (Status == Todo || Status == InProgress)`).
- **Filter and order in the query, not after materialisation.** Put `.Where(...)` and
  `.OrderBy(...)` before `.ToListAsync()`.

## Database

- SQLite via EF Core, code-first migrations. Adding or changing entity state requires a migration
  (`dotnet ef migrations add <Name>` in the Infrastructure project).
- Soft deletes via the `IsDeleted` flag — never hard-delete.
- Global query filters on `Project` and `TaskItem` exclude soft-deleted rows automatically.
  `IsDeleted` is the only query filter; do not add more.
- Seed data is applied via `ModelBuilder.HasData()` in `SeedData.cs`.

## API conventions

- Routes are attribute-based on the controller: `[Route("api/projects")]`, `[HttpGet("{id:guid}")]`.
- Annotate every action with `[ProducesResponseType]` for each status code it can return.
- State-changing actions that return no body return `NoContent()` (204), not `Ok()`.
- Exceptions map to status codes in `ExceptionHandlingMiddleware`, not in controllers:
  `NotFoundException` → 404, `ValidationException` → 400, `InvalidOperationException` → 409.

## Tests

`tests/AllPhi.ProjectManager.UnitTests` contains **two patterns**. Pick by what you are testing —
do not copy whichever one you happened to read first:

- **New handler tests that touch a query use the SQLite `:memory:` fixture** — a real
  `ApplicationDbContext` on a real relational provider. Use this for anything involving `Where`,
  `GroupBy`, joins, or projections, so that an expression SQLite cannot translate fails the test
  instead of surviving to runtime.
- **Existing `Mock<DbSet<T>>` tests** (with `TestAsyncQueryProvider` / `TestAsyncEnumerator`) are
  retained for pure handler logic. Leave them alone; do not migrate them, and do not add new ones
  for query-shaped code. A mocked test must stub every `DbSet` the handler touches.

Integration tests (`tests/AllPhi.ProjectManager.IntegrationTests`) run the real API through
`CustomWebApplicationFactory`. They cover routing, DI registration, serialised response shape, and
middleware status-code mapping — not query correctness, which handler tests now own.

## What NOT to do

- Do not add authentication — this is a local training project.
- Do not use Minimal API patterns — all endpoints are controller-based.
- Do not put business logic in controllers or in the DbContext.
- Do not add cloud dependencies — the project must run locally with no external services.
- Do not add `Microsoft.EntityFrameworkCore.InMemory`. It is not a relational provider and does
  not perform SQL translation. The unit test project uses SQLite `:memory:`, which does.
