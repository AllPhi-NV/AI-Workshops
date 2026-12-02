namespace AllPhi.ProjectManager.Application.Common.Exceptions;

/// <summary>
/// Exception thrown when a requested entity is not found in the database.
/// </summary>
public class NotFoundException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="NotFoundException"/> class.
    /// </summary>
    /// <param name="name">The name of the entity type that was not found.</param>
    /// <param name="key">The key value used to search for the entity.</param>
    public NotFoundException(string name, object key)
        : base($"{name} ({key}) was not found.")
    {
    }
}
