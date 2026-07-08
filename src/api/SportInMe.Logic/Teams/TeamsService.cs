using Microsoft.EntityFrameworkCore;
using SportInMe.ApiContracts.Teams;
using SportInMe.Core.Entities;
using SportInMe.Data.Db;

namespace SportInMe.Logic.Teams;

public sealed class TeamsService(AppDbContext db, Coach.CoachAccessService access)
{
    public async Task<CoachingCompanyListItemDto[]> GetCompaniesAsync(Guid viewerId, CancellationToken ct)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var companies = await db.CoachingCompanies.AsNoTracking()
            .Where(c => !c.IsDeleted && !c.IsPending)
            .OrderBy(c => c.Name)
            .Select(c => new CoachingCompanyListItemDto
            {
                Id = c.Id,
                Name = c.Name,
                Website = c.Website,
                Description = c.Description,
                TrainersCount = c.Members.Count(m => m.IsTrainer
                    && (m.StartDate == null || m.StartDate <= today)
                    && (m.EndDate == null || m.EndDate >= today)),
                AthletesCount = c.Members.Count(m => m.IsAthlete
                    && (m.StartDate == null || m.StartDate <= today)
                    && (m.EndDate == null || m.EndDate >= today))
            })
            .ToArrayAsync(ct);

        return companies;
    }

    public async Task<CoachingCompanyDetailDto?> GetCompanyAsync(Guid viewerId, Guid companyId, CancellationToken ct)
    {
        if (!await access.CanViewCompanyAsync(viewerId, companyId, ct))
            return null;

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var company = await db.CoachingCompanies.AsNoTracking()
            .Include(c => c.Members)
            .FirstOrDefaultAsync(c => c.Id == companyId && !c.IsDeleted, ct);
        if (company is null) return null;

        var memberUserIds = company.Members.Select(m => m.UserId).Distinct().ToList();
        var users = await db.Users.AsNoTracking()
            .Where(u => memberUserIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, ct);

        CoachingCompanyMemberDto MapMember(CoachingCompanyMember m, bool canViewCalendar)
        {
            var user = users.GetValueOrDefault(m.UserId);
            return new CoachingCompanyMemberDto
            {
                Id = m.Id,
                UserId = m.UserId,
                DisplayName = user?.DisplayName ?? "Unknown",
                Role = user?.Role.ToString() ?? "Athlete",
                IsAdmin = m.IsAdmin,
                IsTrainer = m.IsTrainer,
                IsAthlete = m.IsAthlete,
                CanViewCalendar = canViewCalendar
            };
        }

        var activeMembers = company.Members
            .Where(m => (m.StartDate == null || m.StartDate <= today) && (m.EndDate == null || m.EndDate >= today))
            .ToList();

        var admins = new List<CoachingCompanyMemberDto>();
        var trainers = new List<CoachingCompanyMemberDto>();
        var athletes = new List<CoachingCompanyMemberDto>();

        foreach (var member in activeMembers)
        {
            var canView = member.IsAthlete && await access.CanViewAthleteCalendarAsync(viewerId, member.UserId, ct);
            var dto = MapMember(member, canView);
            if (member.IsAdmin) admins.Add(dto);
            if (member.IsTrainer) trainers.Add(dto);
            if (member.IsAthlete) athletes.Add(dto);
        }

        return new CoachingCompanyDetailDto
        {
            Id = company.Id,
            Name = company.Name,
            Website = company.Website,
            Description = company.Description,
            Admins = admins.OrderBy(m => m.DisplayName).ToArray(),
            Trainers = trainers.OrderBy(m => m.DisplayName).ToArray(),
            Athletes = athletes.OrderBy(m => m.DisplayName).ToArray()
        };
    }
}
