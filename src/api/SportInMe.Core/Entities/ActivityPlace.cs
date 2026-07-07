namespace SportInMe.Core.Entities;

public sealed class ActivityPlace
{
    public int Id { get; set; }
    public int ActivityId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public Activity Activity { get; set; } = null!;
}
