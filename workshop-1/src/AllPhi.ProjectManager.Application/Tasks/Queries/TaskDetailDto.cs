namespace AllPhi.ProjectManager.Application.Tasks.Queries;

/// <summary>
/// Data transfer object representing detailed task item information including comments.
/// </summary>
public record TaskDetailDto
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

    /// <summary>
    /// Gets the timestamp when the task item was completed.
    /// </summary>
    public DateTimeOffset? CompletedAt { get; init; }

    /// <summary>
    /// Gets the completion note added when the task was marked as done.
    /// </summary>
    public string? CompletionNote { get; init; }

    /// <summary>
    /// Gets the timestamp when the task item was created.
    /// </summary>
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// Gets the timestamp when the task item was last updated.
    /// </summary>
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// Gets the collection of comments associated with this task item.
    /// </summary>
    public required List<CommentDto> Comments { get; init; }
}
