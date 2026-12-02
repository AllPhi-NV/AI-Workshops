using AllPhi.ProjectManager.Application.Tasks.Commands.BulkUpdateTaskStatus;
using AllPhi.ProjectManager.Domain.Entities;
using AllPhi.ProjectManager.Domain.Enums;
using AllPhi.ProjectManager.UnitTests.Common;
using FluentAssertions;
using Xunit;

namespace AllPhi.ProjectManager.UnitTests.Tasks;

/// <summary>
/// Unit tests for the <see cref="BulkUpdateTaskStatusCommandHandler"/>.
/// Uses <see cref="SqliteContextFixture"/> because the handler filters by
/// <c>request.TaskIds.Contains(t.Id)</c>, a query-shaped IN clause.
/// </summary>
public class BulkUpdateTaskStatusCommandHandlerTests : IDisposable
{
    private readonly SqliteContextFixture _fixture = new();
    private readonly BulkUpdateTaskStatusCommandHandler _handler;

    /// <summary>
    /// Initializes a new instance of the <see cref="BulkUpdateTaskStatusCommandHandlerTests"/> class.
    /// </summary>
    public BulkUpdateTaskStatusCommandHandlerTests()
    {
        _handler = new BulkUpdateTaskStatusCommandHandler(_fixture.Context);
    }

    private TaskItem AddTask(TaskItemStatus status = TaskItemStatus.Todo)
    {
        var project = Project.Create("Bulk Test Project", null, ProjectStatus.Active, null);
        var task = TaskItem.Create(project.Id, "Bulk Task", null, status, Priority.Medium, null, null);
        _fixture.Context.Projects.Add(project);
        _fixture.Context.TaskItems.Add(task);
        return task;
    }

    /// <summary>
    /// Test that when all IDs are found, all matched tasks are updated.
    /// </summary>
    [Fact]
    public async Task Handle_AllIdsFound_UpdatesAllAndReturnsZeroSkipped()
    {
        // Arrange
        var task1 = AddTask();
        var task2 = AddTask();
        await _fixture.Context.SaveChangesAsync();

        var command = new BulkUpdateTaskStatusCommand(new[] { task1.Id, task2.Id }, TaskItemStatus.Done);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.UpdatedCount.Should().Be(2);
        result.SkippedCount.Should().Be(0);

        var reloaded1 = await _fixture.Context.TaskItems.FindAsync(task1.Id);
        var reloaded2 = await _fixture.Context.TaskItems.FindAsync(task2.Id);
        reloaded1!.Status.Should().Be(TaskItemStatus.Done);
        reloaded2!.Status.Should().Be(TaskItemStatus.Done);
    }

    /// <summary>
    /// Test that when some IDs are not found, found tasks are updated and the rest are skipped.
    /// </summary>
    [Fact]
    public async Task Handle_SomeIdsNotFound_UpdatesFoundAndReturnsSkippedCount()
    {
        // Arrange
        var task1 = AddTask();
        await _fixture.Context.SaveChangesAsync();

        var missingId = Guid.NewGuid();
        var command = new BulkUpdateTaskStatusCommand(new[] { task1.Id, missingId }, TaskItemStatus.Done);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.UpdatedCount.Should().Be(1);
        result.SkippedCount.Should().Be(1);

        var reloaded1 = await _fixture.Context.TaskItems.FindAsync(task1.Id);
        reloaded1!.Status.Should().Be(TaskItemStatus.Done);
    }

    /// <summary>
    /// Test that when no IDs match, the result reports zero updated and all skipped.
    /// </summary>
    [Fact]
    public async Task Handle_NoIdsMatch_ReturnsAllSkipped()
    {
        // Arrange
        var missingIds = new[] { Guid.NewGuid(), Guid.NewGuid() };
        var command = new BulkUpdateTaskStatusCommand(missingIds, TaskItemStatus.Done);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.UpdatedCount.Should().Be(0);
        result.SkippedCount.Should().Be(2);
    }

    /// <summary>
    /// Disposes the underlying SQLite fixture.
    /// </summary>
    public void Dispose() => _fixture.Dispose();
}
