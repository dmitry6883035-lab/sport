using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportInMe.ApiContracts.Activities;
using SportInMe.ApiContracts.Workouts;
using SportInMe.Logic.Activities;
using SportInMe.Logic.Workouts;

namespace SportInMe.ApiHost.Controllers;

/// <summary>
/// Legacy MobileApi.svc-compatible endpoints (JWT auth instead of email/pwdhash headers).
/// </summary>
[ApiController]
[Route("api/mobile")]
[Authorize]
public sealed class MobileApiController(WorkoutService workoutService, ActivityService activityService) : ControllerBase
{
    private Guid CurrentUserId => Guid.Parse(
        User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")!);

    [HttpGet("activities_get")]
    public async Task<ActionResult<LegacyActivitiesResponse>> GetActivities(CancellationToken ct)
    {
        var activities = await activityService.GetAllAsync(ct);
        return Ok(new LegacyActivitiesResponse
        {
            Activities = activities.Select(a => new LegacyActivity { Id = a.Id, Title = a.Name }).ToList()
        });
    }

    [HttpPost("workouts_get")]
    public async Task<ActionResult<WorkoutsListResponse>> GetWorkouts([FromBody] LegacyWorkoutsGetRequest req, CancellationToken ct)
    {
        var from = req.DateFrom.HasValue ? DateOnly.FromDateTime(req.DateFrom.Value) : (DateOnly?)null;
        var to = req.DateTo.HasValue ? DateOnly.FromDateTime(req.DateTo.Value) : (DateOnly?)null;
        var workouts = await workoutService.GetForUserAsync(
            CurrentUserId, from, to, req.CalendarId, req.ActivityIds, req.Tags?.FirstOrDefault(), ct);
        return Ok(new WorkoutsListResponse { Workouts = workouts });
    }

    [HttpPost("delete_workout")]
    public async Task<IActionResult> DeleteWorkout([FromBody] string workoutId, CancellationToken ct)
    {
        if (!Guid.TryParse(workoutId.Trim('"'), out var id)) return BadRequest();
        var deleted = await workoutService.DeleteAsync(CurrentUserId, id, ct);
        if (!deleted) return NotFound();
        return Ok(new { code = 0 });
    }

    [HttpPost("update_workout")]
    public async Task<ActionResult<WorkoutsListResponse>> UpdateWorkouts([FromBody] LegacyWorkoutsUpdateRequest req, CancellationToken ct)
    {
        var saved = new List<WorkoutSessionDto>();
        foreach (var legacy in req.Workouts)
        {
            var saveReq = MapLegacyWorkout(legacy);
            WorkoutSessionDto? dto;
            if (legacy.Id != Guid.Empty)
                dto = await workoutService.UpdateAsync(CurrentUserId, legacy.Id, saveReq, ct);
            else
                dto = await workoutService.CreateAsync(CurrentUserId, saveReq, ct);
            if (dto is not null) saved.Add(dto);
        }
        return Ok(new WorkoutsListResponse { Workouts = saved });
    }

    private static WorkoutSessionSaveRequest MapLegacyWorkout(LegacyWorkoutSession legacy) => new()
    {
        WorkoutDate = legacy.WorkoutDate.HasValue
            ? DateOnly.FromDateTime(legacy.WorkoutDate.Value)
            : DateOnly.FromDateTime(DateTime.UtcNow),
        CalendarId = legacy.CalendarId ?? 2,
        Description = legacy.Description,
        PreActivityComment = legacy.PreActivityComment,
        PostActivityComment = legacy.PostActivityComment,
        Tags = legacy.Tags,
        Activities = legacy.Activities.Select(a => new WorkoutActivityItemRequest
        {
            Id = a.Id == Guid.Empty ? null : a.Id,
            ActivityId = a.ActivityTypeId,
            PlaceTitle = a.PlaceTitle,
            ValuePlan = a.ValuePlan,
            ValueFact = a.ValueFact,
            DurationPlan = a.DurationPlan ?? "00:00:00",
            DurationFact = a.DurationFact ?? "00:00:00"
        }).ToList()
    };

    public sealed class LegacyActivitiesResponse
    {
        public List<LegacyActivity> Activities { get; set; } = [];
    }

    public sealed class LegacyActivity
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
    }

    public sealed class LegacyWorkoutsGetRequest
    {
        public int CalendarId { get; set; } = 2;
        public int[] ActivityIds { get; set; } = [];
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public string[] Tags { get; set; } = [];
    }

    public sealed class LegacyWorkoutsUpdateRequest
    {
        public string RequestId { get; set; } = string.Empty;
        public List<LegacyWorkoutSession> Workouts { get; set; } = [];
    }

    public sealed class LegacyWorkoutSession
    {
        public Guid Id { get; set; }
        public int? CalendarId { get; set; }
        public DateTime? WorkoutDate { get; set; }
        public string? Description { get; set; }
        public string? PreActivityComment { get; set; }
        public string? PostActivityComment { get; set; }
        public string? Tags { get; set; }
        public List<LegacyWorkoutActivity> Activities { get; set; } = [];
    }

    public sealed class LegacyWorkoutActivity
    {
        public Guid Id { get; set; }
        public int ActivityTypeId { get; set; }
        public string? PlaceTitle { get; set; }
        public long ValuePlan { get; set; }
        public long ValueFact { get; set; }
        public string? DurationPlan { get; set; }
        public string? DurationFact { get; set; }
    }
}
