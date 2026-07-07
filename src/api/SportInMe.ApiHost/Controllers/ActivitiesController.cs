using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportInMe.ApiContracts.Activities;
using SportInMe.Logic.Activities;

namespace SportInMe.ApiHost.Controllers;

[ApiController]
[Route("api/activities")]
[Authorize]
public sealed class ActivitiesController(ActivityService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ActivitiesListResponse>> GetAll(CancellationToken ct)
    {
        var activities = await service.GetAllAsync(ct);
        return Ok(new ActivitiesListResponse { Activities = activities });
    }

    [HttpGet("places")]
    public async Task<ActionResult<List<ActivityPlaceDto>>> GetPlaces([FromQuery] int? activityId, CancellationToken ct)
    {
        var places = await service.GetPlacesAsync(activityId, ct);
        return Ok(places);
    }
}
