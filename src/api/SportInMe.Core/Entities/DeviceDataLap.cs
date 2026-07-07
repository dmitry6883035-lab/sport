namespace SportInMe.Core.Entities;

public sealed class DeviceDataLap
{
    public Guid Id { get; set; }
    public Guid DeviceDataId { get; set; }
    public DateTime? StartTime { get; set; }
    public decimal? TotalTimeSeconds { get; set; }
    public decimal? DistanceMeters { get; set; }
    public decimal? MaximumSpeed { get; set; }
    public decimal? Calories { get; set; }
    public int? AverageHeartRateBpm { get; set; }
    public int? MaximumHeartRateBpm { get; set; }
    public DeviceData DeviceData { get; set; } = null!;
    public ICollection<DeviceDataTrackPoint> Trackpoints { get; set; } = new List<DeviceDataTrackPoint>();
}
