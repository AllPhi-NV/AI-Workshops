No manually added context.

Prompt:

```
Fix this:

   at System.Guid.GuidResult.SetFailure(ParseFailure failureKind)
   at System.Guid.TryParseGuid[TChar](ReadOnlySpan`1 guidString, GuidResult& result)
   at System.Guid.Parse(ReadOnlySpan`1 input)
   at System.Guid.Parse(String input)
   at AllPhi.ProjectManager.Api.Controllers.ProjectsController.<GetProject>d__3.MoveNext() in S:\S\AI-Workshops\workshop-1\src\AllPhi.ProjectManager.Api\Controllers\ProjectsController.cs:line 55
   at Microsoft.AspNetCore.Mvc.Infrastructure.ActionMethodExecutor.TaskOfIActionResultExecutor.<Execute>d__0.MoveNext()
   at System.Runtime.CompilerServices.ValueTaskAwaiter`1.GetResult()
   at Microsoft.AspNetCore.Mvc.Infrastructure.ControllerActionInvoker.<<InvokeActionMethodAsync>g__Logged|12_1>d.MoveNext()
   at Microsoft.AspNetCore.Mvc.Infrastructure.ControllerActionInvoker.<<InvokeNextActionFilterAsync>g__Awaited|10_0>d.MoveNext()

```

## Answer

Read [](file:///s%3A/S/AI-Workshops/workshop-1/src/AllPhi.ProjectManager.Api/Controllers/ProjectsController.cs#45-45), lines 45 to 70

The issue is on line 55: `Guid.Parse(id)` throws an exception when `id` is not a valid GUID. The route parameter should use the `[FromRoute]` binding with a `Guid` type directly, which lets the model binder validate it before the action runs.

The fix is to change the parameter type from `string id` to `Guid id`, which lets ASP.NET Core's model binder handle parsing and return a 400 automatically for invalid values, or validate it manually and return a proper error response.

Here's what the fix should look like:

```csharp
[HttpGet("{id:guid}")]
[ProducesResponseType(typeof(ProjectDetailDto), StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
public async Task<IActionResult> GetProject(Guid id, CancellationToken cancellationToken)
{
    var query = new GetProjectByIdQuery(id);
    var result = await _mediator.Send(query, cancellationToken);
    return Ok(result);
}
```

Two changes:

1. **Route constraint `{id:guid}`** — rejects non-GUID values with a 404 at the routing level before hitting your controller.
2. **Parameter type `Guid id`** — model binder parses it directly; no manual `Guid.Parse()` needed.

This is in ProjectsController.cs. You're in Ask mode so I can't apply the change — switch to Edit/Agent mode to have me make the edit.
