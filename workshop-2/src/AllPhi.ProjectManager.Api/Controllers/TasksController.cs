using AllPhi.ProjectManager.Application.Comments.Commands.AddComment;
using AllPhi.ProjectManager.Application.Tasks.Commands.BulkUpdateTaskStatus;
using AllPhi.ProjectManager.Application.Tasks.Commands.CompleteTaskItem;
using AllPhi.ProjectManager.Application.Tasks.Commands.CreateTaskItem;
using AllPhi.ProjectManager.Application.Tasks.Commands.DeleteTaskItem;
using AllPhi.ProjectManager.Application.Tasks.Commands.UpdateTaskItem;
using AllPhi.ProjectManager.Application.Tasks.Queries;
using AllPhi.ProjectManager.Application.Tasks.Queries.GetOverdueTasks;
using AllPhi.ProjectManager.Application.Tasks.Queries.GetTaskById;
using AllPhi.ProjectManager.Application.Tasks.Queries.ListTasksByProject;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AllPhi.ProjectManager.Api.Controllers;

/// <summary>
/// API controller for managing task items.
/// </summary>
[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>
    /// Initializes a new instance of the <see cref="TasksController"/> class.
    /// </summary>
    /// <param name="mediator">The MediatR instance for dispatching commands and queries.</param>
    public TasksController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Retrieves a list of task items, optionally filtered by project.
    /// </summary>
    /// <param name="projectId">Optional project identifier to filter tasks by.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>A list of task items.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(List<TaskItemDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListTasks([FromQuery] Guid? projectId, CancellationToken cancellationToken)
    {
        if (projectId.HasValue)
        {
            var query = new ListTasksByProjectQuery(projectId.Value);
            var result = await _mediator.Send(query, cancellationToken);
            return Ok(result);
        }

        // If no projectId is provided, we could return all tasks across all projects
        // For now, return an empty list if projectId is not specified
        return Ok(new List<TaskItemDto>());
    }

    /// <summary>
    /// Retrieves a specific task item by its identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the task item.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>The task item details.</returns>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(TaskDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTask(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetTaskByIdQuery(id);
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Creates a new task item.
    /// </summary>
    /// <param name="command">The command containing the task item details.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>The identifier of the created task item.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateTask([FromBody] CreateTaskItemCommand command, CancellationToken cancellationToken)
    {
        var id = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetTask), new { id }, id);
    }

    /// <summary>
    /// Updates an existing task item.
    /// </summary>
    /// <param name="id">The unique identifier of the task item to update.</param>
    /// <param name="command">The command containing the updated task item details.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>No content on success.</returns>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateTask(Guid id, [FromBody] UpdateTaskItemCommand command, CancellationToken cancellationToken)
    {
        if (id != command.Id)
        {
            return BadRequest(new { error = "Route ID does not match command ID." });
        }

        await _mediator.Send(command, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Marks a task item as completed.
    /// </summary>
    /// <param name="id">The unique identifier of the task item to complete.</param>
    /// <param name="command">The command containing completion details.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>No content on success.</returns>
    [HttpPost("{id:guid}/complete")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CompleteTask(Guid id, [FromBody] CompleteTaskItemCommand command, CancellationToken cancellationToken)
    {
        if (id != command.Id)
        {
            return BadRequest(new { error = "Route ID does not match command ID." });
        }

        await _mediator.Send(command, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Deletes a task item (soft delete).
    /// </summary>
    /// <param name="id">The unique identifier of the task item to delete.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>No content on success.</returns>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteTask(Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteTaskItemCommand(id);
        await _mediator.Send(command, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Returns all tasks across all projects that are past their due date.
    /// </summary>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>A list of overdue tasks, ordered by due date.</returns>
    [HttpGet("overdue")]
    [ProducesResponseType(typeof(List<OverdueTaskDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetOverdueTasks(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetOverdueTasksQuery(), cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Updates the status of multiple tasks in a single request.
    /// </summary>
    /// <param name="command">The command containing the task IDs and the new status.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>The counts of tasks updated and skipped.</returns>
    [HttpPost("bulk-status")]
    [ProducesResponseType(typeof(BulkUpdateTaskStatusResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> BulkUpdateStatus(
        [FromBody] BulkUpdateTaskStatusCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Adds a comment to a task item.
    /// </summary>
    /// <param name="id">The unique identifier of the task item.</param>
    /// <param name="command">The command containing the comment details.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>The identifier of the created comment.</returns>
    [HttpPost("{id:guid}/comments")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AddComment(Guid id, [FromBody] AddCommentCommand command, CancellationToken cancellationToken)
    {
        if (id != command.TaskItemId)
        {
            return BadRequest(new { error = "Route ID does not match command TaskItemId." });
        }

        var commentId = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetTask), new { id }, commentId);
    }
}
