using AllPhi.ProjectManager.Application.Projects.Queries.ListProjects;
using AllPhi.ProjectManager.Domain.Entities;
using AllPhi.ProjectManager.Domain.Enums;
using AllPhi.ProjectManager.UnitTests.Common;
using FluentAssertions;
using Xunit;

namespace AllPhi.ProjectManager.UnitTests.Projects;

/// <summary>
/// Unit tests for the <see cref="ListProjectsQueryHandler"/>.
/// Uses <see cref="SqliteContextFixture"/> because the archived-project filter and ordering
/// must be proven against a real query translation, not LINQ-to-objects.
/// </summary>
public class ListProjectsQueryHandlerTests : IDisposable
{
    private readonly SqliteContextFixture _fixture = new();
    private readonly ListProjectsQueryHandler _handler;

    /// <summary>
    /// Initializes a new instance of the <see cref="ListProjectsQueryHandlerTests"/> class.
    /// </summary>
    public ListProjectsQueryHandlerTests()
    {
        _handler = new ListProjectsQueryHandler(_fixture.Context);
    }

    /// <summary>
    /// Test that an archived project is excluded from the default list.
    /// </summary>
    [Fact]
    public async Task Handle_ArchivedProject_IsExcluded()
    {
        // Arrange
        var archived = Project.Create("Archived Project", null, ProjectStatus.Active, null);
        archived.Archive();
        var active = Project.Create("Active Project", null, ProjectStatus.Active, null);
        _fixture.Context.Projects.AddRange(archived, active);
        await _fixture.Context.SaveChangesAsync();

        // Act
        var result = await _handler.Handle(new ListProjectsQuery(), CancellationToken.None);

        // Assert
        result.Should().NotContain(p => p.Id == archived.Id);
        result.Should().Contain(p => p.Id == active.Id);
    }

    /// <summary>
    /// Test that projects are ordered by creation date descending.
    /// </summary>
    [Fact]
    public async Task Handle_MultipleProjects_OrdersByCreatedAtDescending()
    {
        // Arrange
        var older = Project.Create("Older Project", null, ProjectStatus.Active, null);
        await Task.Delay(10);
        var newer = Project.Create("Newer Project", null, ProjectStatus.Active, null);
        _fixture.Context.Projects.AddRange(older, newer);
        await _fixture.Context.SaveChangesAsync();

        // Act
        var result = await _handler.Handle(new ListProjectsQuery(), CancellationToken.None);

        // Assert
        var indexOfNewer = result.FindIndex(p => p.Id == newer.Id);
        var indexOfOlder = result.FindIndex(p => p.Id == older.Id);
        indexOfNewer.Should().BeLessThan(indexOfOlder);
    }

    /// <summary>
    /// Disposes the underlying SQLite fixture.
    /// </summary>
    public void Dispose() => _fixture.Dispose();
}
