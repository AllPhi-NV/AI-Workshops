using AllPhi.ProjectManager.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AllPhi.ProjectManager.Application.Reports.Queries.GetTasksByStatus;

/// <summary>
/// Handles <see cref="GetTasksByStatusQuery"/> by grouping non-archived task items by status.
/// </summary>
/// <remarks>
/// The archived filter and the grouping both run in SQL — equality and <c>GroupBy</c> on an enum
/// column translate without issue. The enum key is only stringified after materialisation,
/// consistent with the rule that DTOs never carry a typed enum.
/// </remarks>
public class GetTasksByStatusQueryHandler : IRequestHandler<GetTasksByStatusQuery, List<TasksByStatusDto>>
{
    private readonly IApplicationDbContext _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetTasksByStatusQueryHandler"/> class.
    /// </summary>
    /// <param name="context">The application database context.</param>
    public GetTasksByStatusQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Handles the retrieval of task counts grouped by status.
    /// </summary>
    /// <param name="request">The get tasks by status query.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A list of <see cref="TasksByStatusDto"/>, one per status present.</returns>
    public async Task<List<TasksByStatusDto>> Handle(
        GetTasksByStatusQuery request,
        CancellationToken cancellationToken)
    {
        var grouped = await ProjectReportingHelpers.GetTaskReportRows(_context)
            .Where(r => !r.IsArchived)
            .GroupBy(r => r.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        return grouped
            .Select(g => new TasksByStatusDto
            {
                Status = g.Status.ToString(),
                Count = g.Count
            })
            .ToList();
    }
}
