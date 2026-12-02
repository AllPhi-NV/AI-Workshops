using AllPhi.ProjectManager.Application.Projects.Commands.ArchiveProject;
using AllPhi.ProjectManager.Application.Projects.Commands.CreateProject;
using AllPhi.ProjectManager.Application.Projects.Commands.DeleteProject;
using AllPhi.ProjectManager.Application.Projects.Commands.UnarchiveProject;
using AllPhi.ProjectManager.Application.Projects.Commands.UpdateProject;
using AllPhi.ProjectManager.Application.Projects.Queries;
using AllPhi.ProjectManager.Application.Projects.Queries.GetProjectById;
using AllPhi.ProjectManager.Application.Projects.Queries.ListProjects;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AllPhi.ProjectManager.Api.Controllers;

/// <summary>
/// API controller for managing projects.
/// </summary>
[ApiController]
[Route("api/projects")]
public class ProjectsController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>
    /// Initializes a new instance of the <see cref="ProjectsController"/> class.
    /// </summary>
    /// <param name="mediator">The MediatR instance for dispatching commands and queries.</param>
    public ProjectsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Retrieves a list of all projects.
    /// </summary>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>A list of projects.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(List<ProjectDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListProjects(CancellationToken cancellationToken)
    {
        var query = new ListProjectsQuery();
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Retrieves a specific project by its identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the project.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>The project details.</returns>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ProjectDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProject(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetProjectByIdQuery(id);
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Creates a new project.
    /// </summary>
    /// <param name="command">The command containing the project details.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>The identifier of the created project.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateProject([FromBody] CreateProjectCommand command, CancellationToken cancellationToken)
    {
        var id = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetProject), new { id }, id);
    }

    /// <summary>
    /// Updates an existing project.
    /// </summary>
    /// <param name="id">The unique identifier of the project to update.</param>
    /// <param name="command">The command containing the updated project details.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>No content on success.</returns>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateProject(Guid id, [FromBody] UpdateProjectCommand command, CancellationToken cancellationToken)
    {
        if (id != command.Id)
        {
            return BadRequest(new { error = "Route ID does not match command ID." });
        }

        await _mediator.Send(command, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Deletes a project (soft delete).
    /// </summary>
    /// <param name="id">The unique identifier of the project to delete.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>No content on success.</returns>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteProject(Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteProjectCommand(id);
        await _mediator.Send(command, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Archives a project and all of its open tasks.
    /// </summary>
    /// <param name="id">The project ID.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>No content on success.</returns>
    [HttpPost("{id:guid}/archive")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ArchiveProject(Guid id, CancellationToken cancellationToken)
    {
        await _mediator.Send(new ArchiveProjectCommand(id), cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Restores an archived project to Active status.
    /// </summary>
    /// <param name="id">The project ID.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>No content on success.</returns>
    [HttpPost("{id:guid}/unarchive")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UnarchiveProject(Guid id, CancellationToken cancellationToken)
    {
        await _mediator.Send(new UnarchiveProjectCommand(id), cancellationToken);
        return NoContent();
    }
}
