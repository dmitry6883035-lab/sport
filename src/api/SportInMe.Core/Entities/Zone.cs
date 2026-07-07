namespace SportInMe.Core.Entities;

public sealed class Zone
{
    public int Id { get; set; }
    public int ZoneTypeId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Note { get; set; }
    public ZoneType ZoneType { get; set; } = null!;
    public ICollection<UserZone> UserZones { get; set; } = new List<UserZone>();
}
