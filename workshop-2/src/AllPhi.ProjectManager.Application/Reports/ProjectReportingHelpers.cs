using AllPhi.ProjectManager.Application.Common.Interfaces;
using AllPhi.ProjectManager.Domain.Enums;

namespace AllPhi.ProjectManager.Application.Reports;

/// <summary>
/// A single task row shaped for reporting queries, joining in its parent project's name.
/// Keeps <see cref="Status"/> and <see cref="Priority"/> enum-typed (not stringified) so
/// reporting handlers can filter and group on them in SQL; this is the one internal row shape
/// exempt from the DTO rule that enums are always projected to string.
/// </summary>
public record TaskReportRow
{
    /// <summary>Gets the unique identifier of the task item.</summary>
    public required Guid TaskId { get; init; }

    /// <summary>Gets the identifier of the project the task belongs to.</summary>
    public required Guid ProjectId { get; init; }

    /// <summary>Gets the name of the project the task belongs to.</summary>
    public required string ProjectName { get; init; }

    /// <summary>Gets the status of the task item.</summary>
    public required TaskItemStatus Status { get; init; }

    /// <summary>Gets the priority level of the task item.</summary>
    public required Priority Priority { get; init; }

    /// <summary>Gets the due date of the task item, if any.</summary>
    public DateTimeOffset? DueDate { get; init; }

    /// <summary>Gets the timestamp when the task was completed, if it has been.</summary>
    public DateTimeOffset? CompletedAt { get; init; }

    /// <summary>Gets a value indicating whether the task has been archived.</summary>
    public required bool IsArchived { get; init; }
}

/// <summary>
/// Shared query building block for the reporting endpoints. Joins <c>TaskItems</c> to
/// <c>Projects</c> once so each report query starts from the same row shape instead of
/// re-deriving the join.
/// </summary>
public static class ProjectReportingHelpers
{
    /// <summary>
    /// Returns the base queryable of task rows, joined with their parent project's name, that
    /// every reporting query filters and groups from.
    /// </summary>
    /// <param name="context">The application database context.</param>
    public static IQueryable<TaskReportRow> GetTaskReportRows(IApplicationDbContext context) =>
        from task in context.TaskItems
        join project in context.Projects on task.ProjectId equals project.Id
        select new TaskReportRow
        {
            TaskId = task.Id,
            ProjectId = task.ProjectId,
            ProjectName = project.Name,
            Status = task.Status,
            Priority = task.Priority,
            DueDate = task.DueDate,
            CompletedAt = task.CompletedAt,
            IsArchived = task.IsArchived
        };
}
