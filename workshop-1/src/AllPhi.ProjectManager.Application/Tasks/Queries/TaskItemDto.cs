namespace AllPhi.ProjectManager.Application.Tasks.Queries;

/// <summary>
/// Data transfer object representing a task item.
/// </summary>
public record TaskItemDto
{
    /// <summary>
    /// Gets the unique identifier of the task item.
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// Gets the title of the task item.
    /// </summary>
    public required string Title { get; init; }

    /// <summary>
    /// Gets the description of the task item.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Gets the status of the task item as a string.
    /// </summary>
    public required string Status { get; init; }

    /// <summary>
    /// Gets the priority level of the task item as a string.
    /// </summary>
    public required string Priority { get; init; }

    /// <summary>
    /// Gets the name or identifier of the person assigned to this task.
    /// </summary>
    public string? AssignedTo { get; init; }

    /// <summary>
    /// Gets the due date for the task item.
    /// </summary>
    public DateTimeOffset? DueDate { get; init; }
}
