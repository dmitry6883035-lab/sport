using Microsoft.EntityFrameworkCore;
using SportInMe.ApiContracts.Workouts;
using SportInMe.Core.Entities;
using SportInMe.Data.Db;

namespace SportInMe.Logic.Workouts;

public sealed class WorkoutService(AppDbContext db)
{
    private const int MaxActivitiesPerSession = 3;

    public async Task<List<WorkoutSessionDto>> GetForUserAsync(
        Guid userId,
        DateOnly? from,
        DateOnly? to,
        int? calendarId,
        int[]? activityIds,
        string? tags,
        CancellationToken ct)
    {
        var q = db.WorkoutSessions
            .AsNoTracking()
            .Include(s => s.Activities).ThenInclude(a => a.Activity)
            .Where(s => s.UserId == userId);

        if (from.HasValue) q = q.Where(s => s.WorkoutDate >= from.Value);
        if (to.HasValue) q = q.Where(s => s.WorkoutDate <= to.Value);
        if (calendarId.HasValue) q = q.Where(s => s.CalendarId == calendarId.Value);
        if (!string.IsNullOrWhiteSpace(tags)) q = q.Where(s => s.Tags != null && s.Tags.Contains(tags));
        if (activityIds is { Length: > 0 })
            q = q.Where(s => s.Activities.Any(a => activityIds.Contains(a.ActivityId)));

        var sessions = await q
            .OrderByDescending(s => s.WorkoutDate)
            .ThenByDescending(s => s.CreatedAt)
            .ToListAsync(ct);

        return sessions.Select(ToDto).ToList();
    }

    public async Task<WorkoutSessionDto?> GetByIdAsync(Guid userId, Guid sessionId, CancellationToken ct)
    {
        var session = await db.WorkoutSessions
            .AsNoTracking()
            .Include(s => s.Activities).ThenInclude(a => a.Activity)
            .FirstOrDefaultAsync(s => s.Id == sessionId && s.UserId == userId, ct);
        return session is null ? null : ToDto(session);
    }

    public async Task<WorkoutSessionDto> CreateAsync(Guid userId, WorkoutSessionSaveRequest req, CancellationToken ct)
    {
        ValidateSaveRequest(req);
        var session = new WorkoutSession
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            CalendarId = req.CalendarId,
            WorkoutDate = req.WorkoutDate,
            DayTime = (WorkoutDayTime)req.DayTime,
            Description = req.Description,
            PreActivityComment = req.PreActivityComment,
            PostActivityComment = req.PostActivityComment,
            Tags = req.Tags,
            HyperLink = req.HyperLink,
            Satisfaction = req.Satisfaction,
            Health = req.Health,
            CreatedAt = DateTime.UtcNow
        };
        ApplyActivities(session, req.Activities);
        db.WorkoutSessions.Add(session);
        await db.SaveChangesAsync(ct);
        await ReloadSession(session, ct);
        return ToDto(session);
    }

    public async Task<WorkoutSessionDto?> UpdateAsync(Guid userId, Guid sessionId, WorkoutSessionSaveRequest req, CancellationToken ct)
    {
        ValidateSaveRequest(req);
        var session = await db.WorkoutSessions
            .Include(s => s.Activities)
            .FirstOrDefaultAsync(s => s.Id == sessionId && s.UserId == userId, ct);
        if (session is null) return null;

        session.CalendarId = req.CalendarId;
        session.WorkoutDate = req.WorkoutDate;
        session.DayTime = (WorkoutDayTime)req.DayTime;
        session.Description = req.Description;
        session.PreActivityComment = req.PreActivityComment;
        session.PostActivityComment = req.PostActivityComment;
        session.Tags = req.Tags;
        session.HyperLink = req.HyperLink;
        session.Satisfaction = req.Satisfaction;
        session.Health = req.Health;
        session.UpdatedAt = DateTime.UtcNow;
        db.WorkoutActivityItems.RemoveRange(session.Activities);
        session.Activities.Clear();
        ApplyActivities(session, req.Activities);
        await db.SaveChangesAsync(ct);
        await ReloadSession(session, ct);
        return ToDto(session);
    }

    public async Task<WorkoutSessionDto?> DuplicateAsync(Guid userId, Guid sessionId, CancellationToken ct)
    {
        var source = await GetByIdAsync(userId, sessionId, ct);
        if (source is null) return null;
        var req = new WorkoutSessionSaveRequest
        {
            WorkoutDate = source.WorkoutDate,
            CalendarId = source.CalendarId,
            DayTime = source.DayTime,
            Description = source.Description,
            PreActivityComment = source.PreActivityComment,
            PostActivityComment = source.PostActivityComment,
            Tags = source.Tags,
            HyperLink = source.HyperLink,
            Satisfaction = source.Satisfaction,
            Health = source.Health,
            Activities = source.Activities.Select(a => new WorkoutActivityItemRequest
            {
                ActivityId = a.ActivityId,
                ActivityPlaceId = a.ActivityPlaceId,
                PlaceTitle = a.PlaceTitle,
                ValuePlan = a.ValuePlan,
                ValueFact = a.ValueFact,
                DurationPlan = a.DurationPlan,
                DurationFact = a.DurationFact
            }).ToList()
        };
        return await CreateAsync(userId, req, ct);
    }

    public async Task<bool> DeleteAsync(Guid userId, Guid sessionId, CancellationToken ct)
    {
        var session = await db.WorkoutSessions.FirstOrDefaultAsync(s => s.Id == sessionId && s.UserId == userId, ct);
        if (session is null) return false;
        db.WorkoutSessions.Remove(session);
        await db.SaveChangesAsync(ct);
        return true;
    }

    private static void ValidateSaveRequest(WorkoutSessionSaveRequest req)
    {
        if (req.Activities.Count == 0)
            throw new InvalidOperationException("At least one activity is required.");
        if (req.Activities.Count > MaxActivitiesPerSession)
            throw new InvalidOperationException($"Maximum {MaxActivitiesPerSession} activities per workout.");
    }

    private static void ApplyActivities(WorkoutSession session, IReadOnlyList<WorkoutActivityItemRequest> items)
    {
        for (var i = 0; i < items.Count; i++)
        {
            var item = items[i];
            session.Activities.Add(new WorkoutActivityItem
            {
                Id = item.Id ?? Guid.NewGuid(),
                WorkoutSessionId = session.Id,
                SortOrder = i,
                ActivityId = item.ActivityId,
                ActivityPlaceId = item.ActivityPlaceId,
                PlaceTitle = item.PlaceTitle,
                ValuePlanMeters = item.ValuePlan,
                ValueFactMeters = item.ValueFact,
                DurationPlanSeconds = WorkoutDurationHelper.ParseToSeconds(item.DurationPlan),
                DurationFactSeconds = WorkoutDurationHelper.ParseToSeconds(item.DurationFact)
            });
        }
    }

    private async Task ReloadSession(WorkoutSession session, CancellationToken ct)
    {
        await db.Entry(session).Collection(s => s.Activities).Query().Include(a => a.Activity).LoadAsync(ct);
    }

    private static WorkoutSessionDto ToDto(WorkoutSession session) => new()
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
}
