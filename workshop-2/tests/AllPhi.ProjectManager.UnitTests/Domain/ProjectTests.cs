using AllPhi.ProjectManager.Domain.Entities;
using AllPhi.ProjectManager.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace AllPhi.ProjectManager.UnitTests.Domain;

/// <summary>
/// Unit tests for the <see cref="Project"/> entity's archive/unarchive behaviour.
/// </summary>
public class ProjectTests
{
    /// <summary>
    /// Test that archiving an active project sets its status to Archived.
    /// </summary>
    [Fact]
    public void Archive_ActiveProject_SetsStatusToArchived()
    {
        // Arrange
        var project = Project.Create("Test Project", "Description", ProjectStatus.Active, DateTimeOffset.UtcNow);

        // Act
        project.Archive();

        // Assert
        project.Status.Should().Be(ProjectStatus.Archived);
    }

    /// <summary>
    /// Test that archiving an active project updates the UpdatedAt timestamp.
    /// </summary>
    [Fact]
    public void Archive_ActiveProject_UpdatesUpdatedAt()
    {
        // Arrange
        var project = Project.Create("Test Project", "Description", ProjectStatus.Active, DateTimeOffset.UtcNow);
        var beforeArchive = project.UpdatedAt;

        // Act
        project.Archive();

        // Assert
        project.UpdatedAt.Should().BeOnOrAfter(beforeArchive);
    }

    /// <summary>
    /// Test that archiving an already-archived project throws InvalidOperationException.
    /// </summary>
    [Fact]
    public void Archive_AlreadyArchivedProject_ThrowsInvalidOperationException()
    {
        // Arrange
        var project = Project.Create("Test Project", "Description", ProjectStatus.Active, DateTimeOffset.UtcNow);
        project.Archive();

        // Act
        var act = () => project.Archive();

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("Project is already archived.");
    }

    /// <summary>
    /// Test that unarchiving an archived project restores it to Active status.
    /// </summary>
    [Fact]
    public void Unarchive_ArchivedProject_SetsStatusToActive()
    {
        // Arrange
        var project = Project.Create("Test Project", "Description", ProjectStatus.Active, DateTimeOffset.UtcNow);
        project.Archive();

        // Act
        project.Unarchive();

        // Assert
        project.Status.Should().Be(ProjectStatus.Active);
    }

    /// <summary>
    /// Test that unarchiving a project that is not archived throws InvalidOperationException.
    /// </summary>
    [Theory]
    [InlineData(ProjectStatus.Draft)]
    [InlineData(ProjectStatus.Active)]
    [InlineData(ProjectStatus.Completed)]
    public void Unarchive_NotArchivedProject_ThrowsInvalidOperationException(ProjectStatus status)
    {
        // Arrange
        var project = Project.Create("Test Project", "Description", status, DateTimeOffset.UtcNow);

        // Act
        var act = () => project.Unarchive();

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("Only archived projects can be unarchived.");
    }
}
