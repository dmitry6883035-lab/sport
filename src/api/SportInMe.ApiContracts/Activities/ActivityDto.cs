namespace SportInMe.ApiContracts.Activities;

public sealed class ActivityDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? IconUrl { get; set; }
}

public sealed class ActivityPlaceDto
{
    public int Id { get; set; }
    public int ActivityId { get; set; }
    public string Name { get; set; } = string.Empty;
}
