namespace SportInMe.Core.Entities;

public sealed class WorkoutActivityItem
{
    public Guid Id { get; set; }
    public Guid WorkoutSessionId { get; set; }
    public int SortOrder { get; set; }
    public int ActivityId { get; set; }
    public int? ActivityPlaceId { get; set; }
    public string? PlaceTitle { get; set; }
    public long ValuePlanMeters { get; set; }
    public long ValueFactMeters { get; set; }
    public int DurationPlanSeconds { get; set; }
    public int DurationFactSeconds { get; set; }
    public WorkoutSession Session { get; set; } = null!;
    public Activity Activity { get; set; } = null!;
    public ActivityPlace? ActivityPlace { get; set; }
}
