namespace SportInMe.ApiContracts.Workouts;

public sealed class WorkoutSessionDto
{
    public Guid Id { get; set; }
    public DateOnly WorkoutDate { get; set; }
    public int CalendarId { get; set; }
    public int DayTime { get; set; }
    public string? Description { get; set; }
    public string? PreActivityComment { get; set; }
    public string? PostActivityComment { get; set; }
    public string? Tags { get; set; }
    public string? HyperLink { get; set; }
    public int? Satisfaction { get; set; }
    public int? Health { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<WorkoutActivityItemDto> Activities { get; set; } = [];
}

public sealed class WorkoutSessionSaveRequest
{
    public DateOnly WorkoutDate { get; set; }
    public int CalendarId { get; set; } = 2;
    public int DayTime { get; set; }
    public string? Description { get; set; }
    public string? PreActivityComment { get; set; }
    public string? PostActivityComment { get; set; }
    public string? Tags { get; set; }
    public string? HyperLink { get; set; }
    public int? Satisfaction { get; set; }
    public int? Health { get; set; }
    public List<WorkoutActivityItemRequest> Activities { get; set; } = [];
}

public sealed class WorkoutsListResponse
{
    public List<WorkoutSessionDto> Workouts { get; set; } = [];
}
