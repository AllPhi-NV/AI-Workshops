using AllPhi.ProjectManager.Domain.Enums;
using MediatR;

namespace AllPhi.ProjectManager.Application.Tasks.Commands.UpdateTaskItem;

/// <summary>
/// Command to update an existing task item.
/// </summary>
/// <param name="Id">The unique identifier of the task item to update.</param>
/// <param name="Title">The new title of the task item.</param>
/// <param name="Description">The new description of the task item.</param>
/// <param name="Status">The new status of the task item.</param>
/// <param name="Priority">The new priority level of the task item.</param>
/// <param name="AssignedTo">The new assignee of the task item.</param>
/// <param name="DueDate">The new due date for the task item.</param>
public record UpdateTaskItemCommand(
    Guid Id,
    string Title,
    string? Description,
    TaskItemStatus Status,
    Priority Priority,
    string? AssignedTo,
    DateTimeOffset? DueDate) : IRequest;
