using MediatR;

namespace AllPhi.ProjectManager.Application.Projects.Commands.DeleteProject;

/// <summary>
/// Command to soft-delete a project.
/// </summary>
/// <param name="Id">The unique identifier of the project to delete.</param>
public record DeleteProjectCommand(Guid Id) : IRequest;
