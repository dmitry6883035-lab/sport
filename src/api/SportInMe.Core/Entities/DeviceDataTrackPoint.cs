namespace SportInMe.Core.Entities;

public sealed class DeviceDataTrackPoint
{
    public Guid Id { get; set; }
    public Guid DeviceDataLapId { get; set; }
    public DateTime? Time { get; set; }
    public decimal? LatitudeDegrees { get; set; }
    public decimal? LongitudeDegrees { get; set; }
    public decimal? AltitudeMeters { get; set; }
    public decimal? DistanceMeters { get; set; }
    public int? HeartRateBpm { get; set; }
    public decimal? Cadence { get; set; }
    public decimal? Power { get; set; }
    public decimal? Speed { get; set; }
    public int? Interval { get; set; }
    public DeviceDataLap DeviceDataLap { get; set; } = null!;
}
