namespace SportInMe.Core.Entities;

public sealed class ZoneType
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int ActivityId { get; set; }
    public string? Note { get; set; }
    public int? Parameter { get; set; }
    public Activity Activity { get; set; } = null!;
    public ICollection<Zone> Zones { get; set; } = new List<Zone>();
}
