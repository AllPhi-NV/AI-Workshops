using AllPhi.ProjectManager.Application.Tasks.Queries;
using MediatR;

namespace AllPhi.ProjectManager.Application.Tasks.Queries.GetTaskById;

/// <summary>
/// Query to retrieve detailed task item information by its unique identifier.
/// </summary>
/// <param name="Id">The unique identifier of the task item to retrieve.</param>
public record GetTaskByIdQuery(Guid Id) : IRequest<TaskDetailDto>;
