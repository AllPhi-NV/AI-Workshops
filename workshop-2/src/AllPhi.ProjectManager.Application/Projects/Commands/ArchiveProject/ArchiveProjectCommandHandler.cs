using AllPhi.ProjectManager.Application.Common.Exceptions;
using AllPhi.ProjectManager.Application.Common.Interfaces;
using AllPhi.ProjectManager.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AllPhi.ProjectManager.Application.Projects.Commands.ArchiveProject;

/// <summary>
/// Handles <see cref="ArchiveProjectCommand"/> by loading the project with its tasks
/// and calling <see cref="Project.Archive"/>.
/// </summary>
public class ArchiveProjectCommandHandler : IRequestHandler<ArchiveProjectCommand>
{
    private readonly IApplicationDbContext _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="ArchiveProjectCommandHandler"/> class.
    /// </summary>
    /// <param name="context">The application database context.</param>
    public ArchiveProjectCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Handles the archiving of a project and its open tasks.
    /// </summary>
    /// <param name="request">The archive project command containing the project identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <exception cref="NotFoundException">Thrown when the project does not exist.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the project is already archived.</exception>
    public async Task Handle(ArchiveProjectCommand request, CancellationToken cancellationToken)
    {
        var project = await _context.Projects
            .Include(p => p.Tasks)
            .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Project), request.Id);

        project.Archive();
        await _context.SaveChangesAsync(cancellationToken);
    }
}
