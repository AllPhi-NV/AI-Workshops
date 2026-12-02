using AllPhi.ProjectManager.Domain.Enums;

namespace AllPhi.ProjectManager.Domain.Entities;

/// <summary>
/// Represents a task item within a project.
/// </summary>
public class TaskItem
{
    private readonly List<Comment> _comments = new();

    /// <summary>
    /// Parameterless constructor for EF Core.
    /// </summary>
    private TaskItem() { }

    /// <summary>
    /// Gets the unique identifier for the task item.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Gets the identifier of the project this task belongs to.
    /// </summary>
    public Guid ProjectId { get; private set; }

    /// <summary>
    /// Gets the title of the task.
    /// </summary>
    public string Title { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the description of the task.
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Gets the current status of the task.
    /// </summary>
    public TaskItemStatus Status { get; private set; }

    /// <summary>
    /// Gets the priority level of the task.
    /// </summary>
    public Priority Priority { get; private set; }

    /// <summary>
    /// Gets the name or identifier of the person assigned to this task.
    /// </summary>
    public string? AssignedTo { get; private set; }

    /// <summary>
    /// Gets the due date for the task.
    /// </summary>
    public DateTimeOffset? DueDate { get; private set; }

    /// <summary>
    /// Gets the timestamp when the task was completed.
    /// </summary>
    public DateTimeOffset? CompletedAt { get; private set; }

    /// <summary>
    /// Gets the completion note added when the task was marked as done.
    /// </summary>
    public string? CompletionNote { get; private set; }

    /// <summary>
    /// Gets the timestamp when the task was created.
    /// </summary>
    public DateTimeOffset CreatedAt { get; private set; }

    /// <summary>
    /// Gets the timestamp when the task was last updated.
    /// </summary>
    public DateTimeOffset UpdatedAt { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the task has been soft-deleted.
    /// </summary>
    public bool IsDeleted { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the task has been archived along with its project.
    /// </summary>
    public bool IsArchived { get; private set; }

    /// <summary>
    /// Gets the timestamp when the task was archived, or null if it has never been archived.
    /// </summary>
    public DateTimeOffset? ArchivedAt { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the task has a due date in the past and its status
    /// is still <see cref="TaskItemStatus.Todo"/> or <see cref="TaskItemStatus.InProgress"/>.
    /// </summary>
    public bool IsOverdue =>
        DueDate.HasValue &&
        DueDate.Value < DateTimeOffset.UtcNow &&
        (Status == TaskItemStatus.Todo || Status == TaskItemStatus.InProgress);

    /// <summary>
    /// Gets the collection of comments associated with this task.
    /// </summary>
    public IReadOnlyCollection<Comment> Comments => _comments;

    /// <summary>
    /// Creates a new task item instance.
    /// </summary>
    /// <param name="projectId">The identifier of the project this task belongs to.</param>
    /// <param name="title">The title of the task.</param>
    /// <param name="description">The description of the task.</param>
    /// <param name="status">The initial status of the task.</param>
    /// <param name="priority">The priority level of the task.</param>
    /// <param name="assignedTo">The name or identifier of the person assigned to this task.</param>
    /// <param name="dueDate">The due date for the task.</param>
    /// <returns>A new task item instance.</returns>
    public static TaskItem Create(
        Guid projectId,
        string title,
        string? description,
        TaskItemStatus status,
        Priority priority,
        string? assignedTo,
        DateTimeOffset? dueDate)
    {
        var now = DateTimeOffset.UtcNow;

        return new TaskItem
        {
            Id = Guid.NewGuid(),
            ProjectId = projectId,
            Title = title,
            Description = description,
            Status = status,
            Priority = priority,
            AssignedTo = assignedTo,
            DueDate = dueDate,
            CompletedAt = null,
            CompletionNote = null,
            CreatedAt = now,
            UpdatedAt = now,
            IsDeleted = false
        };
    }

    /// <summary>
    /// Updates the task item properties.
    /// </summary>
    /// <param name="title">The new title of the task.</param>
    /// <param name="description">The new description of the task.</param>
    /// <param name="status">The new status of the task.</param>
    /// <param name="priority">The new priority level of the task.</param>
    /// <param name="assignedTo">The new assignee of the task.</param>
    /// <param name="dueDate">The new due date for the task.</param>
    public void Update(
        string title,
        string? description,
        TaskItemStatus status,
        Priority priority,
        string? assignedTo,
        DateTimeOffset? dueDate)
    {
        Title = title;
        Description = description;
        Status = status;
        Priority = priority;
        AssignedTo = assignedTo;
        DueDate = dueDate;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Marks the task as completed with an optional completion note.
    /// </summary>
    /// <param name="completionNote">An optional note describing the completion of the task.</param>
    public void Complete(string? completionNote)
    {
        Status = TaskItemStatus.Done;
        CompletedAt = DateTimeOffset.UtcNow;
        CompletionNote = completionNote;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Soft-deletes the task by marking it as deleted.
    /// </summary>
    public void Delete()
    {
        IsDeleted = true;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Archives the task. Used when the parent project is archived.
    /// The task keeps its current <see cref="Status"/> for historical reference —
    /// archival is tracked separately via <see cref="IsArchived"/>.
    /// Archiving an already-archived task is a no-op.
    /// </summary>
    public void Archive()
    {
        if (IsArchived)
            return;

        IsArchived = true;
        ArchivedAt = DateTimeOffset.UtcNow;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
