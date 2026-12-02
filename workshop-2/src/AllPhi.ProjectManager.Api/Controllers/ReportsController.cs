using AllPhi.ProjectManager.Application.Reports.Queries.GetOverdueByProject;
using AllPhi.ProjectManager.Application.Reports.Queries.GetTasksByStatus;
using AllPhi.ProjectManager.Application.Reports.Queries.GetThroughputByWeek;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AllPhi.ProjectManager.Api.Controllers;

/// <summary>
/// API controller exposing aggregate reporting endpoints across projects and tasks.
/// </summary>
[ApiController]
[Route("api/reports")]
public class ReportsController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>
    /// Initializes a new instance of the <see cref="ReportsController"/> class.
    /// </summary>
    /// <param name="mediator">The MediatR instance for dispatching queries.</param>
    public ReportsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Returns the count of non-archived task items grouped by status.
    /// </summary>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>A list of task counts, one per status present.</returns>
    [HttpGet("tasks-by-status")]
    [ProducesResponseType(typeof(List<TasksByStatusDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTasksByStatus(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetTasksByStatusQuery(), cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Returns the count of overdue, non-archived task items grouped by project.
    /// </summary>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>A list of overdue task counts, one per project with overdue tasks.</returns>
    [HttpGet("overdue-by-project")]
    [ProducesResponseType(typeof(List<OverdueByProjectDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetOverdueByProject(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetOverdueByProjectQuery(), cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Returns the count of tasks completed per ISO week over the trailing 8 ISO weeks,
    /// including the current week.
    /// </summary>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>Exactly 8 weekly throughput entries, oldest week first, zero-filled where empty.</returns>
    [HttpGet("throughput-by-week")]
    [ProducesResponseType(typeof(List<ThroughputByWeekDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetThroughputByWeek(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetThroughputByWeekQuery(), cancellationToken);
        return Ok(result);
    }
}
