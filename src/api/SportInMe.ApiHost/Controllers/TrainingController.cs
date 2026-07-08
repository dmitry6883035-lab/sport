using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportInMe.ApiContracts.Training;
using SportInMe.Logic.Coach;
using SportInMe.Logic.Training;

namespace SportInMe.ApiHost.Controllers;

[ApiController]
[Route("api/training")]
[Authorize]
public sealed class TrainingController(
    TrainingCalendarService calendarService,
    MesocycleService mesocycleService,
    CoachAccessService coachAccess) : ControllerBase
{
    private Guid CurrentUserId => Guid.Parse(
        User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")!);

    [HttpGet("calendar")]
    public async Task<ActionResult<TrainingCalendarDto>> GetCalendar(
        [FromQuery] DateOnly? selectedDate,
        [FromQuery] int? weeks,
        [FromQuery] int calendarId = 2,
        [FromQuery] Guid? userId = null,
        CancellationToken ct = default)
    {
        var targetUserId = userId ?? CurrentUserId;
        if (targetUserId != CurrentUserId
            && !await coachAccess.CanViewAthleteCalendarAsync(CurrentUserId, targetUserId, ct))
            return Forbid();

        var calendar = await calendarService.GetCalendarAsync(targetUserId, selectedDate, weeks, calendarId, ct);
        return Ok(calendar);
    }

    [HttpGet("calendar/print")]
    public async Task<ActionResult<TrainingCalendarDto>> PrintCalendar(
        [FromQuery] DateOnly? selectedDate,
        [FromQuery] int? weeks,
        [FromQuery] int calendarId = 2,
        [FromQuery] Guid? userId = null,
        CancellationToken ct = default)
    {
        var targetUserId = userId ?? CurrentUserId;
        if (targetUserId != CurrentUserId
            && !await coachAccess.CanViewAthleteCalendarAsync(CurrentUserId, targetUserId, ct))
            return Forbid();

        var calendar = await calendarService.GetCalendarAsync(targetUserId, selectedDate, weeks, calendarId, ct);
        return Ok(calendar);
    }

    [HttpGet("calendar/export.ics")]
    public async Task<IActionResult> ExportICal(
        [FromQuery] DateOnly? selectedDate,
        [FromQuery] int? weeks,
        [FromQuery] int calendarId = 2,
        [FromQuery] Guid? userId = null,
        CancellationToken ct = default)
    {
        var targetUserId = userId ?? CurrentUserId;
        if (targetUserId != CurrentUserId
            && !await coachAccess.CanViewAthleteCalendarAsync(CurrentUserId, targetUserId, ct))
            return Forbid();

        var calendar = await calendarService.GetCalendarAsync(targetUserId, selectedDate, weeks, calendarId, ct);
        var content = BuildICalendar(calendar);
        return File(Encoding.UTF8.GetBytes(content), "text/calendar", "sportinme-calendar.ics");
    }

    [HttpGet("mesocycles")]
    public async Task<ActionResult<MesocyclesDto>> GetMesocycles(
        [FromQuery] DateOnly? start,
        [FromQuery] DateOnly? end,
        CancellationToken ct)
    {
        var mesocycles = await mesocycleService.GetMesocyclesAsync(CurrentUserId, start, end, ct);
        return Ok(mesocycles);
    }

    [HttpPut("mesocycles")]
    public async Task<IActionResult> SetMesocycle([FromBody] SetMesocycleRequest request, CancellationToken ct)
    {
        try
        {
            await mesocycleService.SetMesocycleAsync(CurrentUserId, request, ct);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpDelete("mesocycles")]
    public async Task<IActionResult> DeleteMesocycle([FromQuery] DateOnly start, CancellationToken ct)
    {
        var deleted = await mesocycleService.DeleteMesocycleAsync(CurrentUserId, start, ct);
        if (!deleted) return NotFound();
        return NoContent();
    }

    private static string BuildICalendar(TrainingCalendarDto calendar)
    {
        var sb = new StringBuilder();
        sb.AppendLine("BEGIN:VCALENDAR");
        sb.AppendLine("VERSION:2.0");
        sb.AppendLine("PRODID:-//SportInMe//Training Calendar//EN");

        foreach (var day in calendar.Weeks.SelectMany(x => x.Days))
        {
            foreach (var slot in day.Slots)
            {
                foreach (var workout in slot.Workouts)
                {
                    var start = GetSlotStart(day.Date, slot.DayTime);
                    var end = start.AddHours(1);
                    var summary = workout.Activities.Count == 0
                        ? "Workout"
                        : string.Join(", ", workout.Activities.Select(x => x.ActivityName));

                    sb.AppendLine("BEGIN:VEVENT");
                    sb.AppendLine($"UID:{workout.Id}@sportinme");
                    sb.AppendLine($"DTSTAMP:{DateTime.UtcNow:yyyyMMddTHHmmssZ}");
                    sb.AppendLine($"DTSTART:{start:yyyyMMddTHHmmss}");
                    sb.AppendLine($"DTEND:{end:yyyyMMddTHHmmss}");
                    sb.AppendLine($"SUMMARY:{EscapeICal(summary)}");
                    if (!string.IsNullOrWhiteSpace(workout.Description))
                        sb.AppendLine($"DESCRIPTION:{EscapeICal(workout.Description)}");
                    sb.AppendLine("END:VEVENT");
                }
            }
        }

        sb.AppendLine("END:VCALENDAR");
        return sb.ToString();
    }

    private static DateTime GetSlotStart(DateOnly date, int dayTime)
    {
        var time = dayTime switch
        {
            0 => new TimeOnly(8, 0),
            2 => new TimeOnly(13, 0),
            1 => new TimeOnly(18, 0),
            3 => new TimeOnly(21, 0),
            _ => new TimeOnly(8, 0)
        };
        return date.ToDateTime(time);
    }

    private static string EscapeICal(string value) => value
        .Replace("\\", "\\\\")
        .Replace(";", "\\;")
        .Replace(",", "\\,")
        .Replace("\r\n", "\\n")
        .Replace("\n", "\\n");
}
