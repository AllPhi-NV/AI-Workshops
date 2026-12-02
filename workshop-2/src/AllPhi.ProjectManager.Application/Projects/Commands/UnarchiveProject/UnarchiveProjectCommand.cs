using MediatR;

namespace AllPhi.ProjectManager.Application.Projects.Commands.UnarchiveProject;

/// <summary>Restores an archived project to Active status.</summary>
/// <param name="Id">The ID of the archived project to restore.</param>
public record UnarchiveProjectCommand(Guid Id) : IRequest;
