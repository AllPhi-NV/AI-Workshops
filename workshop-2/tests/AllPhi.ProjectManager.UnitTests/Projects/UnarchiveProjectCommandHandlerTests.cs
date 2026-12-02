using AllPhi.ProjectManager.Application.Common.Exceptions;
using AllPhi.ProjectManager.Application.Projects.Commands.UnarchiveProject;
using AllPhi.ProjectManager.Domain.Entities;
using AllPhi.ProjectManager.Domain.Enums;
using AllPhi.ProjectManager.UnitTests.Common;
using FluentAssertions;
using Xunit;

namespace AllPhi.ProjectManager.UnitTests.Projects;

/// <summary>
/// Unit tests for the <see cref="UnarchiveProjectCommandHandler"/>.
/// Uses <see cref="SqliteContextFixture"/> for consistency with the rest of the archive slice,
/// even though this handler does not need <c>Include</c>.
/// </summary>
public class UnarchiveProjectCommandHandlerTests : IDisposable
{
    private readonly SqliteContextFixture _fixture = new();
    private readonly UnarchiveProjectCommandHandler _handler;

    /// <summary>
    /// Initializes a new instance of the <see cref="UnarchiveProjectCommandHandlerTests"/> class.
    /// </summary>
    public UnarchiveProjectCommandHandlerTests()
    {
        _handler = new UnarchiveProjectCommandHandler(_fixture.Context);
    }

    /// <summary>
    /// Test that unarchiving an archived project restores it to Active status.
    /// </summary>
    [Fact]
    public async Task Handle_ArchivedProject_SetsStatusToActive()
    {
        // Arrange
        var project = Project.Create("Test Project", "Description", ProjectStatus.Active, DateTimeOffset.UtcNow);
        project.Archive();
        _fixture.Context.Projects.Add(project);
        await _fixture.Context.SaveChangesAsync();

        // Act
        await _handler.Handle(new UnarchiveProjectCommand(project.Id), CancellationToken.None);

        // Assert
        var reloaded = await _fixture.Context.Projects.FindAsync(project.Id);
        reloaded!.Status.Should().Be(ProjectStatus.Active);
    }

    /// <summary>
    /// Test that unarchiving a project that is not archived throws InvalidOperationException.
    /// </summary>
    [Fact]
    public async Task Handle_NotArchivedProject_ThrowsInvalidOperationException()
    {
        // Arrange
        var project = Project.Create("Test Project", "Description", ProjectStatus.Active, DateTimeOffset.UtcNow);
        _fixture.Context.Projects.Add(project);
        await _fixture.Context.SaveChangesAsync();

        // Act
        var act = () => _handler.Handle(new UnarchiveProjectCommand(project.Id), CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>();
    }

    /// <summary>
    /// Test that unarchiving a non-existent project throws NotFoundException.
    /// </summary>
    [Fact]
    public async Task Handle_ProjectNotFound_ThrowsNotFoundException()
    {
        // Act
        var act = () => _handler.Handle(new UnarchiveProjectCommand(Guid.NewGuid()), CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>();
    }

    /// <summary>
    /// Disposes the underlying SQLite fixture.
    /// </summary>
    public void Dispose() => _fixture.Dispose();
}
