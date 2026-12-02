using AllPhi.ProjectManager.Application.Reports.Queries.GetOverdueByProject;
using AllPhi.ProjectManager.Domain.Entities;
using AllPhi.ProjectManager.Domain.Enums;
using AllPhi.ProjectManager.UnitTests.Common;
using FluentAssertions;
using Xunit;

namespace AllPhi.ProjectManager.UnitTests.Reports;

/// <summary>
/// Unit tests for the <see cref="GetOverdueByProjectQueryHandler"/>.
/// Uses <see cref="SqliteContextFixture"/> because the handler joins <c>TaskItems</c> and
/// <c>Projects</c> and groups by project.
/// </summary>
public class GetOverdueByProjectQueryHandlerTests : IDisposable
{
    private readonly SqliteContextFixture _fixture = new();
    private readonly GetOverdueByProjectQueryHandler _handler;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetOverdueByProjectQueryHandlerTests"/> class.
    /// </summary>
    public GetOverdueByProjectQueryHandlerTests()
    {
        _handler = new GetOverdueByProjectQueryHandler(_fixture.Context);
    }

    private Project AddProject(string name)
    {
        var project = Project.Create(name, null, ProjectStatus.Active, null);
        _fixture.Context.Projects.Add(project);
        return project;
    }

    /// <summary>
    /// Test that overdue tasks in the same project are aggregated into a single count.
    /// </summary>
    [Fact]
    public async Task Handle_MultipleOverdueTasksInSameProject_AggregatesCount()
    {
        // Arrange
        var project = AddProject("Overdue Report Project");
        _fixture.Context.TaskItems.Add(TaskItem.Create(project.Id, "Overdue 1", null, TaskItemStatus.Todo, Priority.Medium, null, DateTimeOffset.UtcNow.AddDays(-1)));
        _fixture.Context.TaskItems.Add(TaskItem.Create(project.Id, "Overdue 2", null, TaskItemStatus.InProgress, Priority.Medium, null, DateTimeOffset.UtcNow.AddDays(-2)));
        await _fixture.Context.SaveChangesAsync();

        // Act
        var result = await _handler.Handle(new GetOverdueByProjectQuery(), CancellationToken.None);

        // Assert
        result.Should().ContainSingle(r => r.ProjectId == project.Id && r.ProjectName == "Overdue Report Project" && r.Count == 2);
    }

    /// <summary>
    /// Test that a completed task with a past due date is not counted as overdue. Checks that
    /// this test's own project is absent rather than asserting the whole result is empty, since
    /// the fixture's SQLite database always carries <c>SeedData</c>.
    /// </summary>
    [Fact]
    public async Task Handle_DoneTaskWithPastDueDate_IsExcluded()
    {
        // Arrange
        var project = AddProject("Overdue Report Project");
        _fixture.Context.TaskItems.Add(TaskItem.Create(project.Id, "Done Task", null, TaskItemStatus.Done, Priority.Medium, null, DateTimeOffset.UtcNow.AddDays(-1)));
        await _fixture.Context.SaveChangesAsync();

        // Act
        var result = await _handler.Handle(new GetOverdueByProjectQuery(), CancellationToken.None);

        // Assert
        result.Should().NotContain(r => r.ProjectId == project.Id);
    }

    /// <summary>
    /// Test that an archived overdue task is excluded from the counts.
    /// </summary>
    [Fact]
    public async Task Handle_ArchivedOverdueTask_IsExcluded()
    {
        // Arrange
        var project = AddProject("Overdue Report Project");
        var archivedTask = TaskItem.Create(project.Id, "Archived Overdue", null, TaskItemStatus.Todo, Priority.Medium, null, DateTimeOffset.UtcNow.AddDays(-1));
        archivedTask.Archive();
        _fixture.Context.TaskItems.Add(archivedTask);
        await _fixture.Context.SaveChangesAsync();

        // Act
        var result = await _handler.Handle(new GetOverdueByProjectQuery(), CancellationToken.None);

        // Assert
        result.Should().NotContain(r => r.ProjectId == project.Id);
    }

    /// <summary>
    /// Test that a task with a future due date is not counted as overdue.
    /// </summary>
    [Fact]
    public async Task Handle_TaskWithFutureDueDate_IsExcluded()
    {
        // Arrange
        var project = AddProject("Overdue Report Project");
        _fixture.Context.TaskItems.Add(TaskItem.Create(project.Id, "Future Task", null, TaskItemStatus.Todo, Priority.Medium, null, DateTimeOffset.UtcNow.AddDays(3)));
        await _fixture.Context.SaveChangesAsync();

        // Act
        var result = await _handler.Handle(new GetOverdueByProjectQuery(), CancellationToken.None);

        // Assert
        result.Should().NotContain(r => r.ProjectId == project.Id);
    }

    /// <summary>
    /// Test that a project with no tasks at all does not appear in the result (the inner join
    /// between <c>TaskItems</c> and <c>Projects</c> produces no row for it).
    /// </summary>
    [Fact]
    public async Task Handle_ProjectWithNoTasks_DoesNotAppearInResult()
    {
        // Arrange
        var project = AddProject("Empty Report Project");
        await _fixture.Context.SaveChangesAsync();

        // Act
        var result = await _handler.Handle(new GetOverdueByProjectQuery(), CancellationToken.None);

        // Assert
        result.Should().NotContain(r => r.ProjectId == project.Id);
    }

    /// <summary>
    /// Disposes the underlying SQLite fixture.
    /// </summary>
    public void Dispose() => _fixture.Dispose();
}
