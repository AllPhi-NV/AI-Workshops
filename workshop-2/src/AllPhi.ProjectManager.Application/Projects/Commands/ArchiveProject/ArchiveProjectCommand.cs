using MediatR;

namespace AllPhi.ProjectManager.Application.Projects.Commands.ArchiveProject;

/// <summary>
/// Archives a project.
/// </summary>
/// <param name="Id">The ID of the project to archive.</param>
public record ArchiveProjectCommand(Guid Id) : IRequest;
