namespace SportInMe.ApiContracts.Coach;

public sealed class SportsmanDto
{
    public UserSummaryDto User { get; set; } = new();
    public UserSummaryDto[] Trainers { get; set; } = [];
    public string? LastPlannedWorkoutDate { get; set; }
    public long PlannedSeconds { get; set; }
    public long FactSeconds { get; set; }
    public int WorkoutCount { get; set; }
}
