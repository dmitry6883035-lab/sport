using Microsoft.EntityFrameworkCore;
using SportInMe.ApiContracts.Training;
using SportInMe.Core.Entities;
using SportInMe.Data.Db;

namespace SportInMe.Logic.Training;

public sealed class MesocycleService(AppDbContext db)
{
    public async Task<MesocyclesDto> GetMesocyclesAsync(
        Guid userId,
        DateOnly? start,
        DateOnly? end,
        CancellationToken ct)
    {
        var rangeStart = GetMonday(start ?? new DateOnly(DateTime.Today.Year, 1, 1));
        var rangeEnd = GetSunday(end ?? new DateOnly(rangeStart.Year + 1, 12, 31));

        var notations = await db.MesocycleNotations
            .AsNoTracking()
            .Include(n => n.Types.OrderBy(t => t.DisplayName))
            .OrderBy(n => n.Name)
            .ToListAsync(ct);

        var assignments = await db.MesocycleAssignments
            .AsNoTracking()
            .Include(a => a.MesocycleType)
            .Where(a => a.UserId == userId && a.StartDate <= rangeEnd)
            .OrderBy(a => a.StartDate)
            .ToListAsync(ct);

        var sessions = await db.WorkoutSessions
            .AsNoTracking()
            .Include(s => s.Activities).ThenInclude(a => a.Activity)
            .Where(s => s.UserId == userId && s.WorkoutDate >= rangeStart && s.WorkoutDate <= rangeEnd)
            .ToListAsync(ct);

        var mesocycleSegments = BuildSegments(assignments, rangeStart, rangeEnd);
        var weeks = new List<MesocycleWeekDto>();

        for (var weekStart = rangeStart; weekStart <= rangeEnd; weekStart = weekStart.AddDays(7))
        {
            var weekEnd = weekStart.AddDays(6);
            var weekSessions = sessions
                .Where(s => s.WorkoutDate >= weekStart && s.WorkoutDate <= weekEnd)
                .ToList();

            weeks.Add(new MesocycleWeekDto
            {
                WeekNo = weeks.Count + 1,
                Start = weekStart,
                End = weekEnd,
                TotalPlannedSeconds = weekSessions.Sum(s => s.Activities.Sum(a => a.DurationPlanSeconds)),
                TotalFactSeconds = weekSessions.Sum(s => s.Activities.Sum(a => a.DurationFactSeconds)),
                Mesocycles = mesocycleSegments
                    .Where(m => m.End >= weekStart && m.Start <= weekEnd)
                    .ToList(),
                ActivityValues = weekSessions
                    .SelectMany(s => s.Activities)
                    .GroupBy(a => new { a.ActivityId, a.Activity.Name, a.Activity.IconUrl })
                    .OrderBy(g => g.Key.Name)
                    .Select(g => new TrainingCalendarActivityValueDto
                    {
                        ActivityId = g.Key.ActivityId,
                        ActivityName = g.Key.Name,
                        ActivityIconUrl = g.Key.IconUrl,
                        ValuePlan = g.Sum(a => a.ValuePlanMeters),
                        ValueFact = g.Sum(a => a.ValueFactMeters),
                        DurationPlanSeconds = g.Sum(a => a.DurationPlanSeconds),
                        DurationFactSeconds = g.Sum(a => a.DurationFactSeconds)
                    })
                    .ToList()
            });
        }

        return new MesocyclesDto
        {
            Start = rangeStart,
            End = rangeEnd,
            Notations = notations.Select(ToNotationDto).ToList(),
            Weeks = weeks
        };
    }

    public async Task SetMesocycleAsync(Guid userId, SetMesocycleRequest request, CancellationToken ct)
    {
        var typeExists = await db.MesocycleTypes.AnyAsync(t => t.Id == request.MesocycleTypeId, ct);
        if (!typeExists) throw new InvalidOperationException("Mesocycle type does not exist.");

        var start = request.Start;
        var existing = await db.MesocycleAssignments
            .FirstOrDefaultAsync(a => a.UserId == userId && a.StartDate == start, ct);

        if (existing is null)
        {
            db.MesocycleAssignments.Add(new MesocycleAssignment
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                StartDate = start,
                MesocycleTypeId = request.MesocycleTypeId,
                CreatedAt = DateTime.UtcNow
            });
        }
        else
        {
            existing.MesocycleTypeId = request.MesocycleTypeId;
            existing.UpdatedAt = DateTime.UtcNow;
        }

        await db.SaveChangesAsync(ct);
    }

    public async Task<bool> DeleteMesocycleAsync(Guid userId, DateOnly start, CancellationToken ct)
    {
        var assignment = await db.MesocycleAssignments
            .FirstOrDefaultAsync(a => a.UserId == userId && a.StartDate == start, ct);
        if (assignment is null) return false;

        db.MesocycleAssignments.Remove(assignment);
        await db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<List<TrainingCalendarMesocycleDto>> GetSegmentsAsync(
        Guid userId,
        DateOnly rangeStart,
        DateOnly rangeEnd,
        CancellationToken ct)
    {
        var assignments = await db.MesocycleAssignments
            .AsNoTracking()
            .Include(a => a.MesocycleType)
            .Where(a => a.UserId == userId && a.StartDate <= rangeEnd)
            .OrderBy(a => a.StartDate)
            .ToListAsync(ct);

        return BuildSegments(assignments, rangeStart, rangeEnd);
    }

    private static List<TrainingCalendarMesocycleDto> BuildSegments(
        IReadOnlyList<MesocycleAssignment> assignments,
        DateOnly rangeStart,
        DateOnly rangeEnd)
    {
        var relevant = assignments
            .Where(a => a.StartDate <= rangeEnd)
            .OrderBy(a => a.StartDate)
            .ToList();

        var previous = relevant.LastOrDefault(a => a.StartDate <= rangeStart);
        var periodAssignments = relevant.Where(a => a.StartDate > rangeStart).ToList();
        if (previous is not null) periodAssignments.Insert(0, previous);

        var result = new List<TrainingCalendarMesocycleDto>();
        for (var i = 0; i < periodAssignments.Count; i++)
        {
            var assignment = periodAssignments[i];
            var nextStart = i < periodAssignments.Count - 1
                ? periodAssignments[i + 1].StartDate.AddDays(-1)
                : rangeEnd;

            result.Add(new TrainingCalendarMesocycleDto
            {
                Id = assignment.MesocycleType.Id,
                Name = assignment.MesocycleType.DisplayName,
                Description = assignment.MesocycleType.Description,
                Color = assignment.MesocycleType.Color,
                Start = assignment.StartDate,
                End = nextStart
            });
        }

        return result;
    }

    private static MesocycleNotationDto ToNotationDto(MesocycleNotation notation) => new()
    {
        Id = notation.Id,
        Name = notation.Name,
        Types = notation.Types
            .OrderBy(t => t.DisplayName)
            .Select(t => new MesocycleTypeDto
            {
                Id = t.Id,
                NotationId = t.MesocycleNotationId,
                Name = t.Name,
                DisplayName = t.DisplayName,
                Description = t.Description,
                Color = t.Color
            })
            .ToList()
    };

    private static DateOnly GetMonday(DateOnly date)
    {
        var offset = date.DayOfWeek == DayOfWeek.Sunday ? -6 : DayOfWeek.Monday - date.DayOfWeek;
        return date.AddDays(offset);
    }

    private static DateOnly GetSunday(DateOnly date)
    {
        var offset = date.DayOfWeek == DayOfWeek.Sunday ? 0 : DayOfWeek.Sunday - date.DayOfWeek;
        return date.AddDays(offset);
    }
}
