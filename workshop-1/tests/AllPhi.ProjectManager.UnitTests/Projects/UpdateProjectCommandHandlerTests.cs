using AllPhi.ProjectManager.Application.Common.Exceptions;
using AllPhi.ProjectManager.Application.Common.Interfaces;
using AllPhi.ProjectManager.Application.Projects.Commands.UpdateProject;
using AllPhi.ProjectManager.Domain.Entities;
using AllPhi.ProjectManager.Domain.Enums;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace AllPhi.ProjectManager.UnitTests.Projects;

/// <summary>
/// Unit tests for the <see cref="UpdateProjectCommandHandler"/>.
/// </summary>
public class UpdateProjectCommandHandlerTests
{
    private readonly Mock<IApplicationDbContext> _mockContext;
    private readonly Mock<DbSet<Project>> _mockProjectsDbSet;
    private readonly UpdateProjectCommandHandler _handler;
    private readonly List<Project> _projects;

    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateProjectCommandHandlerTests"/> class.
    /// </summary>
    public UpdateProjectCommandHandlerTests()
    {
        _projects = new List<Project>();
        _mockProjectsDbSet = CreateMockDbSet(_projects);
        _mockContext = new Mock<IApplicationDbContext>();
        _mockContext.Setup(c => c.Projects).Returns(_mockProjectsDbSet.Object);
        _mockContext.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        
        _handler = new UpdateProjectCommandHandler(_mockContext.Object);
    }

    /// <summary>
    /// Test that an existing project is updated with new values.
    /// </summary>
    [Fact]
    public async Task Handle_ExistingProject_UpdatesProjectWithNewValues()
    {
        // Arrange
        var project = Project.Create(
            "Original Name",
            "Original Description",
            ProjectStatus.Draft,
            null);
        _projects.Add(project);

        var newStartDate = DateTimeOffset.UtcNow.AddDays(7);
        var command = new UpdateProjectCommand(
            Id: project.Id,
            Name: "Updated Name",
            Description: "Updated Description",
            Status: ProjectStatus.Active,
            StartDate: newStartDate);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        project.Name.Should().Be("Updated Name");
        project.Description.Should().Be("Updated Description");
        project.Status.Should().Be(ProjectStatus.Active);
        project.StartDate.Should().Be(newStartDate);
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
            ProjectStatus.Draft,
            null);
        _projects.Add(project);

        var command = new UpdateProjectCommand(
            Id: project.Id,
            Name: "Updated Name",
            Description: "Updated Description",
            Status: ProjectStatus.Active,
            StartDate: DateTimeOffset.UtcNow);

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
        var command = new UpdateProjectCommand(
            Id: nonExistentId,
            Name: "Updated Name",
            Description: "Updated Description",
            Status: ProjectStatus.Active,
            StartDate: DateTimeOffset.UtcNow);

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
