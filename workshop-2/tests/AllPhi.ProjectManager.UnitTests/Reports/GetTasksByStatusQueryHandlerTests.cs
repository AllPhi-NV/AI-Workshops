using AllPhi.ProjectManager.Application.Reports.Queries.GetTasksByStatus;
using AllPhi.ProjectManager.Domain.Entities;
using AllPhi.ProjectManager.Domain.Enums;
using AllPhi.ProjectManager.UnitTests.Common;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace AllPhi.ProjectManager.UnitTests.Reports;

/// <summary>
/// Unit tests for the <see cref="GetTasksByStatusQueryHandler"/>.
/// Uses <see cref="SqliteContextFixture"/> because the handler joins <c>TaskItems</c> and
/// <c>Projects</c> and groups by status in SQL.
/// </summary>
public class GetTasksByStatusQueryHandlerTests : IDisposable
{
    private readonly SqliteContextFixture _fixture = new();
    private readonly GetTasksByStatusQueryHandler _handler;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetTasksByStatusQueryHandlerTests"/> class.
    /// </summary>
    public GetTasksByStatusQueryHandlerTests()
    {
        _handler = new GetTasksByStatusQueryHandler(_fixture.Context);
    }

    private Project AddProject(string name)
    {
        var project = Project.Create(name, null, ProjectStatus.Active, null);
        _fixture.Context.Projects.Add(project);
        return project;
    }

    /// <summary>
    /// Test that tasks are grouped correctly by status, with counts increasing by exactly the
    /// number of tasks added per status. Compares against a baseline rather than assuming an
    /// empty database, since the fixture's SQLite database always carries <c>SeedData</c>.
    /// </summary>
    [Fact]
    public async Task Handle_TasksWithDifferentStatuses_GroupsCorrectly()
    {
        // Arrange
        var baseline = await _handler.Handle(new GetTasksByStatusQuery(), CancellationToken.None);
        var baselineCounts = baseline.ToDictionary(r => r.Status, r => r.Count);

        var project = AddProject("Status Report Project");
        _fixture.Context.TaskItems.Add(TaskItem.Create(project.Id, "Todo 1", null, TaskItemStatus.Todo, Priority.Medium, null, null));
        _fixture.Context.TaskItems.Add(TaskItem.Create(project.Id, "Todo 2", null, TaskItemStatus.Todo, Priority.Medium, null, null));
        _fixture.Context.TaskItems.Add(TaskItem.Create(project.Id, "InProgress 1", null, TaskItemStatus.InProgress, Priority.Medium, null, null));
        _fixture.Context.TaskItems.Add(TaskItem.Create(project.Id, "Done 1", null, TaskItemStatus.Done, Priority.Medium, null, null));
        await _fixture.Context.SaveChangesAsync();

        // Act
        var result = await _handler.Handle(new GetTasksByStatusQuery(), CancellationToken.None);

        // Assert
        result.Single(r => r.Status == nameof(TaskItemStatus.Todo)).Count
            .Should().Be(baselineCounts.GetValueOrDefault(nameof(TaskItemStatus.Todo)) + 2);
        result.Single(r => r.Status == nameof(TaskItemStatus.InProgress)).Count
            .Should().Be(baselineCounts.GetValueOrDefault(nameof(TaskItemStatus.InProgress)) + 1);
        result.Single(r => r.Status == nameof(TaskItemStatus.Done)).Count
            .Should().Be(baselineCounts.GetValueOrDefault(nameof(TaskItemStatus.Done)) + 1);
    }

    /// <summary>
    /// Test that archived tasks are excluded from the counts, by proving the Todo count is
    /// unchanged after adding an archived Todo task.
    /// </summary>
    [Fact]
    public async Task Handle_ArchivedTask_IsExcluded()
    {
        // Arrange
        var baseline = await _handler.Handle(new GetTasksByStatusQuery(), CancellationToken.None);
        var baselineTodoCount = baseline.SingleOrDefault(r => r.Status == nameof(TaskItemStatus.Todo))?.Count ?? 0;

        var project = AddProject("Status Report Project");
        var archivedTask = TaskItem.Create(project.Id, "Archived Todo", null, TaskItemStatus.Todo, Priority.Medium, null, null);
        archivedTask.Archive();
        _fixture.Context.TaskItems.Add(archivedTask);
        await _fixture.Context.SaveChangesAsync();

        // Act
        var result = await _handler.Handle(new GetTasksByStatusQuery(), CancellationToken.None);

        // Assert
        var todoCount = result.SingleOrDefault(r => r.Status == nameof(TaskItemStatus.Todo))?.Count ?? 0;
        todoCount.Should().Be(baselineTodoCount);
    }

    /// <summary>
    /// Test that the counts sum to the total number of non-archived tasks, proving the query
    /// neither drops nor duplicates rows (exercised here against seed data alone).
    /// </summary>
    [Fact]
    public async Task Handle_NoAdditionalTasks_CountsSumToTotalNonArchivedTasks()
    {
        // Act
        var result = await _handler.Handle(new GetTasksByStatusQuery(), CancellationToken.None);

        // Assert
        var expectedTotal = await _fixture.Context.TaskItems.CountAsync(t => !t.IsArchived);
        result.Sum(r => r.Count).Should().Be(expectedTotal);
        result.Should().OnlyContain(r => r.Count > 0);
    }

    /// <summary>
    /// Disposes the underlying SQLite fixture.
    /// </summary>
    public void Dispose() => _fixture.Dispose();
}
