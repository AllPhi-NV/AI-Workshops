using AllPhi.ProjectManager.Application.Common.Interfaces;
using AllPhi.ProjectManager.Domain.Entities;
using MediatR;

namespace AllPhi.ProjectManager.Application.Projects.Commands.CreateProject;

/// <summary>
/// Handler for the <see cref="CreateProjectCommand"/> that creates a new project.
/// </summary>
public class CreateProjectCommandHandler : IRequestHandler<CreateProjectCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateProjectCommandHandler"/> class.
    /// </summary>
    /// <param name="context">The application database context.</param>
    public CreateProjectCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Handles the creation of a new project.
    /// </summary>
    /// <param name="request">The create project command containing project details.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The unique identifier of the newly created project.</returns>
    public async Task<Guid> Handle(CreateProjectCommand request, CancellationToken cancellationToken)
    {
        var project = Project.Create(
            request.Name,
            request.Description,
            request.Status,
            request.StartDate);

        _context.Projects.Add(project);
        await _context.SaveChangesAsync(cancellationToken);

        return project.Id;
    }
}
