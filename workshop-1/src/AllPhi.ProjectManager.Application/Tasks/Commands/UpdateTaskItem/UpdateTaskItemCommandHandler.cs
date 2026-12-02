using AllPhi.ProjectManager.Application.Common.Exceptions;
using AllPhi.ProjectManager.Application.Common.Interfaces;
using AllPhi.ProjectManager.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AllPhi.ProjectManager.Application.Tasks.Commands.UpdateTaskItem;

/// <summary>
/// Handler for the <see cref="UpdateTaskItemCommand"/> that updates an existing task item.
/// </summary>
public class UpdateTaskItemCommandHandler : IRequestHandler<UpdateTaskItemCommand>
{
    private readonly IApplicationDbContext _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateTaskItemCommandHandler"/> class.
    /// </summary>
    /// <param name="context">The application database context.</param>
    public UpdateTaskItemCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Handles the update of an existing task item.
    /// </summary>
    /// <param name="request">The update task item command containing the updated task details.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    public async Task Handle(UpdateTaskItemCommand request, CancellationToken cancellationToken)
    {
        var taskItem = await _context.TaskItems
            .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(TaskItem), request.Id);

        taskItem.Update(
            request.Title,
            request.Description,
            request.Status,
            request.Priority,
            request.AssignedTo,
            request.DueDate);

        await _context.SaveChangesAsync(cancellationToken);
    }
}
