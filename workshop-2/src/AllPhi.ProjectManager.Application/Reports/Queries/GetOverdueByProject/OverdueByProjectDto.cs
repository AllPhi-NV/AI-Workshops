namespace AllPhi.ProjectManager.Application.Reports.Queries.GetOverdueByProject;

/// <summary>The number of overdue task items belonging to a project.</summary>
public record OverdueByProjectDto
{
    /// <summary>Gets the unique identifier of the project.</summary>
    public required Guid ProjectId { get; init; }

    /// <summary>Gets the name of the project.</summary>
    public required string ProjectName { get; init; }

    /// <summary>Gets the number of overdue task items in this project.</summary>
    public required int Count { get; init; }
}
