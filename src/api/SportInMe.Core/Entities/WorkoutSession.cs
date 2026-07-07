namespace SportInMe.Core.Entities;

public sealed class WorkoutSession
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public int CalendarId { get; set; } = 2;
    public DateOnly WorkoutDate { get; set; }
    public WorkoutDayTime DayTime { get; set; } = WorkoutDayTime.Morning;
    public string? Description { get; set; }
    public string? PreActivityComment { get; set; }
    public string? PostActivityComment { get; set; }
    public string? Tags { get; set; }
    public string? HyperLink { get; set; }
    public int? Satisfaction { get; set; }
    public int? Health { get; set; }
    public Guid? CommentRootId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public ICollection<WorkoutActivityItem> Activities { get; set; } = new List<WorkoutActivityItem>();
    public Comment? CommentRoot { get; set; }
    public ICollection<DeviceData> DeviceDataItems { get; set; } = new List<DeviceData>();
}
