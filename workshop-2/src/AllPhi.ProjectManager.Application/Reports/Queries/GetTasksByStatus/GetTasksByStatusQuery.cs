using MediatR;

namespace AllPhi.ProjectManager.Application.Reports.Queries.GetTasksByStatus;

/// <summary>
/// Queries the count of non-archived task items grouped by status.
/// </summary>
public record GetTasksByStatusQuery : IRequest<List<TasksByStatusDto>>;
