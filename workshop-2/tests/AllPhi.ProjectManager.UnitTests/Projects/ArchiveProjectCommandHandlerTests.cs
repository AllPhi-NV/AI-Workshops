using AllPhi.ProjectManager.Application.Common.Exceptions;
using AllPhi.ProjectManager.Application.Projects.Commands.ArchiveProject;
using AllPhi.ProjectManager.Domain.Entities;
using AllPhi.ProjectManager.Domain.Enums;
using AllPhi.ProjectManager.UnitTests.Common;
using FluentAssertions;
using Xunit;

namespace AllPhi.ProjectManager.UnitTests.Projects;

/// <summary>
/// Unit tests for the <see cref="ArchiveProjectCommandHandler"/>.
/// Uses <see cref="SqliteContextFixture"/> because the handler loads the project with
/// <c>Include(p => p.Tasks)</c>, which a mocked <c>DbSet</c> cannot populate.
/// </summary>
public class ArchiveProjectCommandHandlerTests : IDisposable
{
    private readonly SqliteContextFixture _fixture = new();
    private readonly ArchiveProjectCommandHandler _handler;

    /// <summary>
    /// Initializes a new instance of the <see cref="ArchiveProjectCommandHandlerTests"/> class.
    /// </summary>
    public ArchiveProjectCommandHandlerTests()
    {
        _handler = new ArchiveProjectCommandHandler(_fixture.Context);
    }

    /// <summary>
    /// Test that archiving an active project sets its status to Archived.
    /// </summary>
    [Fact]
    public async Task Handle_ActiveProject_SetsStatusToArchived()
    {
        // Arrange
        var project = Project.Create("Test Project", "Description", ProjectStatus.Active, DateTimeOffset.UtcNow);
        _fixture.Context.Projects.Add(project);
        await _fixture.Context.SaveChangesAsync();

        // Act
        await _handler.Handle(new ArchiveProjectCommand(project.Id), CancellationToken.None);

        // Assert
        var reloaded = await _fixture.Context.Projects.FindAsync(project.Id);
        reloaded!.Status.Should().Be(ProjectStatus.Archived);
    }

    /// <summary>
    /// Test that archiving an already-archived project throws InvalidOperationException.
    /// </summary>
    [Fact]
    public async Task Handle_AlreadyArchivedProject_ThrowsInvalidOperationException()
    {
        // Arrange
        var project = Project.Create("Test Project", "Description", ProjectStatus.Active, DateTimeOffset.UtcNow);
        project.Archive();
        _fixture.Context.Projects.Add(project);
        await _fixture.Context.SaveChangesAsync();

        // Act
        var act = () => _handler.Handle(new ArchiveProjectCommand(project.Id), CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>();
    }

    /// <summary>
    /// Test that archiving a non-existent project throws NotFoundException.
    /// </summary>
    [Fact]
    public async Task Handle_ProjectNotFound_ThrowsNotFoundException()
    {
        // Act
        var act = () => _handler.Handle(new ArchiveProjectCommand(Guid.NewGuid()), CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>();
    }

    /// <summary>
    /// Disposes the underlying SQLite fixture.
    /// </summary>
    public void Dispose() => _fixture.Dispose();
}
