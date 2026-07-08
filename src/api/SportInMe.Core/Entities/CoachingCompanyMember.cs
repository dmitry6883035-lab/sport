namespace SportInMe.Core.Entities;

public sealed class CoachingCompanyMember
{
    public Guid Id { get; set; }
    public Guid CoachingCompanyId { get; set; }
    public Guid UserId { get; set; }
    public bool IsAdmin { get; set; }
    public bool IsTrainer { get; set; }
    public bool IsAthlete { get; set; }
    public bool IsAthletePending { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public string? Note { get; set; }
    public CoachingCompany CoachingCompany { get; set; } = null!;
}
