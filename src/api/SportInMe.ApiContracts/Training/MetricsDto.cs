namespace SportInMe.ApiContracts.Training;

public class MetricDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ShortName { get; set; } = string.Empty;
    public string? Note { get; set; }
}

public sealed class UserMetricDto : MetricDto
{
    public bool IsSelected { get; set; }
}

public sealed class UserMetricsDto
{
    public List<UserMetricDto> Metrics { get; set; } = [];
}

public sealed class SaveUserMetricsRequest
{
    public List<int> MetricIds { get; set; } = [];
}

public sealed class MetricValueDto
{
    public string Id { get; set; } = string.Empty;
    public int MetricId { get; set; }
    public string MetricName { get; set; } = string.Empty;
    public string MetricShortName { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public int DayTime { get; set; }
    public decimal? Value { get; set; }
    public bool IsCopiedFromPrevious { get; set; }
}

public sealed class MetricValuesDto
{
    public DateOnly Date { get; set; }
    public int DayTime { get; set; }
    public List<MetricValueDto> Values { get; set; } = [];
}

public sealed class SaveMetricValuesRequest
{
    public DateOnly Date { get; set; }
    public int DayTime { get; set; }
    public List<SaveMetricValueItem> Values { get; set; } = [];
}

public sealed class SaveMetricValueItem
{
    public int MetricId { get; set; }
    public decimal? Value { get; set; }
}
