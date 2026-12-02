using AllPhi.ProjectManager.Domain.Enums;
using MediatR;

namespace AllPhi.ProjectManager.Application.Projects.Commands.CreateProject;

public record CreateProjectCommand(
    string Name,
    string? Description,
    ProjectStatus Status,
    DateTimeOffset? StartDate) : IRequest<Guid>;
