using AllPhi.ProjectManager.Domain.Enums;
using MediatR;

namespace AllPhi.ProjectManager.Application.Projects.Commands.UpdateProject;

/// <summary>
/// Command to update an existing project.
/// </summary>
/// <param name="Id">The unique identifier of the project to update.</param>
/// <param name="Name">The new name of the project.</param>
/// <param name="Description">The new description of the project.</param>
/// <param name="Status">The new status of the project.</param>
/// <param name="StartDate">The new start date of the project.</param>
public record UpdateProjectCommand(
    Guid Id,
    string Name,
    string? Description,
    ProjectStatus Status,
    DateTimeOffset? StartDate) : IRequest;
