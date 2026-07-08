using Microsoft.EntityFrameworkCore;
using SportInMe.Core.Entities;
using SportInMe.Data.Db;

namespace SportInMe.Logic.Coach;

public sealed class CoachAccessService(AppDbContext db)
{
    public async Task<bool> CanViewAthleteCalendarAsync(Guid viewerId, Guid athleteId, CancellationToken ct)
    {
        if (viewerId == athleteId) return true;

        var viewer = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == viewerId, ct);
        if (viewer is null) return false;

        if (await IsTrainerToAthleteAsync(viewerId, athleteId, ct)) return true;

        return await IsCompanyAdminForAthleteAsync(viewerId, athleteId, ct);
    }

    public async Task<bool> CanViewTrainerRosterAsync(Guid viewerId, Guid trainerId, CancellationToken ct)
    {
        if (viewerId == trainerId) return true;

        if (await ShareActiveCompanyAsync(viewerId, trainerId, ct)) return true;

        var viewer = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == viewerId, ct);
        return viewer?.Role == UserRole.Trainer;
    }

    public async Task<bool> CanViewCompanyAsync(Guid viewerId, Guid companyId, CancellationToken ct)
    {
        var company = await db.CoachingCompanies.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == companyId && !c.IsDeleted, ct);
        if (company is null) return false;
        if (!company.IsPending) return true;
        return await db.CoachingCompanyMembers.AsNoTracking()
            .AnyAsync(m => m.CoachingCompanyId == companyId && m.UserId == viewerId && m.IsAdmin, ct);
    }

    private async Task<bool> IsTrainerToAthleteAsync(Guid trainerId, Guid athleteId, CancellationToken ct)
    {
        if (await db.UserRelations.AsNoTracking().AnyAsync(
            r => r.UserWhoId == trainerId && r.UserForWhomId == athleteId && r.IsTrainer, ct))
            return true;

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var trainerCompanyIds = await db.CoachingCompanyMembers.AsNoTracking()
            .Where(m => m.UserId == trainerId && m.IsTrainer
                && (m.StartDate == null || m.StartDate <= today)
                && (m.EndDate == null || m.EndDate >= today))
            .Select(m => m.CoachingCompanyId)
            .ToListAsync(ct);
        if (trainerCompanyIds.Count == 0) return false;

        return await db.CoachingCompanyMembers.AsNoTracking().AnyAsync(
            m => trainerCompanyIds.Contains(m.CoachingCompanyId)
                && m.UserId == athleteId
                && m.IsAthlete
                && (m.StartDate == null || m.StartDate <= today)
                && (m.EndDate == null || m.EndDate >= today), ct);
    }

    private async Task<bool> IsCompanyAdminForAthleteAsync(Guid viewerId, Guid athleteId, CancellationToken ct)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var adminCompanyIds = await db.CoachingCompanyMembers.AsNoTracking()
            .Where(m => m.UserId == viewerId && m.IsAdmin
                && (m.StartDate == null || m.StartDate <= today)
                && (m.EndDate == null || m.EndDate >= today))
            .Select(m => m.CoachingCompanyId)
            .ToListAsync(ct);
        if (adminCompanyIds.Count == 0) return false;

        return await db.CoachingCompanyMembers.AsNoTracking().AnyAsync(
            m => adminCompanyIds.Contains(m.CoachingCompanyId)
                && m.UserId == athleteId
                && m.IsAthlete
                && (m.StartDate == null || m.StartDate <= today)
                && (m.EndDate == null || m.EndDate >= today), ct);
    }

    private async Task<bool> ShareActiveCompanyAsync(Guid viewerId, Guid trainerId, CancellationToken ct)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var viewerCompanies = await db.CoachingCompanyMembers.AsNoTracking()
            .Where(m => m.UserId == viewerId
                && (m.StartDate == null || m.StartDate <= today)
                && (m.EndDate == null || m.EndDate >= today))
            .Select(m => m.CoachingCompanyId)
            .ToListAsync(ct);
        if (viewerCompanies.Count == 0) return false;

        return await db.CoachingCompanyMembers.AsNoTracking().AnyAsync(
            m => viewerCompanies.Contains(m.CoachingCompanyId)
                && m.UserId == trainerId
                && (m.StartDate == null || m.StartDate <= today)
                && (m.EndDate == null || m.EndDate >= today), ct);
    }
}
