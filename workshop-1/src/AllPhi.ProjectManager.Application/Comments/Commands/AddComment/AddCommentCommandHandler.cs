using AllPhi.ProjectManager.Application.Common.Exceptions;
using AllPhi.ProjectManager.Application.Common.Interfaces;
using AllPhi.ProjectManager.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AllPhi.ProjectManager.Application.Comments.Commands.AddComment;

/// <summary>
/// Handler for the <see cref="AddCommentCommand"/> that adds a new comment to a task item.
/// </summary>
public class AddCommentCommandHandler : IRequestHandler<AddCommentCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="AddCommentCommandHandler"/> class.
    /// </summary>
    /// <param name="context">The application database context.</param>
    public AddCommentCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Handles the addition of a new comment to a task item.
    /// </summary>
    /// <param name="request">The add comment command containing comment details.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The unique identifier of the newly created comment.</returns>
    public async Task<Guid> Handle(AddCommentCommand request, CancellationToken cancellationToken)
    {
        // Verify that the task item exists
        var taskItem = await _context.TaskItems
            .FirstOrDefaultAsync(t => t.Id == request.TaskItemId, cancellationToken)
            ?? throw new NotFoundException(nameof(TaskItem), request.TaskItemId);

        // Create the comment using the domain factory method
        var comment = Comment.Create(
            request.TaskItemId,
            request.Author,
            request.Content);

        // Add the comment to the context
        _context.Comments.Add(comment);
        await _context.SaveChangesAsync(cancellationToken);

        return comment.Id;
    }
}
