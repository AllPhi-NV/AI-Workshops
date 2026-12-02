using AllPhi.ProjectManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AllPhi.ProjectManager.Application.Common.Interfaces;

/// <summary>
/// Interface for the application database context.
/// </summary>
public interface IApplicationDbContext
{
    /// <summary>
    /// Gets the DbSet of projects.
    /// </summary>
    DbSet<Project> Projects { get; }

    /// <summary>
    /// Gets the DbSet of task items.
    /// </summary>
    DbSet<TaskItem> TaskItems { get; }

    /// <summary>
    /// Gets the DbSet of comments.
    /// </summary>
    DbSet<Comment> Comments { get; }

    /// <summary>
    /// Saves all changes made in this context to the database.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of state entries written to the database.</returns>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
