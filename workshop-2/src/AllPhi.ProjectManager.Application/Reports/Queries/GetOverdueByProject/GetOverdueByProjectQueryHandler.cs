using AllPhi.ProjectManager.Application.Common.Interfaces;
using AllPhi.ProjectManager.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AllPhi.ProjectManager.Application.Reports.Queries.GetOverdueByProject;

/// <summary>
/// Handles <see cref="GetOverdueByProjectQuery"/> by grouping overdue, non-archived task items
/// by project.
/// </summary>
/// <remarks>
/// The archived and status filters run in SQL — both are equality checks on non-date columns.
/// The due-date comparison against "now" cannot translate on a <c>DateTimeOffset</c> column, so
/// the candidate rows are materialised first and the overdue filter and the grouping both happen
/// in memory, per the same rule <see cref="AllPhi.ProjectManager.Application.Tasks.Queries.GetOverdueTasks.GetOverdueTasksQueryHandler"/>
/// follows.
/// </remarks>
public class GetOverdueByProjectQueryHandler : IRequestHandler<GetOverdueByProjectQuery, List<OverdueByProjectDto>>
{
    private readonly IApplicationDbContext _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetOverdueByProjectQueryHandler"/> class.
    /// </summary>
    /// <param name="context">The application database context.</param>
    public GetOverdueByProjectQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Handles the retrieval of overdue task counts grouped by project.
    /// </summary>
    /// <param name="request">The get overdue by project query.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A list of <see cref="OverdueByProjectDto"/>, one per project with overdue tasks.</returns>
    public async Task<List<OverdueByProjectDto>> Handle(
        GetOverdueByProjectQuery request,
        CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;

        var openRows = await ProjectReportingHelpers.GetTaskReportRows(_context)
            .Where(r => !r.IsArchived && (r.Status == TaskItemStatus.Todo || r.Status == TaskItemStatus.InProgress))
            .ToListAsync(cancellationToken);

        return openRows
            .Where(r => r.DueDate.HasValue && r.DueDate.Value < now)
            .GroupBy(r => new { r.ProjectId, r.ProjectName })
            .Select(g => new OverdueByProjectDto
            {
                ProjectId = g.Key.ProjectId,
                ProjectName = g.Key.ProjectName,
                Count = g.Count()
            })
            .ToList();
    }
}
