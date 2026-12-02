using AllPhi.ProjectManager.Application.Common.Exceptions;
using AllPhi.ProjectManager.Application.Common.Interfaces;
using AllPhi.ProjectManager.Application.Projects.Commands.DeleteProject;
using AllPhi.ProjectManager.Domain.Entities;
using AllPhi.ProjectManager.Domain.Enums;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace AllPhi.ProjectManager.UnitTests.Projects;

/// <summary>
/// Unit tests for the <see cref="DeleteProjectCommandHandler"/>.
/// </summary>
public class DeleteProjectCommandHandlerTests
{
    private readonly Mock<IApplicationDbContext> _mockContext;
    private readonly Mock<DbSet<Project>> _mockProjectsDbSet;
    private readonly DeleteProjectCommandHandler _handler;
    private readonly List<Project> _projects;

    /// <summary>
    /// Initializes a new instance of the <see cref="DeleteProjectCommandHandlerTests"/> class.
    /// </summary>
    public DeleteProjectCommandHandlerTests()
    {
        _projects = new List<Project>();
        _mockProjectsDbSet = CreateMockDbSet(_projects);
        _mockContext = new Mock<IApplicationDbContext>();
        _mockContext.Setup(c => c.Projects).Returns(_mockProjectsDbSet.Object);
        _mockContext.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        
        _handler = new DeleteProjectCommandHandler(_mockContext.Object);
    }

    /// <summary>
    /// Test that project IsDeleted is set to true.
    /// </summary>
    [Fact]
    public async Task Handle_ExistingProject_SetsIsDeletedToTrue()
    {
        // Arrange
        var project = Project.Create(
            "Test Project",
            "Test Description",
            ProjectStatus.Active,
            DateTimeOffset.UtcNow);
        _projects.Add(project);

        var command = new DeleteProjectCommand(project.Id);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        project.IsDeleted.Should().BeTrue();
    }

    /// <summary>
    /// Test that SaveChangesAsync is called exactly once.
    /// </summary>
    [Fact]
    public async Task Handle_ExistingProject_CallsSaveChangesOnce()
    {
        // Arrange
        var project = Project.Create(
            "Test Project",
            "Test Description",
            ProjectStatus.Active,
            DateTimeOffset.UtcNow);
        _projects.Add(project);

        var command = new DeleteProjectCommand(project.Id);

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
        var nonExistentId = Guid.NewGuid();
        var command = new DeleteProjectCommand(nonExistentId);

        // Act
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage($"Project ({nonExistentId}) was not found.");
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
