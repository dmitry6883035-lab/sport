using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportInMe.ApiContracts.Workouts;
using SportInMe.Logic.Workouts;

namespace SportInMe.ApiHost.Controllers;

[ApiController]
[Route("api/workouts")]
[Authorize]
public sealed class WorkoutsController(WorkoutService service) : ControllerBase
{
    private Guid CurrentUserId => Guid.Parse(
        User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")!);

    [HttpGet]
    public async Task<ActionResult<WorkoutsListResponse>> GetAll(
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        [FromQuery] int? calendarId,
        [FromQuery] int[]? activityIds,
        [FromQuery] string? tags,
        CancellationToken ct)
    {
        var workouts = await service.GetForUserAsync(CurrentUserId, from, to, calendarId, activityIds, tags, ct);
        return Ok(new WorkoutsListResponse { Workouts = workouts });
    }

    [HttpGet("export")]
    public async Task<IActionResult> Export(
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        [FromQuery] int? calendarId,
        [FromQuery] int[]? activityIds,
        [FromQuery] string? tags,
        CancellationToken ct)
    {
        var workouts = await service.GetForUserAsync(CurrentUserId, from, to, calendarId, activityIds, tags, ct);
        var csv = BuildCsv(workouts);
        return File(Encoding.UTF8.GetBytes(csv), "text/csv", "workouts.csv");
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<WorkoutSessionDto>> GetById(Guid id, CancellationToken ct)
    {
        var dto = await service.GetByIdAsync(CurrentUserId, id, ct);
        if (dto is null) return NotFound();
        return Ok(dto);
    }

    [HttpGet("{id:guid}/print")]
    public async Task<ActionResult<WorkoutSessionDto>> Print(Guid id, CancellationToken ct)
    {
        var dto = await service.GetByIdAsync(CurrentUserId, id, ct);
        if (dto is null) return NotFound();
        return Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<WorkoutSessionDto>> Create([FromBody] WorkoutSessionSaveRequest req, CancellationToken ct)
    {
        try
        {
            var dto = await service.CreateAsync(CurrentUserId, req, ct);
            return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<WorkoutSessionDto>> Update(Guid id, [FromBody] WorkoutSessionSaveRequest req, CancellationToken ct)
    {
        try
        {
            var dto = await service.UpdateAsync(CurrentUserId, id, req, ct);
            if (dto is null) return NotFound();
            return Ok(dto);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("{id:guid}/duplicate")]
    public async Task<ActionResult<WorkoutSessionDto>> Duplicate(Guid id, CancellationToken ct)
    {
        var dto = await service.DuplicateAsync(CurrentUserId, id, ct);
        if (dto is null) return NotFound();
        return Ok(dto);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var deleted = await service.DeleteAsync(CurrentUserId, id, ct);
        if (!deleted) return NotFound();
        return NoContent();
    }

    private static string BuildCsv(IEnumerable<WorkoutSessionDto> workouts)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Date,DayTime,Activity,Place,Plan meters,Fact meters,Plan duration,Fact duration,Tags");
        foreach (var workout in workouts)
        {
            foreach (var activity in workout.Activities)
            {
                sb.AppendLine(string.Join(",", [
                    workout.WorkoutDate.ToString("yyyy-MM-dd"),
                    workout.DayTime.ToString(),
                    Escape(activity.ActivityName),
                    Escape(activity.PlaceTitle ?? ""),
                    activity.ValuePlan.ToString(),
                    activity.ValueFact.ToString(),
                    Escape(activity.DurationPlan),
                    Escape(activity.DurationFact),
                    Escape(workout.Tags ?? "")
                ]));
            }
        }
        return sb.ToString();
    }

    private static string Escape(string value) => value.Contains(',') || value.Contains('"')
        ? $"\"{value.Replace("\"", "\"\"")}\""
        : value;
}
