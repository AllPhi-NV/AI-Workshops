using AllPhi.ProjectManager.Domain.Entities;
using AllPhi.ProjectManager.Domain.Enums;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace AllPhi.ProjectManager.UnitTests.Common;

/// <summary>
/// Smoke tests proving the <see cref="SqliteContextFixture"/> performs real SQL translation
/// rather than LINQ-to-objects, and that its schema and seed data match the EF model.
/// </summary>
public class SqliteContextFixtureTests : IDisposable
{
    private readonly SqliteContextFixture _fixture = new();

    /// <summary>
    /// Test that the seeded projects from <c>SeedData</c> are present via EnsureCreated.
    /// </summary>
    [Fact]
    public async Task Context_OnCreation_ContainsSeedData()
    {
        // Act
        var projectCount = await _fixture.Context.Projects.CountAsync();

        // Assert
        projectCount.Should().Be(3);
    }

    /// <summary>
    /// Test that an entity added and saved can be queried back through a real SQL round-trip.
    /// </summary>
    [Fact]
    public async Task Context_AddAndQuery_RoundTripsThroughRealSql()
    {
        // Arrange
        var project = Project.Create("Fixture Test Project", "Description", ProjectStatus.Active, DateTimeOffset.UtcNow);
        _fixture.Context.Projects.Add(project);
        await _fixture.Context.SaveChangesAsync();

        // Act
        var found = await _fixture.Context.Projects
            .Where(p => p.Name == "Fixture Test Project")
            .FirstOrDefaultAsync();

        // Assert
        found.Should().NotBeNull();
        found!.Id.Should().Be(project.Id);
    }

    /// <summary>
    /// Test that an expression SQLite cannot translate fails the query instead of silently
    /// falling back to in-memory evaluation. This is the whole point of using a real provider.
    /// </summary>
    [Fact]
    public async Task Context_UntranslatableExpression_ThrowsInsteadOfSilentlyEvaluatingInMemory()
    {
        // Act
        var act = () => _fixture.Context.TaskItems
            .Where(t => t.DueDate.HasValue && (DateTimeOffset.UtcNow - t.DueDate.Value).TotalDays > 7)
            .ToListAsync();

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>();
    }

    /// <summary>
    /// Disposes the underlying SQLite fixture.
    /// </summary>
    public void Dispose() => _fixture.Dispose();
}
