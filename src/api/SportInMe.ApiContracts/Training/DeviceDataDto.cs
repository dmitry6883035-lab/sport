namespace SportInMe.ApiContracts.Training;

public sealed class DeviceDataListDto
{
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int Total { get; set; }
    public List<DeviceDataListItemDto> Items { get; set; } = [];
}

public class DeviceDataListItemDto
{
    public Guid Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public int? ActivityId { get; set; }
    public string? ActivityName { get; set; }
    public Guid? WorkoutSessionId { get; set; }
    public DateTime? LoadTime { get; set; }
    public DateTime? Start { get; set; }
    public decimal? DurationSeconds { get; set; }
    public decimal? DistanceMeters { get; set; }
    public int Status { get; set; }
}

public sealed class DeviceDataDetailsDto : DeviceDataListItemDto
{
    public string? Note { get; set; }
    public string? ActivitySport { get; set; }
    public List<DeviceDataLapDto> Laps { get; set; } = [];
}

public sealed class DeviceDataLapDto
{
    public Guid Id { get; set; }
    public DateTime? StartTime { get; set; }
    public decimal? TotalTimeSeconds { get; set; }
    public decimal? DistanceMeters { get; set; }
    public decimal? MaximumSpeed { get; set; }
    public decimal? Calories { get; set; }
    public int? AverageHeartRateBpm { get; set; }
    public int? MaximumHeartRateBpm { get; set; }
    public List<DeviceDataTrackPointDto> Trackpoints { get; set; } = [];
}

public sealed class DeviceDataTrackPointDto
{
    public DateTime? Time { get; set; }
    public decimal? LatitudeDegrees { get; set; }
    public decimal? LongitudeDegrees { get; set; }
    public decimal? AltitudeMeters { get; set; }
    public decimal? DistanceMeters { get; set; }
    public int? HeartRateBpm { get; set; }
    public decimal? Cadence { get; set; }
    public decimal? Power { get; set; }
    public decimal? Speed { get; set; }
}
