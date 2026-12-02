using System.Text;
using AllPhi.ProjectManager.Domain.Entities;
using AllPhi.ProjectManager.Infrastructure.Persistence;

namespace AllPhi.ProjectManager.Infrastructure.Reports;

/// <summary>
/// Legacy report generator for creating text-based task summary reports.
/// </summary>
/// <remarks>
/// This class generates a formatted text report of all tasks for a given project,
/// grouped by status and sorted by priority. The report includes task metadata
/// such as age, due date, and priority level.
/// </remarks>
public class LegacyReportGenerator
{
    private readonly ApplicationDbContext _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="LegacyReportGenerator"/> class.
    /// </summary>
    /// <param name="context">The database context for accessing task data.</param>
    public LegacyReportGenerator(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Generates a text-based task summary report for the specified project.
    /// </summary>
    /// <param name="projectId">The unique identifier of the project.</param>
    /// <returns>
    /// A formatted string containing the task report, grouped by status with task details.
    /// Returns "(no tasks)" if the project has no tasks.
    /// </returns>
    public string GenerateTaskSummaryReport(Guid projectId)
    {
        // Retrieve all tasks for the project, ordered by priority and creation date
        var tasks = _context.TaskItems
            .Where(t => t.ProjectId == projectId)
            .OrderBy(t => t.Priority)
            .ThenBy(t => t.CreatedAt)
            .ToList();

        if (!tasks.Any()) 
            return "(no tasks)";

        // Group tasks by status, maintaining enum order
        var tasksByStatus = tasks
            .GroupBy(t => t.Status)
            .OrderBy(group => (int)group.Key)
            .ToDictionary(group => group.Key.ToString(), group => group.ToList());

        // Build the report header
        var report = new StringBuilder();
        var headerText = $"TASK REPORT — {projectId.ToString("N").ToUpper()[..8]}";
        report.AppendLine(headerText);
        report.AppendLine(new string('-', headerText.Length));

        // Generate report sections for each status group
        int taskNumber = 0;
        foreach (var statusGroup in tasksByStatus)
        {
            report.AppendLine($"[{statusGroup.Key.ToUpper()}]");
            
            foreach (var task in statusGroup.Value)
            {
                var ageInDays = (int)(DateTimeOffset.UtcNow - task.CreatedAt).TotalDays;
                var dueInfo = task.DueDate.HasValue
                    ? $"due {(task.DueDate.Value - DateTimeOffset.UtcNow).TotalDays:F0}d"
                    : "no deadline";
                var priorityPrefix = task.Priority.ToString()[0]; // First letter: L, M, H, C
                
                report.AppendLine(
                    $"  {++taskNumber,3}. [{priorityPrefix}] {task.Title,-40} ({dueInfo}, {ageInDays}d old)");
            }
            
            report.AppendLine();
        }

        return report.ToString();
    }
}
