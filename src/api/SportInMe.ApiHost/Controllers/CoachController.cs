using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportInMe.ApiContracts.Coach;
using SportInMe.Logic.Coach;

namespace SportInMe.ApiHost.Controllers;

[ApiController]
[Route("api/coach")]
[Authorize]
public sealed class CoachController(CoachService coachService) : ControllerBase
{
    private Guid CurrentUserId => Guid.Parse(
        User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")!);

    [HttpGet("trainers")]
    public async Task<ActionResult<TrainersListDto>> GetTrainers(CancellationToken ct)
    {
        var trainers = await coachService.GetTrainersAsync(CurrentUserId, ct);
        return Ok(trainers);
    }

    [HttpGet("sportsmen")]
    public async Task<ActionResult<SportsmenListDto>> GetSportsmen(
        [FromQuery] Guid? trainerId,
        [FromQuery] DateOnly? weekStart,
        CancellationToken ct)
    {
        try
        {
            var sportsmen = await coachService.GetSportsmenAsync(CurrentUserId, trainerId, weekStart, ct);
            return Ok(sportsmen);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }
}
