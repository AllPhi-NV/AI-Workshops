using MediatR;

namespace AllPhi.ProjectManager.Application.Reports.Queries.GetOverdueByProject;

/// <summary>
/// Queries the count of overdue, non-archived task items grouped by project.
/// </summary>
public record GetOverdueByProjectQuery : IRequest<List<OverdueByProjectDto>>;
