using MediatR;

namespace AllPhi.ProjectManager.Application.Comments.Commands.AddComment;

/// <summary>
/// Command to add a new comment to a task item.
/// </summary>
/// <param name="TaskItemId">The identifier of the task item to add the comment to.</param>
/// <param name="Author">The name or identifier of the author of the comment.</param>
/// <param name="Content">The content of the comment.</param>
public record AddCommentCommand(
    Guid TaskItemId,
    string Author,
    string Content) : IRequest<Guid>;
