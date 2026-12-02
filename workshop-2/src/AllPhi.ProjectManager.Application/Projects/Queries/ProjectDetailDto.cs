using AllPhi.ProjectManager.Application.Tasks.Queries;

namespace AllPhi.ProjectManager.Application.Projects.Queries;

/// <summary>
/// Data transfer object representing detailed project information including its tasks.
/// </summary>
public record ProjectDetailDto
{
    /// <summary>
    /// Gets the unique identifier of the project.
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// Gets the name of the project.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Gets the description of the project.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Gets the status of the project as a string.
    /// </summary>
    public required string Status { get; init; }

    /// <summary>
    /// Gets the start date of the project.
    /// </summary>
    public DateTimeOffset? StartDate { get; init; }

    /// <summary>
    /// Gets the timestamp when the project was created.
    /// </summary>
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// Gets the collection of tasks associated with this project.
    /// </summary>
    public required List<TaskItemDto> Tasks { get; init; }
}
