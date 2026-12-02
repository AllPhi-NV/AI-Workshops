using System.Data.Common;
using System.Net;
using System.Net.Http.Json;
using AllPhi.ProjectManager.Application.Common.Interfaces;
using AllPhi.ProjectManager.Application.Projects.Commands.CreateProject;
using AllPhi.ProjectManager.Application.Projects.Queries;
using AllPhi.ProjectManager.Domain.Enums;
using AllPhi.ProjectManager.Infrastructure.Persistence;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace AllPhi.ProjectManager.IntegrationTests;

/// <summary>
/// Custom web application factory for integration tests.
/// </summary>
public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private DbConnection? _connection;

    /// <summary>
    /// Configures the web host for testing.
    /// </summary>
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Remove the existing DbContext registration
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));
            if (descriptor != null)
            {
                services.Remove(descriptor);
            }

            var contextDescriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(ApplicationDbContext));
            if (contextDescriptor != null)
            {
                services.Remove(contextDescriptor);
            }

            var iContextDescriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(IApplicationDbContext));
            if (iContextDescriptor != null)
            {
                services.Remove(iContextDescriptor);
            }

            // Create and open the in-memory SQLite connection
            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();

            // Add in-memory database for testing
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlite(_connection);
            });

            // Register IApplicationDbContext as the same instance
            services.AddScoped<IApplicationDbContext>(provider =>
                provider.GetRequiredService<ApplicationDbContext>());
        });

        // This runs AFTER the Program.cs startup code, so we can initialize the DB here
        builder.UseEnvironment("IntegrationTests");
    }

    /// <summary>
    /// Creates the host for the web application factory.
    /// </summary>
    protected override IHost CreateHost(IHostBuilder builder)
    {
        var host = base.CreateHost(builder);

        // Initialize the database after the host is created but before requests are made
        using var scope = host.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        db.Database.EnsureCreated();

        return host;
    }

    /// <summary>
    /// Disposes the factory and closes the database connection.
    /// </summary>
    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            _connection?.Close();
            _connection?.Dispose();
        }
    }
}

/// <summary>
/// Integration tests for the Projects API endpoints.
/// </summary>
public class ProjectsApiTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    /// <summary>
    /// Initializes a new instance of the <see cref="ProjectsApiTests"/> class.
    /// </summary>
    /// <param name="factory">The web application factory.</param>
    public ProjectsApiTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
    }

    /// <summary>
    /// Test that GET /api/projects returns 200 with at least one project from seed data.
    /// </summary>
    [Fact]
    public async Task GetProjects_ReturnsOkWithSeedData()
    {
        // Act
        var response = await _client.GetAsync("/api/projects");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var projects = await response.Content.ReadFromJsonAsync<List<ProjectDto>>();
        projects.Should().NotBeNull();
        projects.Should().NotBeEmpty();
    }

    /// <summary>
    /// Test that POST /api/projects with valid body returns 201 and a GUID.
    /// </summary>
    [Fact]
    public async Task CreateProject_WithValidBody_ReturnsCreatedWithGuid()
    {
        // Arrange
        var command = new CreateProjectCommand(
            Name: "Integration Test Project",
            Description: "Created from integration test",
            Status: ProjectStatus.Active,
            StartDate: DateTimeOffset.UtcNow);

        // Act
        var response = await _client.PostAsJsonAsync("/api/projects", command);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        response.Headers.Location.Should().NotBeNull();

        var projectId = await response.Content.ReadFromJsonAsync<Guid>();
        projectId.Should().NotBeEmpty();
    }

    /// <summary>
    /// Test that POST /api/projects with missing Name returns 400 with field errors.
    /// </summary>
    [Fact]
    public async Task CreateProject_WithMissingName_ReturnsBadRequestWithFieldErrors()
    {
        // Arrange
        var invalidCommand = new CreateProjectCommand(
            Name: string.Empty,  // Invalid: empty name
            Description: "Test Description",
            Status: ProjectStatus.Active,
            StartDate: DateTimeOffset.UtcNow);

        // Act
        var response = await _client.PostAsJsonAsync("/api/projects", invalidCommand);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var content = await response.Content.ReadAsStringAsync();
        content.Should().NotBeEmpty();
        content.Should().Contain("Name");
    }

    /// <summary>
    /// Test that GET /api/projects/{id} returns 404 for a non-existent GUID.
    /// </summary>
    [Fact]
    public async Task GetProject_WithNonExistentId_ReturnsNotFound()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var response = await _client.GetAsync($"/api/projects/{nonExistentId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
