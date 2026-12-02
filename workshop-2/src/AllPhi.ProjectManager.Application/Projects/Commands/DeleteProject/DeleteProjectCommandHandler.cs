using AllPhi.ProjectManager.Application.Common.Exceptions;
using AllPhi.ProjectManager.Application.Common.Interfaces;
using AllPhi.ProjectManager.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AllPhi.ProjectManager.Application.Projects.Commands.DeleteProject;

/// <summary>
/// Handler for the <see cref="DeleteProjectCommand"/> that soft-deletes a project.
/// </summary>
public class DeleteProjectCommandHandler : IRequestHandler<DeleteProjectCommand>
{
    private readonly IApplicationDbContext _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="DeleteProjectCommandHandler"/> class.
    /// </summary>
    /// <param name="context">The application database context.</param>
    public DeleteProjectCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Handles the soft-deletion of a project.
    /// </summary>
    /// <param name="request">The delete project command containing the project identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    public async Task Handle(DeleteProjectCommand request, CancellationToken cancellationToken)
    {
        var project = await _context.Projects
            .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Project), request.Id);

        project.Delete();

        await _context.SaveChangesAsync(cancellationToken);
    }
}
