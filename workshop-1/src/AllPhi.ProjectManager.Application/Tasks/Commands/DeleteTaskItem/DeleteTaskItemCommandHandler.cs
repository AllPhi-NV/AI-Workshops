using AllPhi.ProjectManager.Application.Common.Exceptions;
using AllPhi.ProjectManager.Application.Common.Interfaces;
using AllPhi.ProjectManager.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AllPhi.ProjectManager.Application.Tasks.Commands.DeleteTaskItem;

/// <summary>
/// Handler for the <see cref="DeleteTaskItemCommand"/> that soft-deletes a task item.
/// </summary>
public class DeleteTaskItemCommandHandler : IRequestHandler<DeleteTaskItemCommand>
{
    private readonly IApplicationDbContext _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="DeleteTaskItemCommandHandler"/> class.
    /// </summary>
    /// <param name="context">The application database context.</param>
    public DeleteTaskItemCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Handles the soft-deletion of a task item.
    /// </summary>
    /// <param name="request">The delete task item command containing the task identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    public async Task Handle(DeleteTaskItemCommand request, CancellationToken cancellationToken)
    {
        var taskItem = await _context.TaskItems
            .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(TaskItem), request.Id);

        taskItem.Delete();

        await _context.SaveChangesAsync(cancellationToken);
    }
}
