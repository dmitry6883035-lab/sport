namespace SportInMe.ApiContracts.Teams;

public sealed class CoachingCompanyListItemDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Website { get; set; }
    public string? Description { get; set; }
    public int TrainersCount { get; set; }
    public int AthletesCount { get; set; }
}
