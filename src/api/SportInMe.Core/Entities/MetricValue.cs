namespace SportInMe.Core.Entities;

public sealed class MetricValue
{
    public Guid UserId { get; set; }
    public int MetricId { get; set; }
    public DateOnly Date { get; set; }
    public WorkoutDayTime DayTime { get; set; }
    public decimal Value { get; set; }
    public Metric Metric { get; set; } = null!;
}
