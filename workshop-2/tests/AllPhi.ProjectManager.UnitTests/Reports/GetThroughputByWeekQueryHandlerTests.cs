using System.Globalization;
using AllPhi.ProjectManager.Application.Reports.Queries.GetThroughputByWeek;
using AllPhi.ProjectManager.Domain.Entities;
using AllPhi.ProjectManager.Domain.Enums;
using AllPhi.ProjectManager.UnitTests.Common;
using FluentAssertions;
using Xunit;

namespace AllPhi.ProjectManager.UnitTests.Reports;

/// <summary>
/// Unit tests for the <see cref="GetThroughputByWeekQueryHandler"/>.
/// Uses <see cref="SqliteContextFixture"/> because the handler joins <c>TaskItems</c> and
/// <c>Projects</c>; the ISO week grouping itself is verified purely in memory here, matching how
/// the handler computes it.
/// </summary>
public class GetThroughputByWeekQueryHandlerTests : IDisposable
{
    private readonly SqliteContextFixture _fixture = new();
    private readonly GetThroughputByWeekQueryHandler _handler;
    private readonly DateTime _currentWeekMonday;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetThroughputByWeekQueryHandlerTests"/> class.
    /// </summary>
    public GetThroughputByWeekQueryHandlerTests()
    {
        _handler = new GetThroughputByWeekQueryHandler(_fixture.Context);

        var nowUtc = DateTimeOffset.UtcNow.UtcDateTime;
        _currentWeekMonday = ISOWeek.ToDateTime(
            ISOWeek.GetYear(nowUtc), ISOWeek.GetWeekOfYear(nowUtc), DayOfWeek.Monday);
    }

    private Project AddProject(string name)
    {
        var project = Project.Create(name, null, ProjectStatus.Active, null);
        _fixture.Context.Projects.Add(project);
        return project;
    }

    private TaskItem AddDoneTask(Guid projectId, DateTimeOffset completedAt)
    {
        var task = TaskItem.Create(projectId, "Done Task", null, TaskItemStatus.Todo, Priority.Medium, null, null);
        task.Complete(null);

        // Complete() stamps CompletedAt with DateTimeOffset.UtcNow; overwrite it via a fresh
        // entity built the same way the domain constructs it, since there is no setter to
        // backdate CompletedAt directly.
        _fixture.Context.Entry(task).Property("CompletedAt").CurrentValue = completedAt;
        return task;
    }

    /// <summary>
    /// Test that the result always contains exactly 8 weeks, oldest first, ending at the
    /// current week.
    /// </summary>
    [Fact]
    public async Task Handle_NoTasks_ReturnsEightZeroFilledWeeks()
    {
        // Act
        var result = await _handler.Handle(new GetThroughputByWeekQuery(), CancellationToken.None);

        // Assert
        result.Should().HaveCount(8);
        result.Should().OnlyContain(r => r.Count == 0);
        result.Last().Year.Should().Be(ISOWeek.GetYear(_currentWeekMonday));
        result.Last().Week.Should().Be(ISOWeek.GetWeekOfYear(_currentWeekMonday));
    }

    /// <summary>
    /// Test that a task completed in the current week is counted in the current week's entry.
    /// </summary>
    [Fact]
    public async Task Handle_TaskCompletedThisWeek_CountsInCurrentWeek()
    {
        // Arrange
        var project = AddProject("Throughput Project");
        var task = AddDoneTask(project.Id, new DateTimeOffset(_currentWeekMonday, TimeSpan.Zero).AddDays(1));
        _fixture.Context.TaskItems.Add(task);
        await _fixture.Context.SaveChangesAsync();

        // Act
        var result = await _handler.Handle(new GetThroughputByWeekQuery(), CancellationToken.None);

        // Assert
        result.Last().Count.Should().Be(1);
        result.Take(7).Should().OnlyContain(r => r.Count == 0);
    }

    /// <summary>
    /// Test that a task completed exactly at the trailing-window boundary (the Monday 7 weeks
    /// before the current week) is included, proving the window covers 8 weeks including the
    /// current one rather than 7.
    /// </summary>
    [Fact]
    public async Task Handle_TaskCompletedAtWindowStart_IsIncludedInOldestWeek()
    {
        // Arrange
        var windowStart = new DateTimeOffset(_currentWeekMonday.AddDays(-7 * 7), TimeSpan.Zero);
        var project = AddProject("Throughput Project");
        var task = AddDoneTask(project.Id, windowStart);
        _fixture.Context.TaskItems.Add(task);
        await _fixture.Context.SaveChangesAsync();

        // Act
        var result = await _handler.Handle(new GetThroughputByWeekQuery(), CancellationToken.None);

        // Assert
        result.First().Count.Should().Be(1);
        result.Skip(1).Should().OnlyContain(r => r.Count == 0);
    }

    /// <summary>
    /// Test that a task completed one day before the trailing-window boundary is excluded.
    /// </summary>
    [Fact]
    public async Task Handle_TaskCompletedBeforeWindowStart_IsExcluded()
    {
        // Arrange
        var justBeforeWindow = new DateTimeOffset(_currentWeekMonday.AddDays(-7 * 7), TimeSpan.Zero).AddDays(-1);
        var project = AddProject("Throughput Project");
        var task = AddDoneTask(project.Id, justBeforeWindow);
        _fixture.Context.TaskItems.Add(task);
        await _fixture.Context.SaveChangesAsync();

        // Act
        var result = await _handler.Handle(new GetThroughputByWeekQuery(), CancellationToken.None);

        // Assert
        result.Should().OnlyContain(r => r.Count == 0);
    }

    /// <summary>
    /// Test that an archived task completed within the window is excluded from throughput.
    /// </summary>
    [Fact]
    public async Task Handle_ArchivedTask_IsExcluded()
    {
        // Arrange
        var project = AddProject("Throughput Project");
        var task = AddDoneTask(project.Id, new DateTimeOffset(_currentWeekMonday, TimeSpan.Zero));
        task.Archive();
        _fixture.Context.TaskItems.Add(task);
        await _fixture.Context.SaveChangesAsync();

        // Act
        var result = await _handler.Handle(new GetThroughputByWeekQuery(), CancellationToken.None);

        // Assert
        result.Should().OnlyContain(r => r.Count == 0);
    }

    /// <summary>
    /// Test that a task that is not Done, even with a due date inside the window, is excluded.
    /// </summary>
    [Fact]
    public async Task Handle_NonDoneTask_IsExcluded()
    {
        // Arrange
        var project = AddProject("Throughput Project");
        var task = TaskItem.Create(project.Id, "Still Open", null, TaskItemStatus.InProgress, Priority.Medium, null, null);
        _fixture.Context.TaskItems.Add(task);
        await _fixture.Context.SaveChangesAsync();

        // Act
        var result = await _handler.Handle(new GetThroughputByWeekQuery(), CancellationToken.None);

        // Assert
        result.Should().OnlyContain(r => r.Count == 0);
    }

    /// <summary>
    /// Disposes the underlying SQLite fixture.
    /// </summary>
    public void Dispose() => _fixture.Dispose();
}
