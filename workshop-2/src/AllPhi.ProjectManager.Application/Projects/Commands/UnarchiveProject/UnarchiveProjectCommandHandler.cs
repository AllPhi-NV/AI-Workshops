using AllPhi.ProjectManager.Application.Common.Exceptions;
using AllPhi.ProjectManager.Application.Common.Interfaces;
using AllPhi.ProjectManager.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AllPhi.ProjectManager.Application.Projects.Commands.UnarchiveProject;

/// <summary>
/// Handles <see cref="UnarchiveProjectCommand"/> by restoring an archived project to
/// <see cref="AllPhi.ProjectManager.Domain.Enums.ProjectStatus.Active"/>.
/// </summary>
public class UnarchiveProjectCommandHandler : IRequestHandler<UnarchiveProjectCommand>
{
    private readonly IApplicationDbContext _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="UnarchiveProjectCommandHandler"/> class.
    /// </summary>
    /// <param name="context">The application database context.</param>
    public UnarchiveProjectCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Handles the restoration of an archived project.
    /// </summary>
    /// <param name="request">The unarchive project command containing the project identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <exception cref="NotFoundException">Thrown when the project does not exist.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the project is not archived.</exception>
    public async Task Handle(UnarchiveProjectCommand request, CancellationToken cancellationToken)
    {
        var project = await _context.Projects
            .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Project), request.Id);

        project.Unarchive();
        await _context.SaveChangesAsync(cancellationToken);
    }
}
