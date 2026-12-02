using AllPhi.ProjectManager.Application.Common.Exceptions;
using AllPhi.ProjectManager.Application.Common.Interfaces;
using AllPhi.ProjectManager.Application.Projects.Queries;
using AllPhi.ProjectManager.Application.Tasks.Queries;
using AllPhi.ProjectManager.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AllPhi.ProjectManager.Application.Projects.Queries.GetProjectById;

/// <summary>
/// Handler for the <see cref="GetProjectByIdQuery"/> that retrieves detailed project information.
/// </summary>
public class GetProjectByIdQueryHandler : IRequestHandler<GetProjectByIdQuery, ProjectDetailDto>
{
    private readonly IApplicationDbContext _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetProjectByIdQueryHandler"/> class.
    /// </summary>
    /// <param name="context">The application database context.</param>
    public GetProjectByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Handles the retrieval of detailed project information including its tasks.
    /// </summary>
    /// <param name="request">The get project by id query containing the project identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A <see cref="ProjectDetailDto"/> containing the project details and its tasks.</returns>
    public async Task<ProjectDetailDto> Handle(GetProjectByIdQuery request, CancellationToken cancellationToken)
    {
        var project = await _context.Projects
            .Include(p => p.Tasks)
                .ThenInclude(t => t.Comments)
            .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Project), request.Id);

        return new ProjectDetailDto
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            Status = project.Status.ToString(),
            StartDate = project.StartDate,
            CreatedAt = project.CreatedAt,
            Tasks = project.Tasks.Select(t => new TaskItemDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                Status = t.Status.ToString(),
                Priority = t.Priority.ToString(),
                AssignedTo = t.AssignedTo,
                DueDate = t.DueDate
            }).ToList()
        };
    }
}
