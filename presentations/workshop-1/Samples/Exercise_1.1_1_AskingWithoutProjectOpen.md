Status: Project `IS` Open in IDE.  
Prompt:

```
How do I implement a basic CQRS command handler in .NET with MediatR?
```

## Answer

## CQRS Command Handler with MediatR in .NET

### 1. Install the package

```bash
dotnet add package MediatR
```

### 2. Define a Command (the request)

```csharp
// Commands should be immutable records
public record CreateOrderCommand(string CustomerId, List<string> Items) : IRequest<Guid>;
```

### 3. Implement the Handler

```csharp
public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, Guid>
{
    private readonly IOrderRepository _repository;

    public CreateOrderCommandHandler(IOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(CreateOrderCommand command, CancellationToken cancellationToken)
    {
        var order = new Order(command.CustomerId, command.Items);
        await _repository.AddAsync(order, cancellationToken);
        return order.Id;
    }
}
```

### 4. Register MediatR (Program.cs / Startup)

```csharp
// .NET 6+
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));
```

### 5. Dispatch the Command

```csharp
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrdersController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    public async Task<IActionResult> Create(CreateOrderCommand command)
    {
        var orderId = await _mediator.Send(command);
        return Ok(orderId);
    }
}
```

### Key Concepts

| Concept           | Interface                          | Purpose                                      |
| ----------------- | ---------------------------------- | -------------------------------------------- |
| Command           | `IRequest<TResponse>`              | Mutates state, returns a result              |
| Command Handler   | `IRequestHandler<TCmd, TResponse>` | Executes the command                         |
| Query             | `IRequest<TResponse>`              | Reads state, no side effects                 |
| Pipeline Behavior | `IPipelineBehavior<,>`             | Cross-cutting concerns (logging, validation) |

### Optional: Add a Pipeline Behavior for Validation

```csharp
public class ValidationBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
        => _validators = validators;

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        var failures = _validators
            .Select(v => v.Validate(request))
            .SelectMany(r => r.Errors)
            .Where(e => e != null)
            .ToList();

        if (failures.Count != 0)
            throw new ValidationException(failures);

        return await next();
    }
}
```

Register it:

```csharp
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
```

The pattern keeps commands and queries separate, making each handler a single-responsibility unit that's easy to test in isolation.

Similar code found with 2 license types
