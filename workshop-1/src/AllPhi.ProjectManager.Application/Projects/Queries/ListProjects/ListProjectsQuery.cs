using AllPhi.ProjectManager.Application.Projects.Queries;
using MediatR;

namespace AllPhi.ProjectManager.Application.Projects.Queries.ListProjects;

/// <summary>
/// Query to retrieve a list of all projects without their task details.
/// </summary>
public record ListProjectsQuery() : IRequest<List<ProjectDto>>;
