using Microsoft.EntityFrameworkCore;
using SportInMe.ApiContracts.Coach;
using SportInMe.Core.Entities;
using SportInMe.Data.Db;

namespace SportInMe.Logic.Coach;

public sealed class CoachService(AppDbContext db, CoachAccessService access)
{
    public async Task<TrainersListDto> GetTrainersAsync(Guid viewerId, CancellationToken ct)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var trainerIds = await db.UserRelations.AsNoTracking()
            .Where(r => r.IsTrainer && r.UserForWhomId == viewerId)
            .Select(r => r.UserWhoId)
            .ToListAsync(ct);

        var companyTrainerIds = await (
            from athlete in db.CoachingCompanyMembers.AsNoTracking()
            join trainer in db.CoachingCompanyMembers.AsNoTracking()
                on athlete.CoachingCompanyId equals trainer.CoachingCompanyId
            where athlete.UserId == viewerId && athlete.IsAthlete
                && trainer.IsTrainer
                && (athlete.StartDate == null || athlete.StartDate <= today)
                && (athlete.EndDate == null || athlete.EndDate >= today)
                && (trainer.StartDate == null || trainer.StartDate <= today)
                && (trainer.EndDate == null || trainer.EndDate >= today)
            select trainer.UserId
        ).ToListAsync(ct);

        trainerIds = trainerIds.Union(companyTrainerIds).Distinct().ToList();

        var viewer = await db.Users.AsNoTracking().FirstAsync(u => u.Id == viewerId, ct);
        if (viewer.Role == UserRole.Trainer && !trainerIds.Contains(viewerId))
            trainerIds.Add(viewerId);

        var trainers = await db.Users.AsNoTracking()
            .Where(u => trainerIds.Contains(u.Id))
            .OrderBy(u => u.DisplayName)
            .Select(u => new UserSummaryDto
            {
                Id = u.Id,
                DisplayName = u.DisplayName,
                Role = u.Role.ToString()
            })
            .ToListAsync(ct);

        return new TrainersListDto { Trainers = trainers.ToArray() };
    }

    public async Task<SportsmenListDto> GetSportsmenAsync(
        Guid viewerId,
        Guid? trainerId,
        DateOnly? weekStart,
        CancellationToken ct)
    {
        var effectiveTrainerId = trainerId ?? viewerId;
        if (!await access.CanViewTrainerRosterAsync(viewerId, effectiveTrainerId, ct))
            throw new UnauthorizedAccessException();

        var week = GetMonday(weekStart ?? DateOnly.FromDateTime(DateTime.Today));
        var weekEnd = week.AddDays(6);
        var athleteIds = await GetVisibleAthleteIdsAsync(effectiveTrainerId, ct);
        if (athleteIds.Count == 0)
        {
            var trainer = await GetUserSummaryAsync(effectiveTrainerId, ct);
            return new SportsmenListDto
            {
                WeekStart = week.ToString("O"),
                SelectedTrainer = trainer,
                Sportsmen = []
            };
        }

        var users = await db.Users.AsNoTracking()
            .Where(u => athleteIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, ct);

        var weekSessions = await db.WorkoutSessions.AsNoTracking()
            .Include(s => s.Activities)
            .Where(s => athleteIds.Contains(s.UserId)
                && s.CalendarId == 2
                && s.WorkoutDate >= week
                && s.WorkoutDate <= weekEnd)
            .ToListAsync(ct);

        var lastWorkouts = await db.WorkoutSessions.AsNoTracking()
            .Where(s => athleteIds.Contains(s.UserId) && s.CalendarId == 2)
            .GroupBy(s => s.UserId)
            .Select(g => new { UserId = g.Key, Date = g.Max(x => x.WorkoutDate) })
            .ToListAsync(ct);

        var trainerRelations = await db.UserRelations.AsNoTracking()
            .Where(r => athleteIds.Contains(r.UserForWhomId) && r.IsTrainer)
            .ToListAsync(ct);
        var trainerUserIds = trainerRelations.Select(r => r.UserWhoId).Distinct().ToList();
        var trainerUsers = await db.Users.AsNoTracking()
            .Where(u => trainerUserIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, ct);

        var sportsmen = athleteIds
            .Where(id => users.ContainsKey(id))
            .Select(id =>
            {
                var sessions = weekSessions.Where(s => s.UserId == id).ToList();
                var planned = sessions.SelectMany(s => s.Activities).Sum(a => a.DurationPlanSeconds);
                var fact = sessions.SelectMany(s => s.Activities).Sum(a => a.DurationFactSeconds);
                var trainers = trainerRelations
                    .Where(r => r.UserForWhomId == id)
                    .Select(r => trainerUsers.GetValueOrDefault(r.UserWhoId))
                    .Where(u => u is not null)
                    .Select(u => new UserSummaryDto
                    {
                        Id = u!.Id,
                        DisplayName = u.DisplayName,
                        Role = u.Role.ToString()
                    })
                    .OrderBy(u => u.DisplayName)
                    .ToArray();

                return new SportsmanDto
                {
                    User = new UserSummaryDto
                    {
                        Id = users[id].Id,
                        DisplayName = users[id].DisplayName,
                        Role = users[id].Role.ToString()
                    },
                    Trainers = trainers,
                    LastPlannedWorkoutDate = lastWorkouts.FirstOrDefault(x => x.UserId == id)?.Date.ToString("O"),
                    PlannedSeconds = planned,
                    FactSeconds = fact,
                    WorkoutCount = sessions.Count
                };
            })
            .OrderByDescending(s => s.Trainers.Any(t => t.Id == effectiveTrainerId))
            .ThenBy(s => s.User.DisplayName)
            .ToArray();

        return new SportsmenListDto
        {
            WeekStart = week.ToString("O"),
            SelectedTrainer = await GetUserSummaryAsync(effectiveTrainerId, ct),
            Sportsmen = sportsmen
        };
    }

    private async Task<List<Guid>> GetVisibleAthleteIdsAsync(Guid trainerId, CancellationToken ct)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var relationAthletes = await db.UserRelations.AsNoTracking()
            .Where(r => r.UserWhoId == trainerId && r.IsTrainer)
            .Select(r => r.UserForWhomId)
            .ToListAsync(ct);

        var companyAthletes = await (
            from admin in db.CoachingCompanyMembers.AsNoTracking()
            join athlete in db.CoachingCompanyMembers.AsNoTracking()
                on admin.CoachingCompanyId equals athlete.CoachingCompanyId
            where admin.UserId == trainerId && admin.IsAdmin
                && athlete.IsAthlete && athlete.UserId != trainerId
                && (admin.StartDate == null || admin.StartDate <= today)
                && (admin.EndDate == null || admin.EndDate >= today)
                && (athlete.StartDate == null || athlete.StartDate <= today)
                && (athlete.EndDate == null || athlete.EndDate >= today)
            select athlete.UserId
        ).ToListAsync(ct);

        return relationAthletes.Union(companyAthletes).Distinct().ToList();
    }

    private async Task<UserSummaryDto?> GetUserSummaryAsync(Guid userId, CancellationToken ct)
    {
        var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId, ct);
        if (user is null) return null;
        return new UserSummaryDto
        {
            Id = user.Id,
            DisplayName = user.DisplayName,
            Role = user.Role.ToString()
        };
    }

    private static DateOnly GetMonday(DateOnly date)
    {
        var offset = ((int)date.DayOfWeek + 6) % 7;
        return date.AddDays(-offset);
    }
}
