using MediatR;

namespace AllPhi.ProjectManager.Application.Tasks.Queries.GetOverdueTasks;

/// <summary>
/// Returns all task items across all projects that are overdue.
/// A task is overdue if its <c>DueDate</c> is in the past and its status
/// is <see cref="AllPhi.ProjectManager.Domain.Enums.TaskItemStatus.Todo"/> or
/// <see cref="AllPhi.ProjectManager.Domain.Enums.TaskItemStatus.InProgress"/>.
/// </summary>
public record GetOverdueTasksQuery : IRequest<List<OverdueTaskDto>>;
