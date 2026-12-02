using AllPhi.ProjectManager.Domain.Entities;
using AllPhi.ProjectManager.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace AllPhi.ProjectManager.UnitTests.Domain;

/// <summary>
/// Unit tests for the <see cref="TaskItem"/> entity's archive state and overdue computation.
/// </summary>
public class TaskItemTests
{
    private static TaskItem CreateTask(TaskItemStatus status, DateTimeOffset? dueDate) =>
        TaskItem.Create(Guid.NewGuid(), "Test Task", "Description", status, Priority.Medium, "Someone", dueDate);

    /// <summary>
    /// Test that archiving a task sets IsArchived to true.
    /// </summary>
    [Fact]
    public void Archive_UnarchivedTask_SetsIsArchivedTrue()
    {
        // Arrange
        var task = CreateTask(TaskItemStatus.Todo, null);

        // Act
        task.Archive();

        // Assert
        task.IsArchived.Should().BeTrue();
    }

    /// <summary>
    /// Test that archiving a task records the ArchivedAt timestamp.
    /// </summary>
    [Fact]
    public void Archive_UnarchivedTask_SetsArchivedAt()
    {
        // Arrange
        var task = CreateTask(TaskItemStatus.Todo, null);

        // Act
        task.Archive();

        // Assert
        task.ArchivedAt.Should().NotBeNull();
    }

    /// <summary>
    /// Test that archiving a task keeps its current status unchanged.
    /// </summary>
    [Fact]
    public void Archive_TaskInProgress_KeepsStatusUnchanged()
    {
        // Arrange
        var task = CreateTask(TaskItemStatus.InProgress, null);

        // Act
        task.Archive();

        // Assert
        task.Status.Should().Be(TaskItemStatus.InProgress);
    }

    /// <summary>
    /// Test that archiving an already-archived task is a no-op and does not change ArchivedAt.
    /// </summary>
    [Fact]
    public void Archive_AlreadyArchivedTask_DoesNotChangeArchivedAt()
    {
        // Arrange
        var task = CreateTask(TaskItemStatus.Todo, null);
        task.Archive();
        var firstArchivedAt = task.ArchivedAt;

        // Act
        task.Archive();

        // Assert
        task.ArchivedAt.Should().Be(firstArchivedAt);
    }

    /// <summary>
    /// Test that a Todo task with a past due date is overdue.
    /// </summary>
    [Fact]
    public void IsOverdue_TodoTaskWithPastDueDate_ReturnsTrue()
    {
        // Arrange
        var task = CreateTask(TaskItemStatus.Todo, DateTimeOffset.UtcNow.AddDays(-1));

        // Act & Assert
        task.IsOverdue.Should().BeTrue();
    }

    /// <summary>
    /// Test that an InProgress task with a past due date is overdue.
    /// </summary>
    [Fact]
    public void IsOverdue_InProgressTaskWithPastDueDate_ReturnsTrue()
    {
        // Arrange
        var task = CreateTask(TaskItemStatus.InProgress, DateTimeOffset.UtcNow.AddDays(-1));

        // Act & Assert
        task.IsOverdue.Should().BeTrue();
    }

    /// <summary>
    /// Test that a Done task with a past due date is not overdue.
    /// </summary>
    [Fact]
    public void IsOverdue_DoneTaskWithPastDueDate_ReturnsFalse()
    {
        // Arrange
        var task = CreateTask(TaskItemStatus.Done, DateTimeOffset.UtcNow.AddDays(-1));

        // Act & Assert
        task.IsOverdue.Should().BeFalse();
    }

    /// <summary>
    /// Test that a Todo task with a future due date is not overdue.
    /// </summary>
    [Fact]
    public void IsOverdue_TodoTaskWithFutureDueDate_ReturnsFalse()
    {
        // Arrange
        var task = CreateTask(TaskItemStatus.Todo, DateTimeOffset.UtcNow.AddDays(1));

        // Act & Assert
        task.IsOverdue.Should().BeFalse();
    }

    /// <summary>
    /// Test that a task with no due date is not overdue.
    /// </summary>
    [Fact]
    public void IsOverdue_TaskWithNoDueDate_ReturnsFalse()
    {
        // Arrange
        var task = CreateTask(TaskItemStatus.Todo, null);

        // Act & Assert
        task.IsOverdue.Should().BeFalse();
    }
}
