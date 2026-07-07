namespace SportInMe.Core.Entities;

public sealed class Metric
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ShortName { get; set; } = string.Empty;
    public string? Note { get; set; }
    public ICollection<UserMetric> UserMetrics { get; set; } = new List<UserMetric>();
    public ICollection<MetricValue> Values { get; set; } = new List<MetricValue>();
}
