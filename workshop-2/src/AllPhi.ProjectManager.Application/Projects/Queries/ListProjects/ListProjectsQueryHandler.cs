using AllPhi.ProjectManager.Application.Common.Interfaces;
using AllPhi.ProjectManager.Application.Projects.Queries;
using AllPhi.ProjectManager.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AllPhi.ProjectManager.Application.Projects.Queries.ListProjects;

/// <summary>
/// Handler for the <see cref="ListProjectsQuery"/> that retrieves all projects.
/// </summary>
public class ListProjectsQueryHandler : IRequestHandler<ListProjectsQuery, List<ProjectDto>>
{
    private readonly IApplicationDbContext _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="ListProjectsQueryHandler"/> class.
    /// </summary>
    /// <param name="context">The application database context.</param>
    public ListProjectsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Handles the retrieval of all non-deleted, non-archived projects ordered by creation date.
    /// </summary>
    /// <param name="request">The list projects query.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A list of <see cref="ProjectDto"/> representing all projects.</returns>
    /// <remarks>
    /// The archived filter runs in SQL, but the ordering is applied after materialisation:
    /// SQLite's EF Core provider refuses to translate <c>ORDER BY</c> on a <c>DateTimeOffset</c>
    /// column, since a naive text sort would not respect the point on the UTC timeline when
    /// offsets differ.
    /// </remarks>
    public async Task<List<ProjectDto>> Handle(ListProjectsQuery request, CancellationToken cancellationToken)
    {
        var projects = await _context.Projects
            .Where(p => p.Status != ProjectStatus.Archived)
            .ToListAsync(cancellationToken);

        return projects
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new ProjectDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Status = p.Status.ToString(),
                StartDate = p.StartDate,
                CreatedAt = p.CreatedAt
            })
            .ToList();
    }
}
