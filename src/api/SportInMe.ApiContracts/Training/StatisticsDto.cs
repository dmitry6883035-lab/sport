namespace SportInMe.ApiContracts.Training;

public sealed class PlannedActualStatisticsDto
{
    public DateOnly Start { get; set; }
    public DateOnly End { get; set; }
    public List<ActivityPlannedActualDto> Activities { get; set; } = [];
}

public sealed class ActivityPlannedActualDto
{
    public int ActivityId { get; set; }
    public string ActivityName { get; set; } = string.Empty;
    public long ValuePlan { get; set; }
    public long ValueFact { get; set; }
    public int DurationPlanSeconds { get; set; }
    public int DurationFactSeconds { get; set; }
}

public sealed class MetricsStatisticsDto
{
    public DateOnly Start { get; set; }
    public DateOnly End { get; set; }
    public int DayTime { get; set; }
    public List<MetricSeriesDto> Metrics { get; set; } = [];
    public List<WorkoutDurationSeriesPointDto> WorkoutDurations { get; set; } = [];
}

public sealed class MetricSeriesDto
{
    public int MetricId { get; set; }
    public string MetricName { get; set; } = string.Empty;
    public string MetricShortName { get; set; } = string.Empty;
    public List<MetricSeriesPointDto> Points { get; set; } = [];
}

public sealed class MetricSeriesPointDto
{
    public DateOnly Date { get; set; }
    public decimal Value { get; set; }
}

public sealed class WorkoutDurationSeriesPointDto
{
    public DateOnly Date { get; set; }
    public int DurationPlanSeconds { get; set; }
    public int DurationFactSeconds { get; set; }
}
