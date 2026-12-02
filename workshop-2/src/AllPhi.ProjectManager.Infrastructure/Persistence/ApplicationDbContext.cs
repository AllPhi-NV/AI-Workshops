using AllPhi.ProjectManager.Application.Common.Interfaces;
using AllPhi.ProjectManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AllPhi.ProjectManager.Infrastructure.Persistence;

/// <summary>
/// Entity Framework Core database context for the AllPhi.ProjectManager application.
/// </summary>
public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ApplicationDbContext"/> class.
    /// </summary>
    /// <param name="options">The options to configure the context.</param>
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// Gets the DbSet of projects.
    /// </summary>
    public DbSet<Project> Projects => Set<Project>();

    /// <summary>
    /// Gets the DbSet of task items.
    /// </summary>
    public DbSet<TaskItem> TaskItems => Set<TaskItem>();

    /// <summary>
    /// Gets the DbSet of tasks.
    /// </summary>
    public IQueryable<TaskItem> Tasks => TaskItems;

    /// <summary>
    /// Gets the DbSet of comments.
    /// </summary>
    public DbSet<Comment> Comments => Set<Comment>();

    /// <summary>
    /// Configures the database schema and entity relationships.
    /// </summary>
    /// <param name="modelBuilder">The model builder used to configure the database schema.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Project entity
        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(p => p.Id);

            entity.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(p => p.Description)
                .HasMaxLength(2000);

            entity.HasQueryFilter(p => !p.IsDeleted);

            entity.HasMany(p => p.Tasks)
                .WithOne()
                .HasForeignKey(t => t.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure TaskItem entity
        modelBuilder.Entity<TaskItem>(entity =>
        {
            entity.HasKey(t => t.Id);

            entity.Property(t => t.Title)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(t => t.Description)
                .HasMaxLength(2000);

            entity.Property(t => t.AssignedTo)
                .HasMaxLength(200);

            entity.Property(t => t.CompletionNote)
                .HasMaxLength(2000);

            entity.HasQueryFilter(t => !t.IsDeleted);

            entity.HasMany(t => t.Comments)
                .WithOne()
                .HasForeignKey(c => c.TaskItemId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure Comment entity
        modelBuilder.Entity<Comment>(entity =>
        {
            entity.HasKey(c => c.Id);

            entity.Property(c => c.Author)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(c => c.Content)
                .IsRequired()
                .HasMaxLength(2000);
        });

        // Seed data
        SeedData.Seed(modelBuilder);
    }
}
