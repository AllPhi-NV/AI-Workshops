using System.Net;
using System.Net.Http.Json;
using AllPhi.ProjectManager.Application.Tasks.Queries.GetOverdueTasks;
using AllPhi.ProjectManager.Domain.Entities;
using AllPhi.ProjectManager.Domain.Enums;
using AllPhi.ProjectManager.Infrastructure.Persistence;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace AllPhi.ProjectManager.IntegrationTests;

/// <summary>
/// Integration tests for <c>GET /api/tasks/overdue</c>. Covers routing, controller wiring, and
/// the serialised response shape — not query correctness, which
/// <see cref="AllPhi.ProjectManager.UnitTests.Tasks.GetOverdueTasksQueryHandlerTests"/> already owns.
/// </summary>
public class OverdueTasksApiTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    /// <summary>
    /// Initializes a new instance of the <see cref="OverdueTasksApiTests"/> class.
    /// </summary>
    /// <param name="factory">The web application factory.</param>
    public OverdueTasksApiTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
    }

    /// <summary>
    /// Test that GET /api/tasks/overdue returns 200 with ProjectName and DaysOverdue populated.
    /// </summary>
    [Fact]
    public async Task GetOverdueTasks_ReturnsOkWithProjectNameAndDaysOverdue()
    {
        // Arrange
        var project = Project.Create("Overdue Api Test Project", null, ProjectStatus.Active, null);
        var task = TaskItem.Create(project.Id, "Overdue Api Task", null, TaskItemStatus.Todo, Priority.Medium, null,
            DateTimeOffset.UtcNow.AddDays(-4));

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            db.Projects.Add(project);
            db.TaskItems.Add(task);
            await db.SaveChangesAsync();
        }

        // Act
        var response = await _client.GetAsync("/api/tasks/overdue");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var overdueTasks = await response.Content.ReadFromJsonAsync<List<OverdueTaskDto>>();
        overdueTasks.Should().NotBeNull();

        var found = overdueTasks!.Single(t => t.Id == task.Id);
        found.ProjectName.Should().Be("Overdue Api Test Project");
        found.DaysOverdue.Should().Be(4);
    }
}
