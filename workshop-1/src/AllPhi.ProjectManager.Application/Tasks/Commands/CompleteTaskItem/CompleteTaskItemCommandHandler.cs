using AllPhi.ProjectManager.Application.Common.Exceptions;
using AllPhi.ProjectManager.Application.Common.Interfaces;
using AllPhi.ProjectManager.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AllPhi.ProjectManager.Application.Tasks.Commands.CompleteTaskItem;

/// <summary>
/// Handler for the <see cref="CompleteTaskItemCommand"/> that marks a task item as completed.
/// </summary>
public class CompleteTaskItemCommandHandler : IRequestHandler<CompleteTaskItemCommand>
{
    private readonly IApplicationDbContext _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="CompleteTaskItemCommandHandler"/> class.
    /// </summary>
    /// <param name="context">The application database context.</param>
    public CompleteTaskItemCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Handles the completion of a task item.
    /// </summary>
    /// <param name="request">The complete task item command containing the task identifier and optional completion note.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    public async Task Handle(CompleteTaskItemCommand request, CancellationToken cancellationToken)
    {
        var taskItem = await _context.TaskItems
            .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(TaskItem), request.Id);

        taskItem.Complete(request.CompletionNote);

        await _context.SaveChangesAsync(cancellationToken);
    }
}
