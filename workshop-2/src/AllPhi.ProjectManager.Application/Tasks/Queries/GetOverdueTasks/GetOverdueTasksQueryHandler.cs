using AllPhi.ProjectManager.Application.Common.Interfaces;
using AllPhi.ProjectManager.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AllPhi.ProjectManager.Application.Tasks.Queries.GetOverdueTasks;

/// <summary>
/// Queries all active task items with a past due date and an incomplete status.
/// </summary>
/// <remarks>
/// Only the status filter runs in SQL. SQLite's EF Core provider does not support translating
/// <c>&lt;</c>/<c>&gt;</c>/<c>&lt;=</c>/<c>&gt;=</c> comparisons on a <c>DateTimeOffset</c> column
/// — only equality — because stored values may carry different offsets and a naive comparison
/// would not reflect the true point on the UTC timeline. So the due-date filter, the ordering,
/// and the day count are all applied after materialisation. Project names are resolved with a
/// second query rather than an EF query-syntax <c>join</c>, per the fallback in TA §2.5: the
/// single-query join form separately failed to translate for this combination of a nullable
/// date comparison and an enum disjunction. The computed <c>IsOverdue</c> property is
/// deliberately not used here — EF Core cannot translate computed properties to SQL.
/// </remarks>
public class GetOverdueTasksQueryHandler : IRequestHandler<GetOverdueTasksQuery, List<OverdueTaskDto>>
{
    private readonly IApplicationDbContext _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetOverdueTasksQueryHandler"/> class.
    /// </summary>
    /// <param name="context">The application database context.</param>
    public GetOverdueTasksQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Handles the retrieval of all overdue task items, ordered by due date.
    /// </summary>
    /// <param name="request">The get overdue tasks query.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A list of <see cref="OverdueTaskDto"/> ordered by due date, earliest first.</returns>
    public async Task<List<OverdueTaskDto>> Handle(
        GetOverdueTasksQuery request,
        CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;

        var openTasks = await _context.TaskItems
            .Where(t => t.Status == TaskItemStatus.Todo || t.Status == TaskItemStatus.InProgress)
            .ToListAsync(cancellationToken);

        var overdueTasks = openTasks
            .Where(t => t.DueDate.HasValue && t.DueDate.Value < now)
            .ToList();

        var projectIds = overdueTasks.Select(t => t.ProjectId).Distinct().ToList();
        var projectNamesById = await _context.Projects
            .Where(p => projectIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, p => p.Name, cancellationToken);

        return overdueTasks
            .OrderBy(t => t.DueDate)
            .Select(t => new OverdueTaskDto
            {
                Id = t.Id,
                ProjectId = t.ProjectId,
                ProjectName = projectNamesById[t.ProjectId],
                Title = t.Title,
                Status = t.Status.ToString(),
                Priority = t.Priority.ToString(),
                AssignedTo = t.AssignedTo,
                DueDate = t.DueDate!.Value,
                DaysOverdue = (int)(now - t.DueDate!.Value).TotalDays
            })
            .ToList();
    }
}
