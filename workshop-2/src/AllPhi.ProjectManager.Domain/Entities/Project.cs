using AllPhi.ProjectManager.Domain.Enums;

namespace AllPhi.ProjectManager.Domain.Entities;

/// <summary>
/// Represents a project in the project management system.
/// </summary>
public class Project
{
    private readonly List<TaskItem> _tasks = new();

    /// <summary>
    /// Parameterless constructor for EF Core.
    /// </summary>
    private Project() { }

    /// <summary>
    /// Gets the unique identifier for the project.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Gets the name of the project.
    /// </summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the description of the project.
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Gets the current status of the project.
    /// </summary>
    public ProjectStatus Status { get; private set; }

    /// <summary>
    /// Gets the start date of the project.
    /// </summary>
    public DateTimeOffset? StartDate { get; private set; }

    /// <summary>
    /// Gets the timestamp when the project was created.
    /// </summary>
    public DateTimeOffset CreatedAt { get; private set; }

    /// <summary>
    /// Gets the timestamp when the project was last updated.
    /// </summary>
    public DateTimeOffset UpdatedAt { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the project has been soft-deleted.
    /// </summary>
    public bool IsDeleted { get; private set; }

    /// <summary>
    /// Gets the collection of tasks associated with this project.
    /// </summary>
    public IReadOnlyCollection<TaskItem> Tasks => _tasks;

    /// <summary>
    /// Creates a new project instance.
    /// </summary>
    /// <param name="name">The name of the project.</param>
    /// <param name="description">The description of the project.</param>
    /// <param name="status">The initial status of the project.</param>
    /// <param name="startDate">The start date of the project.</param>
    /// <returns>A new project instance.</returns>
    public static Project Create(
        string name,
        string? description,
        ProjectStatus status,
        DateTimeOffset? startDate)
    {
        var now = DateTimeOffset.UtcNow;

        return new Project
        {
            Id = Guid.NewGuid(),
            Name = name,
            Description = description,
            Status = status,
            StartDate = startDate,
            CreatedAt = now,
            UpdatedAt = now,
            IsDeleted = false
        };
    }

    /// <summary>
    /// Updates the project properties.
    /// </summary>
    /// <param name="name">The new name of the project.</param>
    /// <param name="description">The new description of the project.</param>
    /// <param name="status">The new status of the project.</param>
    /// <param name="startDate">The new start date of the project.</param>
    public void Update(
        string name,
        string? description,
        ProjectStatus status,
        DateTimeOffset? startDate)
    {
        Name = name;
        Description = description;
        Status = status;
        StartDate = startDate;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Soft-deletes the project by marking it as deleted.
    /// </summary>
    public void Delete()
    {
        IsDeleted = true;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Archives the project, setting its status to <see cref="ProjectStatus.Archived"/>.
    /// All open tasks (status <see cref="TaskItemStatus.Todo"/> or <see cref="TaskItemStatus.InProgress"/>)
    /// are also archived when a project is archived.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown if the project is already archived.</exception>
    public void Archive()
    {
        if (Status == ProjectStatus.Archived)
            throw new InvalidOperationException("Project is already archived.");

        Status = ProjectStatus.Archived;
        UpdatedAt = DateTimeOffset.UtcNow;

        foreach (var task in _tasks.Where(t =>
            t.Status == TaskItemStatus.Todo || t.Status == TaskItemStatus.InProgress))
        {
            task.Archive();
        }
    }

    /// <summary>
    /// Restores an archived project to <see cref="ProjectStatus.Active"/> status.
    /// Tasks are not automatically restored — they remain archived.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown if the project is not currently archived.</exception>
    public void Unarchive()
    {
        if (Status != ProjectStatus.Archived)
            throw new InvalidOperationException("Only archived projects can be unarchived.");

        Status = ProjectStatus.Active;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
