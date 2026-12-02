using AllPhi.ProjectManager.Application.Projects.Queries;
using MediatR;

namespace AllPhi.ProjectManager.Application.Projects.Queries.GetProjectById;

/// <summary>
/// Query to retrieve detailed project information by its unique identifier.
/// </summary>
/// <param name="Id">The unique identifier of the project to retrieve.</param>
public record GetProjectByIdQuery(Guid Id) : IRequest<ProjectDetailDto>;
