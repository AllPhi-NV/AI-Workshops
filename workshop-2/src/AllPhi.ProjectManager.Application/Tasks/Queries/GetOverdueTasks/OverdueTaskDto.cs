namespace AllPhi.ProjectManager.Application.Tasks.Queries.GetOverdueTasks;

/// <summary>A task item that has passed its due date without being completed.</summary>
public record OverdueTaskDto
{
    /// <summary>Gets the unique identifier of the task item.</summary>
    public required Guid Id { get; init; }

    /// <summary>Gets the identifier of the project the task belongs to.</summary>
    public required Guid ProjectId { get; init; }

    /// <summary>Gets the name of the project the task belongs to.</summary>
    public required string ProjectName { get; init; }

    /// <summary>Gets the title of the task item.</summary>
    public required string Title { get; init; }

    /// <summary>Gets the status of the task item as a string.</summary>
    public required string Status { get; init; }

    /// <summary>Gets the priority level of the task item as a string.</summary>
    public required string Priority { get; init; }

    /// <summary>Gets the name or identifier of the person assigned to this task.</summary>
    public string? AssignedTo { get; init; }

    /// <summary>Gets the due date that has passed.</summary>
    public required DateTimeOffset DueDate { get; init; }

    /// <summary>Gets the whole number of days by which the task is overdue.</summary>
    public required int DaysOverdue { get; init; }
}
