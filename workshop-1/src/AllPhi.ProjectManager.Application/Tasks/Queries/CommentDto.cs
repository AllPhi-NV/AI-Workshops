namespace AllPhi.ProjectManager.Application.Tasks.Queries;

/// <summary>
/// Data transfer object representing a comment on a task item.
/// </summary>
public record CommentDto
{
    /// <summary>
    /// Gets the unique identifier of the comment.
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// Gets the name or identifier of the author of the comment.
    /// </summary>
    public required string Author { get; init; }

    /// <summary>
    /// Gets the content of the comment.
    /// </summary>
    public required string Content { get; init; }

    /// <summary>
    /// Gets the timestamp when the comment was created.
    /// </summary>
    public required DateTimeOffset CreatedAt { get; init; }
}
