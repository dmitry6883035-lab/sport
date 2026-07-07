using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportInMe.ApiContracts.Training;
using SportInMe.Core.Entities;
using SportInMe.Logic.Training;

namespace SportInMe.ApiHost.Controllers;

[ApiController]
[Route("api/statistics")]
[Authorize]
public sealed class StatisticsController(StatisticsService service) : ControllerBase
{
    private Guid CurrentUserId => Guid.Parse(
        User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")!);

    [HttpGet("planned-actual")]
    public async Task<ActionResult<PlannedActualStatisticsDto>> PlannedActual(
        [FromQuery] DateOnly start,
        [FromQuery] DateOnly end,
        CancellationToken ct) =>
        Ok(await service.GetPlannedActualAsync(CurrentUserId, start, end, ct));

    [HttpGet("planned-actual/export")]
    public async Task<IActionResult> PlannedActualExport(
        [FromQuery] DateOnly start,
        [FromQuery] DateOnly end,
        CancellationToken ct)
    {
        var stats = await service.GetPlannedActualAsync(CurrentUserId, start, end, ct);
        return File(StatisticsService.ToCsv(stats), "text/csv", "planned-actual.csv");
    }

    [HttpGet("metrics")]
    public async Task<ActionResult<MetricsStatisticsDto>> Metrics(
        [FromQuery] DateOnly start,
        [FromQuery] DateOnly end,
        [FromQuery] int dayTime,
        CancellationToken ct) =>
        Ok(await service.GetMetricsAsync(CurrentUserId, start, end, (WorkoutDayTime)dayTime, ct));

    [HttpGet("metrics/export")]
    public async Task<IActionResult> MetricsExport(
        [FromQuery] DateOnly start,
        [FromQuery] DateOnly end,
        [FromQuery] int dayTime,
        CancellationToken ct)
    {
        var stats = await service.GetMetricsAsync(CurrentUserId, start, end, (WorkoutDayTime)dayTime, ct);
        return File(StatisticsService.ToCsv(stats), "text/csv", "metrics.csv");
    }
}
