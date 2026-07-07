namespace SportInMe.ApiContracts.Workouts;

public sealed class WorkoutActivityItemDto
{
    public Guid Id { get; set; }
    public int ActivityId { get; set; }
    public int? ActivityPlaceId { get; set; }
    public string ActivityName { get; set; } = string.Empty;
    public string? ActivityIconUrl { get; set; }
    public string? PlaceTitle { get; set; }
    public long ValuePlan { get; set; }
    public long ValueFact { get; set; }
    public string DurationPlan { get; set; } = "00:00:00";
    public string DurationFact { get; set; } = "00:00:00";
}

public sealed class WorkoutActivityItemRequest
{
    public Guid? Id { get; set; }
    public int ActivityId { get; set; }
    public int? ActivityPlaceId { get; set; }
    public string? PlaceTitle { get; set; }
    public long ValuePlan { get; set; }
    public long ValueFact { get; set; }
    public string DurationPlan { get; set; } = "00:00:00";
    public string DurationFact { get; set; } = "00:00:00";
}
