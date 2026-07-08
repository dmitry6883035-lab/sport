namespace SportInMe.Core.Entities;

public sealed class CoachingCompany
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Website { get; set; }
    public string? Description { get; set; }
    public bool IsDeleted { get; set; }
    public bool IsPending { get; set; }
    public ICollection<CoachingCompanyMember> Members { get; set; } = new List<CoachingCompanyMember>();
}
