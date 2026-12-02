namespace AllPhi.ProjectManager.Application.Tasks.Commands.BulkUpdateTaskStatus;

/// <summary>Result of a bulk status update operation.</summary>
/// <param name="UpdatedCount">Number of tasks that were successfully updated.</param>
/// <param name="SkippedCount">Number of task IDs that were not found and were skipped.</param>
public record BulkUpdateTaskStatusResult(int UpdatedCount, int SkippedCount);
