using System.Globalization;
using AllPhi.ProjectManager.Application.Common.Interfaces;
using AllPhi.ProjectManager.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AllPhi.ProjectManager.Application.Reports.Queries.GetThroughputByWeek;

/// <summary>
/// Handles <see cref="GetThroughputByWeekQuery"/> by counting completed task items per ISO week
/// over the trailing 8 ISO weeks, including the current one.
/// </summary>
/// <remarks>
/// SQLite has no ISO-week function, and EF Core cannot translate <see cref="ISOWeek"/> into SQL,
/// so the grouping key can only be computed after materialisation. The archived and status
/// filters run in SQL (equality on non-date columns); the trailing-window comparison on
/// <c>CompletedAt</c> and the ISO week grouping both happen in memory, per the
/// <c>DateTimeOffset</c> rule. The window is the current ISO week plus the 7 preceding ones —
/// eight weeks total — computed as 49 days before the Monday of the current week, not 56.
/// Weeks with no completions are zero-filled so the result always has exactly 8 entries.
/// </remarks>
public class GetThroughputByWeekQueryHandler : IRequestHandler<GetThroughputByWeekQuery, List<ThroughputByWeekDto>>
{
    private const int TrailingWeekCount = 8;

    private readonly IApplicationDbContext _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetThroughputByWeekQueryHandler"/> class.
    /// </summary>
    /// <param name="context">The application database context.</param>
    public GetThroughputByWeekQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Handles the retrieval of weekly completion throughput.
    /// </summary>
    /// <param name="request">The get throughput by week query.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>
    /// Exactly <see cref="TrailingWeekCount"/> <see cref="ThroughputByWeekDto"/> entries, oldest
    /// week first, zero-filled where no tasks completed.
    /// </returns>
    public async Task<List<ThroughputByWeekDto>> Handle(
        GetThroughputByWeekQuery request,
        CancellationToken cancellationToken)
    {
        var nowUtc = DateTimeOffset.UtcNow.UtcDateTime;
        var currentWeekMonday = ISOWeek.ToDateTime(
            ISOWeek.GetYear(nowUtc), ISOWeek.GetWeekOfYear(nowUtc), DayOfWeek.Monday);
        var windowStart = new DateTimeOffset(
            currentWeekMonday.AddDays(-7 * (TrailingWeekCount - 1)), TimeSpan.Zero);

        var doneRows = await ProjectReportingHelpers.GetTaskReportRows(_context)
            .Where(r => !r.IsArchived && r.Status == TaskItemStatus.Done)
            .ToListAsync(cancellationToken);

        var countsByWeek = doneRows
            .Where(r => r.CompletedAt.HasValue && r.CompletedAt.Value >= windowStart)
            .GroupBy(r => ToIsoWeekKey(r.CompletedAt!.Value))
            .ToDictionary(g => g.Key, g => g.Count());

        var result = new List<ThroughputByWeekDto>(TrailingWeekCount);
        for (var weeksAgo = TrailingWeekCount - 1; weeksAgo >= 0; weeksAgo--)
        {
            var weekMonday = currentWeekMonday.AddDays(-7 * weeksAgo);
            var key = (Year: ISOWeek.GetYear(weekMonday), Week: ISOWeek.GetWeekOfYear(weekMonday));
            countsByWeek.TryGetValue(key, out var count);

            result.Add(new ThroughputByWeekDto
            {
                Year = key.Year,
                Week = key.Week,
                Count = count
            });
        }

        return result;
    }

    private static (int Year, int Week) ToIsoWeekKey(DateTimeOffset completedAt)
    {
        var utcDateTime = completedAt.UtcDateTime;
        return (ISOWeek.GetYear(utcDateTime), ISOWeek.GetWeekOfYear(utcDateTime));
    }
}
