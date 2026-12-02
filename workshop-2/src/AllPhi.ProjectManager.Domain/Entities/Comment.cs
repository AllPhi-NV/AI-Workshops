namespace AllPhi.ProjectManager.Domain.Entities;

/// <summary>
/// Represents a comment on a task item.
/// </summary>
public class Comment
{
    /// <summary>
    /// Parameterless constructor for EF Core.
    /// </summary>
    private Comment() { }

    /// <summary>
    /// Gets the unique identifier for the comment.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Gets the identifier of the task item this comment belongs to.
    /// </summary>
    public Guid TaskItemId { get; private set; }

    /// <summary>
    /// Gets the name or identifier of the author of the comment.
    /// </summary>
    public string Author { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the content of the comment.
    /// </summary>
    public string Content { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the timestamp when the comment was created.
    /// </summary>
    public DateTimeOffset CreatedAt { get; private set; }

    /// <summary>
    /// Creates a new comment instance.
    /// </summary>
    /// <param name="taskItemId">The identifier of the task item this comment belongs to.</param>
    /// <param name="author">The name or identifier of the author of the comment.</param>
    /// <param name="content">The content of the comment.</param>
    /// <returns>A new comment instance.</returns>
    public static Comment Create(
        Guid taskItemId,
        string author,
        string content)
    {
        return new Comment
        {
            Id = Guid.NewGuid(),
            TaskItemId = taskItemId,
            Author = author,
            Content = content,
            CreatedAt = DateTimeOffset.UtcNow
        };
    }
}
