using AllPhi.ProjectManager.Application.Common.Interfaces;
using AllPhi.ProjectManager.Application.Projects.Queries;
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
    /// Handles the retrieval of all non-deleted projects ordered by creation date.
    /// </summary>
    /// <param name="request">The list projects query.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A list of <see cref="ProjectDto"/> representing all projects.</returns>
    public async Task<List<ProjectDto>> Handle(ListProjectsQuery request, CancellationToken cancellationToken)
    {
        var projects = await _context.Projects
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
            }).ToList();
    }
}
