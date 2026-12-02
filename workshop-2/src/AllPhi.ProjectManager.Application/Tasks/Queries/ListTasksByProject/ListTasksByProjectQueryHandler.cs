using AllPhi.ProjectManager.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AllPhi.ProjectManager.Application.Tasks.Queries.ListTasksByProject;

/// <summary>
/// Handler for the <see cref="ListTasksByProjectQuery"/> that retrieves all task items for a project.
/// </summary>
public class ListTasksByProjectQueryHandler : IRequestHandler<ListTasksByProjectQuery, List<TaskItemDto>>
{
    private readonly IApplicationDbContext _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="ListTasksByProjectQueryHandler"/> class.
    /// </summary>
    /// <param name="context">The application database context.</param>
    public ListTasksByProjectQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Handles the retrieval of all task items for a specific project, ordered by priority descending then creation date.
    /// </summary>
    /// <param name="request">The list tasks by project query containing the project identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A list of <see cref="TaskItemDto"/> containing the task items for the specified project.</returns>
    public async Task<List<TaskItemDto>> Handle(ListTasksByProjectQuery request, CancellationToken cancellationToken)
    {
        var taskItems = await _context.TaskItems
            .Where(t => t.ProjectId == request.ProjectId)
            .ToListAsync(cancellationToken);

        return taskItems
            .OrderByDescending(t => t.Priority)
            .ThenBy(t => t.CreatedAt)
            .Select(t => new TaskItemDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                Status = t.Status.ToString(),
                Priority = t.Priority.ToString(),
                AssignedTo = t.AssignedTo,
                DueDate = t.DueDate
            })
            .ToList();
    }
}
