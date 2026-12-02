using AllPhi.ProjectManager.Application.Common.Exceptions;
using AllPhi.ProjectManager.Application.Common.Interfaces;
using AllPhi.ProjectManager.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AllPhi.ProjectManager.Application.Projects.Commands.UpdateProject;

/// <summary>
/// Handler for the <see cref="UpdateProjectCommand"/> that updates an existing project.
/// </summary>
public class UpdateProjectCommandHandler : IRequestHandler<UpdateProjectCommand>
{
    private readonly IApplicationDbContext _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateProjectCommandHandler"/> class.
    /// </summary>
    /// <param name="context">The application database context.</param>
    public UpdateProjectCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Handles the update of an existing project.
    /// </summary>
    /// <param name="request">The update project command containing updated project details.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    public async Task Handle(UpdateProjectCommand request, CancellationToken cancellationToken)
    {
        var project = await _context.Projects
            .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Project), request.Id);

        project.Update(
            request.Name,
            request.Description,
            request.Status,
            request.StartDate);

        await _context.SaveChangesAsync(cancellationToken);
    }
}
