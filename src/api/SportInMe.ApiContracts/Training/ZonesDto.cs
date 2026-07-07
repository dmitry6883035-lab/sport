namespace SportInMe.ApiContracts.Training;

public sealed class ZoneTypeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int ActivityId { get; set; }
    public string ActivityName { get; set; } = string.Empty;
    public string? Note { get; set; }
}

public sealed class UserZoneDto
{
    public int ZoneId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Note { get; set; }
    public decimal? ValueMin { get; set; }
    public decimal? ValueMax { get; set; }
}

public sealed class UserZonesDto
{
    public int ZoneTypeId { get; set; }
    public List<ZoneTypeDto> ZoneTypes { get; set; } = [];
    public List<UserZoneDto> Zones { get; set; } = [];
}

public sealed class SaveUserZonesRequest
{
    public int ZoneTypeId { get; set; }
    public List<SaveUserZoneItem> Zones { get; set; } = [];
}

public sealed class SaveUserZoneItem
{
    public int ZoneId { get; set; }
    public decimal? ValueMax { get; set; }
}
