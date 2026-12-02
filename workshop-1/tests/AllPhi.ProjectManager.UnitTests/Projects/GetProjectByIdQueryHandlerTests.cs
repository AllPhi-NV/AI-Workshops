using AllPhi.ProjectManager.Application.Common.Exceptions;
using AllPhi.ProjectManager.Application.Common.Interfaces;
using AllPhi.ProjectManager.Application.Projects.Queries;
using AllPhi.ProjectManager.Application.Projects.Queries.GetProjectById;
using AllPhi.ProjectManager.Domain.Entities;
using AllPhi.ProjectManager.Domain.Enums;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace AllPhi.ProjectManager.UnitTests.Projects;

/// <summary>
/// Unit tests for the <see cref="GetProjectByIdQueryHandler"/>.
/// </summary>
public class GetProjectByIdQueryHandlerTests
{
    private readonly Mock<IApplicationDbContext> _mockContext;
    private readonly Mock<DbSet<Project>> _mockProjectsDbSet;
    private readonly GetProjectByIdQueryHandler _handler;
    private readonly List<Project> _projects;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetProjectByIdQueryHandlerTests"/> class.
    /// </summary>
    public GetProjectByIdQueryHandlerTests()
    {
        _projects = new List<Project>();
        _mockProjectsDbSet = CreateMockDbSet(_projects);
        _mockContext = new Mock<IApplicationDbContext>();
        _mockContext.Setup(c => c.Projects).Returns(_mockProjectsDbSet.Object);
        
        _handler = new GetProjectByIdQueryHandler(_mockContext.Object);
    }

    /// <summary>
    /// Test that returns ProjectDetailDto with correct fields.
    /// </summary>
    [Fact]
    public async Task Handle_ExistingProject_ReturnsProjectDetailDtoWithCorrectFields()
    {
        // Arrange
        var startDate = DateTimeOffset.UtcNow.AddDays(-10);
        var project = Project.Create(
            "Test Project",
            "Test Description",
            ProjectStatus.Active,
            startDate);
        _projects.Add(project);

        var query = new GetProjectByIdQuery(project.Id);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(project.Id);
        result.Name.Should().Be("Test Project");
        result.Description.Should().Be("Test Description");
        result.Status.Should().Be("Active");
        result.StartDate.Should().Be(startDate);
        result.CreatedAt.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(5));
        result.Tasks.Should().NotBeNull();
        result.Tasks.Should().BeEmpty();
    }

    /// <summary>
    /// Test that a NotFoundException is thrown when the project does not exist.
    /// </summary>
    [Fact]
    public async Task Handle_NonExistentProject_ThrowsNotFoundException()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();
        var query = new GetProjectByIdQuery(nonExistentId);

        // Act
        var act = () => _handler.Handle(query, CancellationToken.None);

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
