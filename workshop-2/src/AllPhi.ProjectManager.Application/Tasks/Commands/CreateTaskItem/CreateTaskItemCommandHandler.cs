using AllPhi.ProjectManager.Application.Common.Exceptions;
using AllPhi.ProjectManager.Application.Common.Interfaces;
using AllPhi.ProjectManager.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AllPhi.ProjectManager.Application.Tasks.Commands.CreateTaskItem;

/// <summary>
/// Handler for the <see cref="CreateTaskItemCommand"/> that creates a new task item.
/// </summary>
public class CreateTaskItemCommandHandler : IRequestHandler<CreateTaskItemCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateTaskItemCommandHandler"/> class.
    /// </summary>
    /// <param name="context">The application database context.</param>
    public CreateTaskItemCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Handles the creation of a new task item.
    /// </summary>
    /// <param name="request">The create task item command containing task details.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The unique identifier of the newly created task item.</returns>
    public async Task<Guid> Handle(CreateTaskItemCommand request, CancellationToken cancellationToken)
    {
        // Verify that the project exists
        var project = await _context.Projects
            .FirstOrDefaultAsync(p => p.Id == request.ProjectId, cancellationToken)
            ?? throw new NotFoundException(nameof(Project), request.ProjectId);

        var taskItem = TaskItem.Create(
            request.ProjectId,
            request.Title,
            request.Description,
            request.Status,
            request.Priority,
            request.AssignedTo,
            request.DueDate);

        _context.TaskItems.Add(taskItem);
        await _context.SaveChangesAsync(cancellationToken);

        return taskItem.Id;
    }
}
