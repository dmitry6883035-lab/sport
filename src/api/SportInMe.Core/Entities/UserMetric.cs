namespace SportInMe.Core.Entities;

public sealed class UserMetric
{
    public Guid UserId { get; set; }
    public int MetricId { get; set; }
    public Metric Metric { get; set; } = null!;
}
