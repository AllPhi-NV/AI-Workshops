using AllPhi.ProjectManager.Application.Common.Exceptions;
using AllPhi.ProjectManager.Application.Common.Interfaces;
using AllPhi.ProjectManager.Application.Tasks.Commands.CreateTaskItem;
using AllPhi.ProjectManager.Domain.Entities;
using AllPhi.ProjectManager.Domain.Enums;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace AllPhi.ProjectManager.UnitTests.Tasks;

/// <summary>
/// Unit tests for the <see cref="CreateTaskItemCommandHandler"/>.
/// </summary>
public class CreateTaskItemCommandHandlerTests
{
    private readonly Mock<IApplicationDbContext> _mockContext;
    private readonly Mock<DbSet<Project>> _mockProjectsDbSet;
    private readonly Mock<DbSet<TaskItem>> _mockTaskItemsDbSet;
    private readonly CreateTaskItemCommandHandler _handler;
    private readonly List<Project> _projects;
    private readonly List<TaskItem> _taskItems;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateTaskItemCommandHandlerTests"/> class.
    /// </summary>
    public CreateTaskItemCommandHandlerTests()
    {
        _projects = new List<Project>();
        _taskItems = new List<TaskItem>();
        _mockProjectsDbSet = CreateMockDbSet(_projects);
        _mockTaskItemsDbSet = CreateMockDbSet(_taskItems);
        
        _mockContext = new Mock<IApplicationDbContext>();
        _mockContext.Setup(c => c.Projects).Returns(_mockProjectsDbSet.Object);
        _mockContext.Setup(c => c.TaskItems).Returns(_mockTaskItemsDbSet.Object);
        _mockContext.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        
        _handler = new CreateTaskItemCommandHandler(_mockContext.Object);
    }

    /// <summary>
    /// Test that a valid command creates a task and returns a GUID.
    /// </summary>
    [Fact]
    public async Task Handle_ValidCommand_CreatesTaskAndReturnsGuid()
    {
        // Arrange
        var project = Project.Create(
            "Test Project",
            "Test Description",
            ProjectStatus.Active,
            DateTimeOffset.UtcNow);
        _projects.Add(project);

        var command = new CreateTaskItemCommand(
            ProjectId: project.Id,
            Title: "Test Task",
            Description: "Test Task Description",
            Status: TaskItemStatus.Todo,
            Priority: Priority.High,
            AssignedTo: "John Doe",
            DueDate: DateTimeOffset.UtcNow.AddDays(7));

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeEmpty();
        _mockTaskItemsDbSet.Verify(
            m => m.Add(It.IsAny<TaskItem>()),
            Times.Once);
    }

    /// <summary>
    /// Test that SaveChangesAsync is called exactly once.
    /// </summary>
    [Fact]
    public async Task Handle_ValidCommand_CallsSaveChangesOnce()
    {
        // Arrange
        var project = Project.Create(
            "Test Project",
            "Test Description",
            ProjectStatus.Active,
            DateTimeOffset.UtcNow);
        _projects.Add(project);

        var command = new CreateTaskItemCommand(
            ProjectId: project.Id,
            Title: "Test Task",
            Description: "Test Task Description",
            Status: TaskItemStatus.Todo,
            Priority: Priority.High,
            AssignedTo: "John Doe",
            DueDate: DateTimeOffset.UtcNow.AddDays(7));

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _mockContext.Verify(
            c => c.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    /// <summary>
    /// Test that a NotFoundException is thrown when the project does not exist.
    /// </summary>
    [Fact]
    public async Task Handle_NonExistentProject_ThrowsNotFoundException()
    {
        // Arrange
        var nonExistentProjectId = Guid.NewGuid();
        var command = new CreateTaskItemCommand(
            ProjectId: nonExistentProjectId,
            Title: "Test Task",
            Description: "Test Task Description",
            Status: TaskItemStatus.Todo,
            Priority: Priority.High,
            AssignedTo: "John Doe",
            DueDate: DateTimeOffset.UtcNow.AddDays(7));

        // Act
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage($"Project ({nonExistentProjectId}) was not found.");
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
