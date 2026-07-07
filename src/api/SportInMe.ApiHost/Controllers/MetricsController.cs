using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportInMe.ApiContracts.Training;
using SportInMe.Core.Entities;
using SportInMe.Logic.Training;

namespace SportInMe.ApiHost.Controllers;

[ApiController]
[Route("api/metrics")]
[Authorize]
public sealed class MetricsController(MetricsService service) : ControllerBase
{
    private Guid CurrentUserId => Guid.Parse(
        User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")!);

    [HttpGet("user")]
    public async Task<ActionResult<UserMetricsDto>> GetUserMetrics(CancellationToken ct) =>
        Ok(await service.GetUserMetricsAsync(CurrentUserId, ct));

    [HttpPut("user")]
    public async Task<IActionResult> SaveUserMetrics([FromBody] SaveUserMetricsRequest request, CancellationToken ct)
    {
        await service.SaveUserMetricsAsync(CurrentUserId, request, ct);
        return NoContent();
    }

    [HttpGet("values")]
    public async Task<ActionResult<MetricValuesDto>> GetValues(
        [FromQuery] DateOnly date,
        [FromQuery] int dayTime,
        CancellationToken ct) =>
        Ok(await service.GetValuesAsync(CurrentUserId, date, (WorkoutDayTime)dayTime, ct));

    [HttpPut("values")]
    public async Task<IActionResult> SaveValues([FromBody] SaveMetricValuesRequest request, CancellationToken ct)
    {
        await service.SaveValuesAsync(CurrentUserId, request, ct);
        return NoContent();
    }

    [HttpDelete("values")]
    public async Task<IActionResult> DeleteValues(
        [FromQuery] DateOnly date,
        [FromQuery] int dayTime,
        CancellationToken ct)
    {
        await service.DeleteValuesAsync(CurrentUserId, date, (WorkoutDayTime)dayTime, ct);
        return NoContent();
    }
}
