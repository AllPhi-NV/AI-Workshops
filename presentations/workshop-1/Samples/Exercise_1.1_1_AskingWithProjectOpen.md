Status: Project `NOT` Open in IDE.  
Prompt:

```
How do I implement a basic CQRS command handler in .NET with MediatR?
```

## Answer

## CQRS Command Handler with MediatR

**1. Install the package**

```bash
dotnet add package MediatR
```

**2. Define the command** (a record/class that carries the intent)

```csharp
public record CreateProjectCommand(string Name, string Description) : IRequest<Guid>;
```

**3. Implement the handler**

```csharp
public class CreateProjectCommandHandler : IRequestHandler<CreateProjectCommand, Guid>
{
    private readonly IProjectRepository _repository;

    public CreateProjectCommandHandler(IProjectRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(CreateProjectCommand command, CancellationToken cancellationToken)
    {
        var project = new Project(command.Name, command.Description);
        await _repository.AddAsync(project, cancellationToken);
        return project.Id;
    }
}
```

**4. Register MediatR in DI** (`Program.cs`)

```csharp
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateProjectCommand).Assembly));
```

**5. Dispatch the command** (e.g., from a controller or API endpoint)

```csharp
var projectId = await _mediator.Send(new CreateProjectCommand("My Project", "Description"));
```

---

**Key conventions:**

- Commands → `IRequest<TResponse>` (mutate state, return a result or `Unit`)
- Queries → `IRequest<TResponse>` (read-only, never mutate)
- One handler per command — MediatR enforces this by design
- Keep handlers thin; push domain logic into your domain/aggregate classes

Looking at your workspace, the workshop-1 project already has an `Application` layer which is the right place for commands and handlers (`AllPhi.ProjectManager.Application/`).
