using AllPhi.ProjectManager.Application.Common.Exceptions;
using AllPhi.ProjectManager.Application.Common.Interfaces;
using AllPhi.ProjectManager.Application.Tasks.Commands.UpdateTaskItem;
using AllPhi.ProjectManager.Domain.Entities;
using AllPhi.ProjectManager.Domain.Enums;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace AllPhi.ProjectManager.UnitTests.Tasks;

/// <summary>
/// Unit tests for the <see cref="UpdateTaskItemCommandHandler"/>.
/// </summary>
public class UpdateTaskItemCommandHandlerTests
{
    private readonly Mock<IApplicationDbContext> _mockContext;
    private readonly Mock<DbSet<TaskItem>> _mockTaskItemsDbSet;
    private readonly UpdateTaskItemCommandHandler _handler;
    private readonly List<TaskItem> _taskItems;

    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateTaskItemCommandHandlerTests"/> class.
    /// </summary>
    public UpdateTaskItemCommandHandlerTests()
    {
        _taskItems = new List<TaskItem>();
        _mockTaskItemsDbSet = CreateMockDbSet(_taskItems);
        
        _mockContext = new Mock<IApplicationDbContext>();
        _mockContext.Setup(c => c.TaskItems).Returns(_mockTaskItemsDbSet.Object);
        _mockContext.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        
        _handler = new UpdateTaskItemCommandHandler(_mockContext.Object);
    }

    /// <summary>
    /// Test that existing task fields are updated.
    /// </summary>
    [Fact]
    public async Task Handle_ExistingTask_UpdatesTaskFieldsCorrectly()
    {
        // Arrange
        var projectId = Guid.NewGuid();
        var taskItem = TaskItem.Create(
            projectId,
            "Original Title",
            "Original Description",
            TaskItemStatus.Todo,
            Priority.Low,
            "Original Assignee",
            null);
        _taskItems.Add(taskItem);

        var newDueDate = DateTimeOffset.UtcNow.AddDays(14);
        var command = new UpdateTaskItemCommand(
            Id: taskItem.Id,
            Title: "Updated Title",
            Description: "Updated Description",
            Status: TaskItemStatus.InProgress,
            Priority: Priority.High,
            AssignedTo: "New Assignee",
            DueDate: newDueDate);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        taskItem.Title.Should().Be("Updated Title");
        taskItem.Description.Should().Be("Updated Description");
        taskItem.Status.Should().Be(TaskItemStatus.InProgress);
        taskItem.Priority.Should().Be(Priority.High);
        taskItem.AssignedTo.Should().Be("New Assignee");
        taskItem.DueDate.Should().Be(newDueDate);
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
            TaskItemStatus.Todo,
            Priority.Medium,
            "John Doe",
            null);
        _taskItems.Add(taskItem);

        var command = new UpdateTaskItemCommand(
            Id: taskItem.Id,
            Title: "Updated Title",
            Description: "Updated Description",
            Status: TaskItemStatus.InProgress,
            Priority: Priority.High,
            AssignedTo: "Jane Doe",
            DueDate: DateTimeOffset.UtcNow.AddDays(7));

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
        var command = new UpdateTaskItemCommand(
            Id: nonExistentId,
            Title: "Updated Title",
            Description: "Updated Description",
            Status: TaskItemStatus.InProgress,
            Priority: Priority.High,
            AssignedTo: "Jane Doe",
            DueDate: DateTimeOffset.UtcNow.AddDays(7));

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
