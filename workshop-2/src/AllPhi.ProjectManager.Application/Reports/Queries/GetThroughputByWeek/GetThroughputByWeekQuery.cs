using MediatR;

namespace AllPhi.ProjectManager.Application.Reports.Queries.GetThroughputByWeek;

/// <summary>
/// Queries the count of tasks completed per ISO week over the trailing 8 ISO weeks, including
/// the current week.
/// </summary>
public record GetThroughputByWeekQuery : IRequest<List<ThroughputByWeekDto>>;
