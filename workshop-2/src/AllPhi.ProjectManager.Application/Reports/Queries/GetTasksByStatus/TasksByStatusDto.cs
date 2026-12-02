namespace AllPhi.ProjectManager.Application.Reports.Queries.GetTasksByStatus;

/// <summary>The number of non-archived task items in a given status.</summary>
public record TasksByStatusDto
{
    /// <summary>Gets the task status as a string.</summary>
    public required string Status { get; init; }

    /// <summary>Gets the number of task items with this status.</summary>
    public required int Count { get; init; }
}
