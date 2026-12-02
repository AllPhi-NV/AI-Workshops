using AllPhi.ProjectManager.Application.Common.Exceptions;
using AllPhi.ProjectManager.Application.Common.Interfaces;
using AllPhi.ProjectManager.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AllPhi.ProjectManager.Application.Tasks.Queries.GetTaskById;

/// <summary>
/// Handler for the <see cref="GetTaskByIdQuery"/> that retrieves detailed task item information.
/// </summary>
public class GetTaskByIdQueryHandler : IRequestHandler<GetTaskByIdQuery, TaskDetailDto>
{
    private readonly IApplicationDbContext _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetTaskByIdQueryHandler"/> class.
    /// </summary>
    /// <param name="context">The application database context.</param>
    public GetTaskByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Handles the retrieval of detailed task item information including its comments.
    /// </summary>
    /// <param name="request">The get task by id query containing the task identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A <see cref="TaskDetailDto"/> containing the task details and its comments.</returns>
    public async Task<TaskDetailDto> Handle(GetTaskByIdQuery request, CancellationToken cancellationToken)
    {
        var taskItem = await _context.TaskItems
            .Include(t => t.Comments)
            .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(TaskItem), request.Id);

        return new TaskDetailDto
        {
            Id = taskItem.Id,
            Title = taskItem.Title,
            Description = taskItem.Description,
            Status = taskItem.Status.ToString(),
            Priority = taskItem.Priority.ToString(),
            AssignedTo = taskItem.AssignedTo,
            DueDate = taskItem.DueDate,
            CompletedAt = taskItem.CompletedAt,
            CompletionNote = taskItem.CompletionNote,
            CreatedAt = taskItem.CreatedAt,
            UpdatedAt = taskItem.UpdatedAt,
            Comments = taskItem.Comments.Select(c => new CommentDto
            {
                Id = c.Id,
                Author = c.Author,
                Content = c.Content,
                CreatedAt = c.CreatedAt
            }).ToList()
        };
    }
}
