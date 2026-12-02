using System.Net;
using AllPhi.ProjectManager.Domain.Entities;
using AllPhi.ProjectManager.Domain.Enums;
using AllPhi.ProjectManager.Infrastructure.Persistence;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace AllPhi.ProjectManager.IntegrationTests;

/// <summary>
/// Integration tests for the project archive/unarchive endpoints. These cover what a handler
/// test cannot reach: the full route -> MediatR -> handler -> persistence path, the archive
/// cascade to tasks, and the <c>ExceptionHandlingMiddleware</c> 409 mapping.
/// </summary>
public class ArchiveProjectApiTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    /// <summary>
    /// Initializes a new instance of the <see cref="ArchiveProjectApiTests"/> class.
    /// </summary>
    /// <param name="factory">The web application factory.</param>
    public ArchiveProjectApiTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
    }

    /// <summary>
    /// Test that archiving a project archives its open (Todo/InProgress) tasks but leaves a
    /// Done task untouched, proving the full route-to-persistence cascade.
    /// </summary>
    [Fact]
    public async Task ArchiveProject_WithOpenAndDoneTasks_ArchivesOnlyOpenTasks()
    {
        // Arrange
        var project = Project.Create("Archive Cascade Test Project", null, ProjectStatus.Active, null);
        var todoTask = TaskItem.Create(project.Id, "Todo Task", null, TaskItemStatus.Todo, Priority.Medium, null, null);
        var inProgressTask = TaskItem.Create(project.Id, "InProgress Task", null, TaskItemStatus.InProgress, Priority.Medium, null, null);
        var doneTask = TaskItem.Create(project.Id, "Done Task", null, TaskItemStatus.Done, Priority.Medium, null, null);

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            db.Projects.Add(project);
            db.TaskItems.AddRange(todoTask, inProgressTask, doneTask);
            await db.SaveChangesAsync();
        }

        // Act
        var response = await _client.PostAsync($"/api/projects/{project.Id}/archive", null);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        using var verifyScope = _factory.Services.CreateScope();
        var verifyDb = verifyScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var reloadedProject = await verifyDb.Projects.FindAsync(project.Id);
        reloadedProject!.Status.Should().Be(ProjectStatus.Archived);

        var reloadedTodo = await verifyDb.TaskItems.FindAsync(todoTask.Id);
        var reloadedInProgress = await verifyDb.TaskItems.FindAsync(inProgressTask.Id);
        var reloadedDone = await verifyDb.TaskItems.FindAsync(doneTask.Id);

        reloadedTodo!.IsArchived.Should().BeTrue();
        reloadedInProgress!.IsArchived.Should().BeTrue();
        reloadedDone!.IsArchived.Should().BeFalse();
    }

    /// <summary>
    /// Test that archiving an already-archived project returns 409 Conflict, proving the
    /// <c>ExceptionHandlingMiddleware</c> mapping for <see cref="InvalidOperationException"/>.
    /// </summary>
    [Fact]
    public async Task ArchiveProject_AlreadyArchived_ReturnsConflict()
    {
        // Arrange
        var project = Project.Create("Already Archived Test Project", null, ProjectStatus.Active, null);
        project.Archive();

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            db.Projects.Add(project);
            await db.SaveChangesAsync();
        }

        // Act
        var response = await _client.PostAsync($"/api/projects/{project.Id}/archive", null);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    /// <summary>
    /// Test that unarchiving an archived project returns 204 and restores Active status.
    /// </summary>
    [Fact]
    public async Task UnarchiveProject_ArchivedProject_ReturnsNoContentAndRestoresActive()
    {
        // Arrange
        var project = Project.Create("Unarchive Test Project", null, ProjectStatus.Active, null);
        project.Archive();

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            db.Projects.Add(project);
            await db.SaveChangesAsync();
        }

        // Act
        var response = await _client.PostAsync($"/api/projects/{project.Id}/unarchive", null);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        using var verifyScope = _factory.Services.CreateScope();
        var verifyDb = verifyScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var reloaded = await verifyDb.Projects.FindAsync(project.Id);
        reloaded!.Status.Should().Be(ProjectStatus.Active);
    }
}
