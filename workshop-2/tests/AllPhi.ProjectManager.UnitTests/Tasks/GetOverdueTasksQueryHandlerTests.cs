using AllPhi.ProjectManager.Application.Tasks.Queries.GetOverdueTasks;
using AllPhi.ProjectManager.Domain.Entities;
using AllPhi.ProjectManager.Domain.Enums;
using AllPhi.ProjectManager.UnitTests.Common;
using FluentAssertions;
using Xunit;

namespace AllPhi.ProjectManager.UnitTests.Tasks;

/// <summary>
/// Unit tests for the <see cref="GetOverdueTasksQueryHandler"/>.
/// Uses <see cref="SqliteContextFixture"/> because the handler joins <c>TaskItems</c> and
/// <c>Projects</c>, which a mocked <c>DbSet</c> pair cannot reliably evaluate.
/// </summary>
public class GetOverdueTasksQueryHandlerTests : IDisposable
{
    private readonly SqliteContextFixture _fixture = new();
    private readonly GetOverdueTasksQueryHandler _handler;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetOverdueTasksQueryHandlerTests"/> class.
    /// </summary>
    public GetOverdueTasksQueryHandlerTests()
    {
        _handler = new GetOverdueTasksQueryHandler(_fixture.Context);
    }

    private Project AddProject(string name)
    {
        var project = Project.Create(name, null, ProjectStatus.Active, null);
        _fixture.Context.Projects.Add(project);
        return project;
    }

    /// <summary>
    /// Test that a Todo task with a past due date is included.
    /// </summary>
    [Fact]
    public async Task Handle_TodoTaskWithPastDueDate_IsIncluded()
    {
        // Arrange
        var project = AddProject("Overdue Project");
        var task = TaskItem.Create(project.Id, "Overdue Todo", null, TaskItemStatus.Todo, Priority.Medium, null,
            DateTimeOffset.UtcNow.AddDays(-3));
        _fixture.Context.TaskItems.Add(task);
        await _fixture.Context.SaveChangesAsync();

        // Act
        var result = await _handler.Handle(new GetOverdueTasksQuery(), CancellationToken.None);

        // Assert
        result.Should().Contain(t => t.Id == task.Id);
    }

    /// <summary>
    /// Test that an InProgress task with a past due date is included.
    /// </summary>
    [Fact]
    public async Task Handle_InProgressTaskWithPastDueDate_IsIncluded()
    {
        // Arrange
        var project = AddProject("Overdue Project");
        var task = TaskItem.Create(project.Id, "Overdue InProgress", null, TaskItemStatus.InProgress, Priority.Medium, null,
            DateTimeOffset.UtcNow.AddDays(-3));
        _fixture.Context.TaskItems.Add(task);
        await _fixture.Context.SaveChangesAsync();

        // Act
        var result = await _handler.Handle(new GetOverdueTasksQuery(), CancellationToken.None);

        // Assert
        result.Should().Contain(t => t.Id == task.Id);
    }

    /// <summary>
    /// Test that a Done task with a past due date is excluded.
    /// </summary>
    [Fact]
    public async Task Handle_DoneTaskWithPastDueDate_IsExcluded()
    {
        // Arrange
        var project = AddProject("Overdue Project");
        var task = TaskItem.Create(project.Id, "Done Task", null, TaskItemStatus.Done, Priority.Medium, null,
            DateTimeOffset.UtcNow.AddDays(-3));
        _fixture.Context.TaskItems.Add(task);
        await _fixture.Context.SaveChangesAsync();

        // Act
        var result = await _handler.Handle(new GetOverdueTasksQuery(), CancellationToken.None);

        // Assert
        result.Should().NotContain(t => t.Id == task.Id);
    }

    /// <summary>
    /// Test that a task with no due date is excluded.
    /// </summary>
    [Fact]
    public async Task Handle_TaskWithNoDueDate_IsExcluded()
    {
        // Arrange
        var project = AddProject("Overdue Project");
        var task = TaskItem.Create(project.Id, "No Due Date", null, TaskItemStatus.Todo, Priority.Medium, null, null);
        _fixture.Context.TaskItems.Add(task);
        await _fixture.Context.SaveChangesAsync();

        // Act
        var result = await _handler.Handle(new GetOverdueTasksQuery(), CancellationToken.None);

        // Assert
        result.Should().NotContain(t => t.Id == task.Id);
    }

    /// <summary>
    /// Test that a task with a future due date is excluded.
    /// </summary>
    [Fact]
    public async Task Handle_TaskWithFutureDueDate_IsExcluded()
    {
        // Arrange
        var project = AddProject("Overdue Project");
        var task = TaskItem.Create(project.Id, "Future Task", null, TaskItemStatus.Todo, Priority.Medium, null,
            DateTimeOffset.UtcNow.AddDays(3));
        _fixture.Context.TaskItems.Add(task);
        await _fixture.Context.SaveChangesAsync();

        // Act
        var result = await _handler.Handle(new GetOverdueTasksQuery(), CancellationToken.None);

        // Assert
        result.Should().NotContain(t => t.Id == task.Id);
    }

    /// <summary>
    /// Test that ProjectName is resolved correctly via the join.
    /// </summary>
    [Fact]
    public async Task Handle_OverdueTask_ResolvesProjectNameViaJoin()
    {
        // Arrange
        var project = AddProject("Join Test Project");
        var task = TaskItem.Create(project.Id, "Overdue Task", null, TaskItemStatus.Todo, Priority.Medium, null,
            DateTimeOffset.UtcNow.AddDays(-1));
        _fixture.Context.TaskItems.Add(task);
        await _fixture.Context.SaveChangesAsync();

        // Act
        var result = await _handler.Handle(new GetOverdueTasksQuery(), CancellationToken.None);

        // Assert
        result.Single(t => t.Id == task.Id).ProjectName.Should().Be("Join Test Project");
    }

    /// <summary>
    /// Test that DaysOverdue is computed correctly for a known due date.
    /// </summary>
    [Fact]
    public async Task Handle_OverdueTask_ComputesCorrectDaysOverdue()
    {
        // Arrange
        var project = AddProject("Overdue Project");
        var dueDate = DateTimeOffset.UtcNow.AddDays(-5);
        var task = TaskItem.Create(project.Id, "Five Days Overdue", null, TaskItemStatus.Todo, Priority.Medium, null, dueDate);
        _fixture.Context.TaskItems.Add(task);
        await _fixture.Context.SaveChangesAsync();

        // Act
        var result = await _handler.Handle(new GetOverdueTasksQuery(), CancellationToken.None);

        // Assert
        result.Single(t => t.Id == task.Id).DaysOverdue.Should().Be(5);
    }

    /// <summary>
    /// Disposes the underlying SQLite fixture.
    /// </summary>
    public void Dispose() => _fixture.Dispose();
}
