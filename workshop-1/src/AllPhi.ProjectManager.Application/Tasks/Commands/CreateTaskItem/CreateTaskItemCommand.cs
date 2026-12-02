using AllPhi.ProjectManager.Domain.Enums;
using MediatR;

namespace AllPhi.ProjectManager.Application.Tasks.Commands.CreateTaskItem;

/// <summary>
/// Command to create a new task item within a project.
/// </summary>
/// <param name="ProjectId">The unique identifier of the project this task belongs to.</param>
/// <param name="Title">The title of the task item.</param>
/// <param name="Description">The description of the task item.</param>
/// <param name="Status">The initial status of the task item.</param>
/// <param name="Priority">The priority level of the task item.</param>
/// <param name="AssignedTo">The name or identifier of the person assigned to this task.</param>
/// <param name="DueDate">The due date for the task item.</param>
public record CreateTaskItemCommand(
    Guid ProjectId,
    string Title,
    string? Description,
    TaskItemStatus Status,
    Priority Priority,
    string? AssignedTo,
    DateTimeOffset? DueDate) : IRequest<Guid>;
