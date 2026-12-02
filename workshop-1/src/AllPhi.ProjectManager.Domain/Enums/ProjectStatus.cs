namespace AllPhi.ProjectManager.Domain.Enums;

/// <summary>
/// Represents the lifecycle status of a project.
/// </summary>
public enum ProjectStatus
{
    /// <summary>
    /// Project is in draft state and not yet active.
    /// </summary>
    Draft = 0,

    /// <summary>
    /// Project is currently active and in progress.
    /// </summary>
    Active = 1,

    /// <summary>
    /// Project has been completed successfully.
    /// </summary>
    Completed = 2,

    /// <summary>
    /// Project has been archived and is no longer active.
    /// </summary>
    Archived = 3
}
