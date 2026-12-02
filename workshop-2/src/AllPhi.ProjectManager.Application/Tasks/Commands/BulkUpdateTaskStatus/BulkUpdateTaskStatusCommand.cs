using AllPhi.ProjectManager.Domain.Enums;
using MediatR;

namespace AllPhi.ProjectManager.Application.Tasks.Commands.BulkUpdateTaskStatus;

/// <summary>
/// Updates the status of multiple task items in a single operation.
/// Task IDs that do not exist are silently ignored — this is a deliberate design choice
/// for bulk operations where partial success is acceptable. See ADR arch-005.
/// </summary>
/// <param name="TaskIds">The IDs of the tasks to update. Must contain at least one entry.</param>
/// <param name="NewStatus">The status to apply to all matched tasks.</param>
public record BulkUpdateTaskStatusCommand(
    IReadOnlyList<Guid> TaskIds,
    TaskItemStatus NewStatus) : IRequest<BulkUpdateTaskStatusResult>;
