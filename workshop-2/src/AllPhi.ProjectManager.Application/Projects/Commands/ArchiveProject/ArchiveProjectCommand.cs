using MediatR;

namespace AllPhi.ProjectManager.Application.Projects.Commands.ArchiveProject;

/// <summary>
/// Archives a project and all of its open tasks.
/// This action is reversible via <see cref="AllPhi.ProjectManager.Application.Projects.Commands.UnarchiveProject.UnarchiveProjectCommand"/>.
/// </summary>
/// <param name="Id">The ID of the project to archive.</param>
public record ArchiveProjectCommand(Guid Id) : IRequest;
