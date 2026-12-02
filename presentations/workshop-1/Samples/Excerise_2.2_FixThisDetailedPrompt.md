With `ProjectsController.cs` file added in the context.

Prompt:

```
When calling the `GET /api/projects/{id}` endpoint with an invalid GUID, I am encountered with an exception, and here's the stack trace:

  at System.Guid.GuidResult.SetFailure(ParseFailure failureKind)
   at System.Guid.TryParseGuid[TChar](ReadOnlySpan`1 guidString, GuidResult& result)
   at System.Guid.Parse(ReadOnlySpan`1 input)
   at System.Guid.Parse(String input)
   at AllPhi.ProjectManager.Api.Controllers.ProjectsController.<GetProject>d__3.MoveNext() in S:\S\AI-Workshops\workshop-1\src\AllPhi.ProjectManager.Api\Controllers\ProjectsController.cs:line 55
   at Microsoft.AspNetCore.Mvc.Infrastructure.ActionMethodExecutor.TaskOfIActionResultExecutor.<Execute>d__0.MoveNext()
   at System.Runtime.CompilerServices.ValueTaskAwaiter`1.GetResult()
   at Microsoft.AspNetCore.Mvc.Infrastructure.ControllerActionInvoker.<<InvokeActionMethodAsync>g__Logged|12_1>d.MoveNext()
   at Microsoft.AspNetCore.Mvc.Infrastructure.ControllerActionInvoker.<<InvokeNextActionFilterAsync>g__Awaited|10_0>d.MoveNext()

What is causing this exception?
What should I look for?
How can I fix it?

Include your reasoning, and in case you find multiple solutions, state them all so I can choose the one that I want.
```

## Answer

## Root Cause

The exception is thrown on ProjectsController.cs:

```csharp
var projectId = Guid.Parse(id); // throws FormatException on invalid input
```

The `id` parameter is bound as a `string`, so any string (e.g. `"abc"`, `"not-a-guid"`) passes model binding without validation. Then `Guid.Parse()` throws a `FormatException` at runtime.

Compare this to your other endpoints — `UpdateProject` and `DeleteProject` both use the `{id:guid}` route constraint:

```csharp
[HttpPut("{id:guid}")]
[HttpDelete("{id:guid}")]
```

`GetProject` is missing that constraint and uses `string id` instead of `Guid id`.

---

## Solutions

### Option 1 — Route constraint + typed parameter (recommended, consistent with rest of controller)

Change the route template and parameter type to match the other endpoints:

```csharp
[HttpGet("{id:guid}")]
public async Task<IActionResult> GetProject(Guid id, CancellationToken cancellationToken)
{
    var query = new GetProjectByIdQuery(id);
    var result = await _mediator.Send(query, cancellationToken);
    return Ok(result);
}
```

**How it works:** ASP.NET Core's routing engine validates the `{id:guid}` constraint _before_ the action is invoked. An invalid GUID causes a **404 Not Found** (no route match). The manual `Guid.Parse` call is no longer needed.

> Note: If you want a **400 Bad Request** instead of 404 for invalid GUIDs, use Option 2 or 3.

---

### Option 2 — Typed `Guid` parameter without route constraint

```csharp
[HttpGet("{id}")]
public async Task<IActionResult> GetProject(Guid id, CancellationToken cancellationToken)
{
    var query = new GetProjectByIdQuery(id);
    var result = await _mediator.Send(query, cancellationToken);
    return Ok(result);
}
```

**How it works:** ASP.NET Core's model binder handles the `string → Guid` conversion. If it fails, model binding fails and ASP.NET returns **400 Bad Request** automatically (via `[ApiController]`'s automatic model state validation). No `Guid.Parse` needed.

---

### Option 3 — `Guid.TryParse` guard (minimal change)

```csharp
[HttpGet("{id}")]
public async Task<IActionResult> GetProject(string id, CancellationToken cancellationToken)
{
    if (!Guid.TryParse(id, out var projectId))
        return BadRequest(new { error = "Invalid project ID format." });

    var query = new GetProjectByIdQuery(projectId);
    var result = await _mediator.Send(query, cancellationToken);
    return Ok(result);
}
```

**How it works:** Replaces the throwing `Guid.Parse` with `Guid.TryParse`, returning an explicit **400 Bad Request** on failure. Most invasive to maintain since you're keeping the `string` type and doing manual validation.

---

## Summary

| Option                        | Response for bad GUID | Code change needed | Consistency with other endpoints |
| ----------------------------- | --------------------- | ------------------ | -------------------------------- |
| 1 – `{id:guid}` + `Guid id`   | 404 Not Found         | Small              | Yes (matches PUT/DELETE)         |
| 2 – `Guid id` (no constraint) | 400 Bad Request       | Small              | Partial                          |
| 3 – `TryParse` guard          | 400 Bad Request       | Moderate           | No                               |

**Option 1** is the most consistent choice given the rest of the controller already uses `{id:guid}`. **Option 2** is better if you prefer a 400 over a 404 for malformed IDs.
