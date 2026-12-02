using AllPhi.ProjectManager.Application.Common.Interfaces;
using AllPhi.ProjectManager.Application.Projects.Commands.CreateProject;
using AllPhi.ProjectManager.Domain.Entities;
using AllPhi.ProjectManager.Domain.Enums;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace AllPhi.ProjectManager.UnitTests.Projects;

/// <summary>
/// Unit tests for the <see cref="CreateProjectCommandHandler"/>.
/// </summary>
public class CreateProjectCommandHandlerTests
{
    private readonly Mock<IApplicationDbContext> _mockContext;
    private readonly Mock<DbSet<Project>> _mockProjectsDbSet;
    private readonly CreateProjectCommandHandler _handler;
    private readonly List<Project> _projects;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateProjectCommandHandlerTests"/> class.
    /// </summary>
    public CreateProjectCommandHandlerTests()
    {
        _projects = new List<Project>();
        _mockProjectsDbSet = CreateMockDbSet(_projects);
        _mockContext = new Mock<IApplicationDbContext>();
        _mockContext.Setup(c => c.Projects).Returns(_mockProjectsDbSet.Object);
        _mockContext.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        
        _handler = new CreateProjectCommandHandler(_mockContext.Object);
    }

    /// <summary>
    /// Test that a valid command creates a project and returns a GUID.
    /// </summary>
    [Fact]
    public async Task Handle_ValidCommand_CreatesProjectAndReturnsGuid()
    {
        // Arrange
        var command = new CreateProjectCommand(
            Name: "Test Project",
            Description: "Test Description",
            Status: ProjectStatus.Active,
            StartDate: DateTimeOffset.UtcNow);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeEmpty();
        _mockProjectsDbSet.Verify(
            m => m.Add(It.IsAny<Project>()),
            Times.Once);
    }

    /// <summary>
    /// Test that the returned GUID is not empty.
    /// </summary>
    [Fact]
    public async Task Handle_ValidCommand_ReturnsNonEmptyGuid()
    {
        // Arrange
        var command = new CreateProjectCommand(
            Name: "Test Project",
            Description: "Test Description",
            Status: ProjectStatus.Active,
            StartDate: DateTimeOffset.UtcNow);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBe(Guid.Empty);
    }

    /// <summary>
    /// Test that SaveChangesAsync is called exactly once.
    /// </summary>
    [Fact]
    public async Task Handle_ValidCommand_CallsSaveChangesOnce()
    {
        // Arrange
        var command = new CreateProjectCommand(
            Name: "Test Project",
            Description: "Test Description",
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
    /// Test that the created project has correct properties.
    /// </summary>
    [Fact]
    public async Task Handle_ValidCommand_CreatedProjectHasCorrectProperties()
    {
        // Arrange
        var startDate = DateTimeOffset.UtcNow;
        var command = new CreateProjectCommand(
            Name: "Test Project",
            Description: "Test Description",
            Status: ProjectStatus.Active,
            StartDate: startDate);

        Project? capturedProject = null;
        _mockProjectsDbSet.Setup(m => m.Add(It.IsAny<Project>()))
            .Callback<Project>(p => capturedProject = p);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        capturedProject.Should().NotBeNull();
        capturedProject!.Name.Should().Be("Test Project");
        capturedProject.Description.Should().Be("Test Description");
        capturedProject.Status.Should().Be(ProjectStatus.Active);
        capturedProject.StartDate.Should().Be(startDate);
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
