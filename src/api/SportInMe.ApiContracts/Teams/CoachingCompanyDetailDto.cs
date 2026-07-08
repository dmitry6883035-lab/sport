namespace SportInMe.ApiContracts.Teams;

public sealed class CoachingCompanyDetailDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Website { get; set; }
    public string? Description { get; set; }
    public CoachingCompanyMemberDto[] Admins { get; set; } = [];
    public CoachingCompanyMemberDto[] Trainers { get; set; } = [];
    public CoachingCompanyMemberDto[] Athletes { get; set; } = [];
}
