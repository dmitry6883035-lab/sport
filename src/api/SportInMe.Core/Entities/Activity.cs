namespace SportInMe.Core.Entities;

public sealed class Activity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? IconUrl { get; set; }
    public ICollection<WorkoutActivityItem> WorkoutActivities { get; set; } = new List<WorkoutActivityItem>();
    public ICollection<ActivityPlace> Places { get; set; } = new List<ActivityPlace>();
    public ICollection<ZoneType> ZoneTypes { get; set; } = new List<ZoneType>();
    public ICollection<DeviceData> DeviceDataItems { get; set; } = new List<DeviceData>();
}
