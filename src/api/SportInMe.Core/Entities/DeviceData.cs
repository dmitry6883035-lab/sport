namespace SportInMe.Core.Entities;

public sealed class DeviceData
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public int? DeviceId { get; set; }
    public int? ActivityId { get; set; }
    public Guid? WorkoutSessionId { get; set; }
    public Guid? StoredFileId { get; set; }
    public Guid? CommentRootId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public DateTime? LoadTime { get; set; }
    public string? Note { get; set; }
    public string? ActivitySport { get; set; }
    public string? DeviceFileId { get; set; }
    public DateTime? Start { get; set; }
    public decimal? DurationSeconds { get; set; }
    public decimal? DistanceMeters { get; set; }
    public DeviceDataParseStatus Status { get; set; } = DeviceDataParseStatus.New;
    public Activity? Activity { get; set; }
    public WorkoutSession? WorkoutSession { get; set; }
    public StoredFile? StoredFile { get; set; }
    public Comment? CommentRoot { get; set; }
    public ICollection<DeviceDataLap> Laps { get; set; } = new List<DeviceDataLap>();
}
