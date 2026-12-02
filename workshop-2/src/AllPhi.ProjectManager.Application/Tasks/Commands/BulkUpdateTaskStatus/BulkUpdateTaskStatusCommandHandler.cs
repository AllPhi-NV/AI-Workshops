using AllPhi.ProjectManager.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AllPhi.ProjectManager.Application.Tasks.Commands.BulkUpdateTaskStatus;

/// <summary>
/// Loads all matched task items in a single query and applies the status update.
/// Task IDs not found in the database are counted as skipped and do not cause a failure.
/// See ADR arch-005 for the rationale.
/// </summary>
public class BulkUpdateTaskStatusCommandHandler
    : IRequestHandler<BulkUpdateTaskStatusCommand, BulkUpdateTaskStatusResult>
{
    private readonly IApplicationDbContext _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="BulkUpdateTaskStatusCommandHandler"/> class.
    /// </summary>
    /// <param name="context">The application database context.</param>
    public BulkUpdateTaskStatusCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Handles the bulk update of task item statuses.
    /// </summary>
    /// <param name="request">The bulk update command containing task IDs and the new status.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The count of tasks updated and the count of task IDs skipped.</returns>
    public async Task<BulkUpdateTaskStatusResult> Handle(
        BulkUpdateTaskStatusCommand request,
        CancellationToken cancellationToken)
    {
        var tasks = await _context.TaskItems
            .Where(t => request.TaskIds.Contains(t.Id))
            .ToListAsync(cancellationToken);

        foreach (var task in tasks)
        {
            task.Update(
                task.Title,
                task.Description,
                request.NewStatus,
                task.Priority,
                task.AssignedTo,
                task.DueDate);
        }

        await _context.SaveChangesAsync(cancellationToken);

        int skipped = request.TaskIds.Count - tasks.Count;
        return new BulkUpdateTaskStatusResult(tasks.Count, skipped);
    }
}
