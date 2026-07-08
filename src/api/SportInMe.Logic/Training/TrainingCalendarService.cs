using Microsoft.EntityFrameworkCore;
using SportInMe.ApiContracts.Coach;
using SportInMe.ApiContracts.Training;
using SportInMe.ApiContracts.Workouts;
using SportInMe.Core.Entities;
using SportInMe.Data.Db;
using SportInMe.Logic.Workouts;

namespace SportInMe.Logic.Training;

public sealed class TrainingCalendarService(AppDbContext db, MesocycleService mesocycleService)
{
    private static readonly (WorkoutDayTime DayTime, string Title)[] CalendarSlots =
    [
        (WorkoutDayTime.Morning, "Morning"),
        (WorkoutDayTime.Noon, "Noon"),
        (WorkoutDayTime.Evening, "Evening"),
        (WorkoutDayTime.Night, "Night")
    ];

    public async Task<TrainingCalendarDto> GetCalendarAsync(
        Guid userId,
        DateOnly? selectedDate,
        int? weeks,
        int calendarId,
        CancellationToken ct)
    {
        var selected = GetMonday(selectedDate ?? DateOnly.FromDateTime(DateTime.Today));
        var weeksCount = Math.Clamp(weeks ?? 1, 1, 4);
        var from = selected;
        var to = selected.AddDays(weeksCount * 7 - 1);

        var sessions = await db.WorkoutSessions
            .AsNoTracking()
            .Include(s => s.Activities).ThenInclude(a => a.Activity)
            .Where(s => s.UserId == userId
                && s.CalendarId == calendarId
                && s.WorkoutDate >= from
                && s.WorkoutDate <= to)
            .OrderBy(s => s.WorkoutDate)
            .ThenBy(s => s.DayTime)
            .ThenBy(s => s.CreatedAt)
            .ToListAsync(ct);

        var mesocycles = await mesocycleService.GetSegmentsAsync(userId, from, to, ct);
        var metricValues = await db.MetricValues
            .AsNoTracking()
            .Include(v => v.Metric)
            .Where(v => v.UserId == userId && v.Date >= from && v.Date <= to)
            .ToListAsync(ct);

        var coachNotes = await db.CoachNotes
            .AsNoTracking()
            .Where(n => n.UserId == userId && n.Start <= to && (n.End ?? n.Start) >= from)
            .ToListAsync(ct);

        var noteRootIds = coachNotes.Where(x => x.CommentRootId.HasValue).Select(x => x.CommentRootId!.Value).ToArray();
        var noteComments = await db.Comments
            .AsNoTracking()
            .Where(x => x.RootId.HasValue && noteRootIds.Contains(x.RootId.Value) && !x.IsDeleted)
            .ToListAsync(ct);

        var subjectUser = await db.Users.AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => new UserSummaryDto
            {
                Id = u.Id,
                DisplayName = u.DisplayName,
                Role = u.Role.ToString()
            })
            .FirstOrDefaultAsync(ct);

        return new TrainingCalendarDto
        {
            SelectedDate = selected,
            PreviousDate = selected.AddDays(-7),
            NextDate = selected.AddDays(7),
            WeeksCount = weeksCount,
            SubjectUser = subjectUser,
            Weeks = Enumerable.Range(0, weeksCount)
                .Select(index => BuildWeek(selected.AddDays(index * 7), sessions, mesocycles, metricValues, coachNotes, noteComments, userId))
                .ToList()
        };
    }

    private static TrainingCalendarWeekDto BuildWeek(
        DateOnly start,
        IReadOnlyCollection<WorkoutSession> allSessions,
        IReadOnlyCollection<TrainingCalendarMesocycleDto> mesocycles,
        IReadOnlyCollection<MetricValue> metricValues,
        IReadOnlyCollection<CoachNote> coachNotes,
        IReadOnlyCollection<Comment> noteComments,
        Guid currentUserId)
    {
        var end = start.AddDays(6);
        var weekSessions = allSessions
            .Where(s => s.WorkoutDate >= start && s.WorkoutDate <= end)
            .ToList();

        return new TrainingCalendarWeekDto
        {
            Start = start,
            End = end,
            TotalPlannedSeconds = weekSessions.Sum(s => s.Activities.Sum(a => a.DurationPlanSeconds)),
            TotalFactSeconds = weekSessions.Sum(s => s.Activities.Sum(a => a.DurationFactSeconds)),
            Days = Enumerable.Range(0, 7)
                .Select(offset => BuildDay(start.AddDays(offset), weekSessions, metricValues, coachNotes, noteComments, currentUserId))
                .ToList(),
            Mesocycles = mesocycles
                .Where(m => m.End >= start && m.Start <= end)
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
        };
    }

    private static TrainingCalendarDayDto BuildDay(
        DateOnly date,
        IReadOnlyCollection<WorkoutSession> weekSessions,
        IReadOnlyCollection<MetricValue> metricValues,
        IReadOnlyCollection<CoachNote> coachNotes,
        IReadOnlyCollection<Comment> noteComments,
        Guid currentUserId)
    {
        var daySessions = weekSessions.Where(s => s.WorkoutDate == date).ToList();

        return new TrainingCalendarDayDto
        {
            Date = date,
            IsToday = date == DateOnly.FromDateTime(DateTime.Today),
            Slots = CalendarSlots
                .Select(slot => new TrainingCalendarSlotDto
                {
                    DayTime = (int)slot.DayTime,
                    Title = slot.Title,
                    Workouts = daySessions
                        .Where(s => s.DayTime == slot.DayTime)
                        .OrderBy(s => s.CreatedAt)
                        .Select(ToWorkoutDto)
                        .ToList()
                })
                .ToList(),
            MetricValues = metricValues
                .Where(v => v.Date == date)
                .OrderBy(v => v.DayTime)
                .ThenBy(v => v.Metric.Name)
                .Select(v => new TrainingCalendarMetricValueDto
                {
                    Id = MetricsService.BuildMetricValueId(v.UserId, v.MetricId, v.Date, v.DayTime),
                    DayTime = (int)v.DayTime,
                    MetricName = v.Metric.Name,
                    MetricShortName = v.Metric.ShortName,
                    Value = v.Value
                })
                .ToList(),
            CoachNotes = coachNotes
                .Where(n => n.Start <= date && (n.End ?? n.Start) >= date)
                .OrderBy(n => n.Start)
                .ThenBy(n => n.CreatedAt)
                .Select(n =>
                {
                    var lastComment = n.CommentRootId.HasValue
                        ? noteComments
                            .Where(c => c.RootId == n.CommentRootId.Value)
                            .OrderByDescending(c => c.Date)
                            .FirstOrDefault()
                        : null;
                    return new TrainingCalendarCoachNoteDto
                    {
                        Id = n.Id,
                        NoteType = (int)n.Type,
                        TypeName = CoachNotesService.GetTypeName(n.Type),
                        Message = n.Message,
                        NeedsAttention = lastComment is not null && lastComment.UserId != currentUserId
                    };
                })
                .ToList()
        };
    }

    private static WorkoutSessionDto ToWorkoutDto(WorkoutSession session) => new()
    {
        Id = session.Id,
        WorkoutDate = session.WorkoutDate,
        CalendarId = session.CalendarId,
        DayTime = (int)session.DayTime,
        Description = session.Description,
        PreActivityComment = session.PreActivityComment,
        PostActivityComment = session.PostActivityComment,
        Tags = session.Tags,
        HyperLink = session.HyperLink,
        Satisfaction = session.Satisfaction,
        Health = session.Health,
        CreatedAt = session.CreatedAt,
        Activities = session.Activities
            .OrderBy(a => a.SortOrder)
            .Select(a => new WorkoutActivityItemDto
            {
                Id = a.Id,
                ActivityId = a.ActivityId,
                ActivityPlaceId = a.ActivityPlaceId,
                ActivityName = a.Activity.Name,
                ActivityIconUrl = a.Activity.IconUrl,
                PlaceTitle = a.PlaceTitle,
                ValuePlan = a.ValuePlanMeters,
                ValueFact = a.ValueFactMeters,
                DurationPlan = WorkoutDurationHelper.FormatFromSeconds(a.DurationPlanSeconds),
                DurationFact = WorkoutDurationHelper.FormatFromSeconds(a.DurationFactSeconds)
            })
            .ToList()
    };

    private static DateOnly GetMonday(DateOnly date)
    {
        var offset = date.DayOfWeek == DayOfWeek.Sunday ? -6 : DayOfWeek.Monday - date.DayOfWeek;
        return date.AddDays(offset);
    }
}
