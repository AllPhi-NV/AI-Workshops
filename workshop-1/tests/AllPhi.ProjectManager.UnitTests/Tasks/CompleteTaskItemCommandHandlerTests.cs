using AllPhi.ProjectManager.Application.Common.Exceptions;
using AllPhi.ProjectManager.Application.Common.Interfaces;
using AllPhi.ProjectManager.Application.Tasks.Commands.CompleteTaskItem;
using AllPhi.ProjectManager.Domain.Entities;
using AllPhi.ProjectManager.Domain.Enums;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace AllPhi.ProjectManager.UnitTests.Tasks;

/// <summary>
/// Unit tests for the <see cref="CompleteTaskItemCommandHandler"/>.
/// </summary>
public class CompleteTaskItemCommandHandlerTests
{
    private readonly Mock<IApplicationDbContext> _mockContext;
    private readonly Mock<DbSet<TaskItem>> _mockTaskItemsDbSet;
    private readonly CompleteTaskItemCommandHandler _handler;
    private readonly List<TaskItem> _taskItems;

    /// <summary>
    /// Initializes a new instance of the <see cref="CompleteTaskItemCommandHandlerTests"/> class.
    /// </summary>
    public CompleteTaskItemCommandHandlerTests()
    {
        _taskItems = new List<TaskItem>();
        _mockTaskItemsDbSet = CreateMockDbSet(_taskItems);
        
        _mockContext = new Mock<IApplicationDbContext>();
        _mockContext.Setup(c => c.TaskItems).Returns(_mockTaskItemsDbSet.Object);
        _mockContext.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        
        _handler = new CompleteTaskItemCommandHandler(_mockContext.Object);
    }

    /// <summary>
    /// Test that task Status becomes TaskItemStatus.Done.
    /// </summary>
    [Fact]
    public async Task Handle_ExistingTask_SetsStatusToDone()
    {
        // Arrange
        var projectId = Guid.NewGuid();
        var taskItem = TaskItem.Create(
            projectId,
            "Test Task",
            "Test Description",
            TaskItemStatus.InProgress,
            Priority.High,
            "John Doe",
            DateTimeOffset.UtcNow.AddDays(7));
        _taskItems.Add(taskItem);

        var command = new CompleteTaskItemCommand(
            Id: taskItem.Id,
            CompletionNote: "Task completed successfully");

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        taskItem.Status.Should().Be(TaskItemStatus.Done);
    }

    /// <summary>
    /// Test that CompletedAt is set to a non-null DateTimeOffset.
    /// </summary>
    [Fact]
    public async Task Handle_ExistingTask_SetsCompletedAtToNonNull()
    {
        // Arrange
        var projectId = Guid.NewGuid();
        var taskItem = TaskItem.Create(
            projectId,
            "Test Task",
            "Test Description",
            TaskItemStatus.InProgress,
            Priority.High,
            "John Doe",
            DateTimeOffset.UtcNow.AddDays(7));
        _taskItems.Add(taskItem);

        var command = new CompleteTaskItemCommand(
            Id: taskItem.Id,
            CompletionNote: "Task completed successfully");

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        taskItem.CompletedAt.Should().NotBeNull();
        taskItem.CompletedAt.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(5));
    }

    /// <summary>
    /// Test that CompletionNote is persisted correctly.
    /// </summary>
    [Fact]
    public async Task Handle_ExistingTask_PersistsCompletionNote()
    {
        // Arrange
        var projectId = Guid.NewGuid();
        var taskItem = TaskItem.Create(
            projectId,
            "Test Task",
            "Test Description",
            TaskItemStatus.InProgress,
            Priority.High,
            "John Doe",
            DateTimeOffset.UtcNow.AddDays(7));
        _taskItems.Add(taskItem);

        var completionNote = "Task completed successfully with all requirements met";
        var command = new CompleteTaskItemCommand(
            Id: taskItem.Id,
            CompletionNote: completionNote);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        taskItem.CompletionNote.Should().Be(completionNote);
    }

    /// <summary>
    /// Test that SaveChangesAsync is called exactly once.
    /// </summary>
    [Fact]
    public async Task Handle_ExistingTask_CallsSaveChangesOnce()
    {
        // Arrange
        var projectId = Guid.NewGuid();
        var taskItem = TaskItem.Create(
            projectId,
            "Test Task",
            "Test Description",
            TaskItemStatus.InProgress,
            Priority.High,
            "John Doe",
            DateTimeOffset.UtcNow.AddDays(7));
        _taskItems.Add(taskItem);

        var command = new CompleteTaskItemCommand(
            Id: taskItem.Id,
            CompletionNote: "Task completed successfully");

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _mockContext.Verify(
            c => c.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    /// <summary>
    /// Test that a NotFoundException is thrown when the task does not exist.
    /// </summary>
    [Fact]
    public async Task Handle_NonExistentTask_ThrowsNotFoundException()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();
        var command = new CompleteTaskItemCommand(
            Id: nonExistentId,
            CompletionNote: "Task completed successfully");

        // Act
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage($"TaskItem ({nonExistentId}) was not found.");
    }

    private static Mock<DbSet<T>> CreateMockDbSet<T>(List<T> data) where T : class
    {
        var queryable = data.AsQueryable();
        var mockSet = new Mock<DbSet<T>>();

        mockSet.As<IAsyncEnumerable<T>>()
            .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
            .Returns(new TestAsyncEnumerator<T>(data.GetEnumerator()));

        mockSet.As<IQueryable<T>>()
            .Setup(m => m.Provider)
            .Returns(new TestAsyncQueryProvider<T>(queryable.Provider));

        mockSet.As<IQueryable<T>>().Setup(m => m.Expression).Returns(queryable.Expression);
        mockSet.As<IQueryable<T>>().Setup(m => m.ElementType).Returns(queryable.ElementType);
        mockSet.As<IQueryable<T>>().Setup(m => m.GetEnumerator()).Returns(queryable.GetEnumerator());

        return mockSet;
    }
}
