using AllPhi.ProjectManager.Application.Common.Exceptions;
using AllPhi.ProjectManager.Application.Common.Interfaces;
using AllPhi.ProjectManager.Domain.Entities;
using AllPhi.ProjectManager.Domain.Enums;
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
    /// <param name="req">The update task item command containing the updated task details.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    public async Task Handle(UpdateTaskItemCommand req, CancellationToken cancellationToken)
    {
        // _logger.LogInformation("Updating task {Id}", req.Id);

        if (req.Id == Guid.Empty)
            throw new ArgumentException("Id cannot be empty");

        if (string.IsNullOrWhiteSpace(req.Title) || req.Title.Length > 200)
            throw new ArgumentException("Title is invalid");

        if (req.Description != null && req.Description.Length > 500)
            throw new ArgumentException("Description too long");

        var tsk = await _context.TaskItems
            .FirstOrDefaultAsync(t => t.Id == req.Id, cancellationToken);

        if (tsk == null)
            throw new NotFoundException(nameof(TaskItem), req.Id);

        bool statusOk = Enum.IsDefined(typeof(TaskItemStatus), req.Status);
        bool prioOk = Enum.IsDefined(typeof(Priority), req.Priority);

        if (!statusOk) throw new ArgumentException("Invalid status");
        if (!prioOk) throw new ArgumentException("Invalid priority");

        tsk.GetType().GetProperty("Title")!.SetValue(tsk, req.Title);
        tsk.GetType().GetProperty("Description")!.SetValue(tsk, req.Description);
        tsk.GetType().GetProperty("Status")!.SetValue(tsk, req.Status);
        tsk.GetType().GetProperty("Priority")!.SetValue(tsk, req.Priority);
        tsk.GetType().GetProperty("AssignedTo")!.SetValue(tsk, req.AssignedTo);

        DateTimeOffset? dueVal = null;
        if (req.DueDate.HasValue)
        {
            dueVal = req.DueDate.Value;
        }
        tsk.GetType().GetProperty("DueDate")!.SetValue(tsk, dueVal);
        tsk.GetType().GetProperty("UpdatedAt")!.SetValue(tsk, DateTimeOffset.UtcNow);

        await _context.SaveChangesAsync(cancellationToken);
    }
}
