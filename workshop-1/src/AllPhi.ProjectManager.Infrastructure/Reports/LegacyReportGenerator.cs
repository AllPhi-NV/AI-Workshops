using System.Text;
using AllPhi.ProjectManager.Domain.Entities;
using AllPhi.ProjectManager.Infrastructure.Persistence;

namespace AllPhi.ProjectManager.Infrastructure.Reports;

public class LegacyReportGenerator
{
    private readonly ApplicationDbContext _ctx;

    public LegacyReportGenerator(ApplicationDbContext context)
    {
        _ctx = context;
    }

    public string GenerateTaskSummaryReport(Guid projectId)
    {
        var data = _ctx.TaskItems
            .Where(t => t.ProjectId == projectId)
            .OrderBy(t => t.Priority)
            .ThenBy(t => t.CreatedAt)
            .ToList();

        if (!data.Any()) return "(no tasks)";

        var g = data.GroupBy(t => t.Status)
                    .OrderBy(x => (int)x.Key)
                    .ToDictionary(x => x.Key.ToString(), x => x.ToList());

        var sb = new StringBuilder();
        var tbl = $"TASK REPORT — {projectId.ToString("N").ToUpper()[..8]}";
        sb.AppendLine(tbl);
        sb.AppendLine(new string('-', tbl.Length));

        int idx = 0;
        foreach (var kvp in g)
        {
            sb.AppendLine($"[{kvp.Key.ToUpper()}]");
            foreach (var t in kvp.Value)
            {
                var age = (int)(DateTimeOffset.UtcNow - t.CreatedAt).TotalDays;
                var due = t.DueDate.HasValue
                    ? $"due {(t.DueDate.Value - DateTimeOffset.UtcNow).TotalDays:F0}d"
                    : "no deadline";
                sb.AppendLine($"  {++idx,3}. [{t.Priority.ToString()[0]}] {t.Title,-40} ({due}, {age}d old)");
            }
            sb.AppendLine();
        }

        return sb.ToString();
    }
}
