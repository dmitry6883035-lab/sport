namespace SportInMe.ApiContracts.Teams;

public sealed class CoachingCompanyMemberDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsAdmin { get; set; }
    public bool IsTrainer { get; set; }
    public bool IsAthlete { get; set; }
    public bool CanViewCalendar { get; set; }
}
