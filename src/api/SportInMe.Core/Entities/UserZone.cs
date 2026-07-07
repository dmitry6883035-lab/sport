namespace SportInMe.Core.Entities;

public sealed class UserZone
{
    public Guid UserId { get; set; }
    public int ZoneId { get; set; }
    public decimal? ValueMin { get; set; }
    public decimal? ValueMax { get; set; }
    public Zone Zone { get; set; } = null!;
}
