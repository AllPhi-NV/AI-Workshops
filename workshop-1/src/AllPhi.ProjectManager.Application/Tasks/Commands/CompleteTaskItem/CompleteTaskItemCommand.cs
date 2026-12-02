using MediatR;

namespace AllPhi.ProjectManager.Application.Tasks.Commands.CompleteTaskItem;

/// <summary>
/// Command to mark a task item as completed.
/// </summary>
/// <param name="Id">The unique identifier of the task item to complete.</param>
/// <param name="CompletionNote">An optional note describing the completion of the task.</param>
public record CompleteTaskItemCommand(
    Guid Id,
    string? CompletionNote) : IRequest;
