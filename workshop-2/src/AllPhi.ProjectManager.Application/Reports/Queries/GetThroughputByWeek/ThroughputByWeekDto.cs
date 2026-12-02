namespace AllPhi.ProjectManager.Application.Reports.Queries.GetThroughputByWeek;

/// <summary>The number of tasks completed in a given ISO week.</summary>
public record ThroughputByWeekDto
{
    /// <summary>Gets the ISO week-numbering year.</summary>
    public required int Year { get; init; }

    /// <summary>Gets the ISO week number within <see cref="Year"/>.</summary>
    public required int Week { get; init; }

    /// <summary>Gets the number of tasks completed during this week. Zero-filled if none.</summary>
    public required int Count { get; init; }
}
