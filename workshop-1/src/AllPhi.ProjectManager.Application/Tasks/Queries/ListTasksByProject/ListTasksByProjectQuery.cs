using AllPhi.ProjectManager.Application.Tasks.Queries;
using MediatR;

namespace AllPhi.ProjectManager.Application.Tasks.Queries.ListTasksByProject;

/// <summary>
/// Query to retrieve all task items for a specific project.
/// </summary>
/// <param name="ProjectId">The unique identifier of the project to retrieve tasks for.</param>
public record ListTasksByProjectQuery(Guid ProjectId) : IRequest<List<TaskItemDto>>;
