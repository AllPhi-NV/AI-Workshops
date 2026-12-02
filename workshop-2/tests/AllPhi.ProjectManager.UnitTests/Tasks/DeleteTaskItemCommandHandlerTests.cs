using AllPhi.ProjectManager.Application.Common.Exceptions;
using AllPhi.ProjectManager.Application.Common.Interfaces;
using AllPhi.ProjectManager.Application.Tasks.Commands.DeleteTaskItem;
using AllPhi.ProjectManager.Domain.Entities;
using AllPhi.ProjectManager.Domain.Enums;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace AllPhi.ProjectManager.UnitTests.Tasks;

/// <summary>
/// Unit tests for the <see cref="DeleteTaskItemCommandHandler"/>.
/// </summary>
public class DeleteTaskItemCommandHandlerTests
{
    private readonly Mock<IApplicationDbContext> _mockContext;
    private readonly Mock<DbSet<TaskItem>> _mockTaskItemsDbSet;
    private readonly DeleteTaskItemCommandHandler _handler;
    private readonly List<TaskItem> _taskItems;

    /// <summary>
    /// Initializes a new instance of the <see cref="DeleteTaskItemCommandHandlerTests"/> class.
    /// </summary>
    public DeleteTaskItemCommandHandlerTests()
    {
        _taskItems = new List<TaskItem>();
        _mockTaskItemsDbSet = CreateMockDbSet(_taskItems);
        _mockContext = new Mock<IApplicationDbContext>();
        _mockContext.Setup(c => c.TaskItems).Returns(_mockTaskItemsDbSet.Object);
        _mockContext.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _handler = new DeleteTaskItemCommandHandler(_mockContext.Object);
    }

    /// <summary>
    /// Test that task item IsDeleted is set to true.
    /// </summary>
    [Fact]
    public async Task Handle_ExistingTask_SetsIsDeletedToTrue()
    {
        // Arrange
        var task = TaskItem.Create(Guid.NewGuid(), "Test Task", null, TaskItemStatus.Todo, Priority.Medium, null, null);
        _taskItems.Add(task);

        var command = new DeleteTaskItemCommand(task.Id);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        task.IsDeleted.Should().BeTrue();
    }

    /// <summary>
    /// Test that a NotFoundException is thrown when the task item does not exist.
    /// </summary>
    [Fact]
    public async Task Handle_NonExistentTask_ThrowsNotFoundException()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();
        var command = new DeleteTaskItemCommand(nonExistentId);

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
