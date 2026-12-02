using MediatR;

namespace AllPhi.ProjectManager.Application.Tasks.Commands.DeleteTaskItem;

/// <summary>
/// Command to delete a task item by marking it as soft-deleted.
/// </summary>
/// <param name="Id">The unique identifier of the task item to delete.</param>
public record DeleteTaskItemCommand(Guid Id) : IRequest;
