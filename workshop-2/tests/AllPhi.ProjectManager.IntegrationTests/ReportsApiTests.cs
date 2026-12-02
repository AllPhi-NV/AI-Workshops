using System.Net;
using System.Net.Http.Json;
using AllPhi.ProjectManager.Application.Reports.Queries.GetOverdueByProject;
using AllPhi.ProjectManager.Application.Reports.Queries.GetTasksByStatus;
using AllPhi.ProjectManager.Application.Reports.Queries.GetThroughputByWeek;
using AllPhi.ProjectManager.Domain.Entities;
using AllPhi.ProjectManager.Domain.Enums;
using AllPhi.ProjectManager.Infrastructure.Persistence;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace AllPhi.ProjectManager.IntegrationTests;

/// <summary>
/// Integration tests for the <c>api/reports</c> endpoints. Covers routing, controller wiring,
/// and the serialised response shape — not query correctness, which the handler tests under
/// <c>AllPhi.ProjectManager.UnitTests.Reports</c> already own.
/// </summary>
public class ReportsApiTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    /// <summary>
    /// Initializes a new instance of the <see cref="ReportsApiTests"/> class.
    /// </summary>
    /// <param name="factory">The web application factory.</param>
    public ReportsApiTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
    }

    /// <summary>
    /// Test that GET /api/reports/tasks-by-status returns 200 with a count for a newly added
    /// task's status.
    /// </summary>
    [Fact]
    public async Task GetTasksByStatus_ReturnsOkWithStatusCounts()
    {
        // Arrange
        var project = Project.Create("Reports Api Test Project", null, ProjectStatus.Active, null);
        var task = TaskItem.Create(project.Id, "Reports Api Task", null, TaskItemStatus.Todo, Priority.Medium, null, null);

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            db.Projects.Add(project);
            db.TaskItems.Add(task);
            await db.SaveChangesAsync();
        }

        // Act
        var response = await _client.GetAsync("/api/reports/tasks-by-status");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var counts = await response.Content.ReadFromJsonAsync<List<TasksByStatusDto>>();
        counts.Should().NotBeNull();
        counts!.Should().Contain(c => c.Status == nameof(TaskItemStatus.Todo) && c.Count > 0);
    }

    /// <summary>
    /// Test that GET /api/reports/overdue-by-project returns 200 with the newly added project's
    /// overdue count.
    /// </summary>
    [Fact]
    public async Task GetOverdueByProject_ReturnsOkWithOverdueCounts()
    {
        // Arrange
        var project = Project.Create("Reports Overdue Api Project", null, ProjectStatus.Active, null);
        var task = TaskItem.Create(project.Id, "Reports Overdue Api Task", null, TaskItemStatus.Todo, Priority.Medium, null,
            DateTimeOffset.UtcNow.AddDays(-2));

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            db.Projects.Add(project);
            db.TaskItems.Add(task);
            await db.SaveChangesAsync();
        }

        // Act
        var response = await _client.GetAsync("/api/reports/overdue-by-project");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var counts = await response.Content.ReadFromJsonAsync<List<OverdueByProjectDto>>();
        counts.Should().NotBeNull();
        counts!.Should().Contain(c => c.ProjectId == project.Id && c.ProjectName == "Reports Overdue Api Project" && c.Count == 1);
    }

    /// <summary>
    /// Test that GET /api/reports/throughput-by-week returns exactly 8 zero-filled weekly
    /// entries, with a task completed this week counted in the last (most recent) entry.
    /// </summary>
    [Fact]
    public async Task GetThroughputByWeek_ReturnsEightWeeksWithCurrentWeekCounted()
    {
        // Arrange
        var project = Project.Create("Reports Throughput Api Project", null, ProjectStatus.Active, null);
        var task = TaskItem.Create(project.Id, "Reports Throughput Api Task", null, TaskItemStatus.Todo, Priority.Medium, null, null);
        task.Complete(null);

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            db.Projects.Add(project);
            db.TaskItems.Add(task);
            await db.SaveChangesAsync();
        }

        // Act
        var response = await _client.GetAsync("/api/reports/throughput-by-week");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var weeks = await response.Content.ReadFromJsonAsync<List<ThroughputByWeekDto>>();
        weeks.Should().NotBeNull();
        weeks!.Should().HaveCount(8);
        weeks!.Last().Count.Should().BeGreaterThan(0);
    }
}
