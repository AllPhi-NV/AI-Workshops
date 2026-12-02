using AllPhi.ProjectManager.Domain.Enums;
using MediatR;

namespace AllPhi.ProjectManager.Application.Projects.Commands.CreateProject;

/// <summary>
/// Command to create a new project.
/// </summary>
/// <param name="Name">The name of the project.</param>
/// <param name="Description">The description of the project.</param>
/// <param name="Status">The initial status of the project.</param>
/// <param name="StartDate">The start date of the project.</param>
public record CreateProjectCommand(
    string Name,
    string? Description,
    ProjectStatus Status,
    DateTimeOffset? StartDate) : IRequest<Guid>;
