using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportInMe.ApiContracts.Training;
using SportInMe.Logic.Training;

namespace SportInMe.ApiHost.Controllers;

[ApiController]
[Route("api/zones")]
[Authorize]
public sealed class ZonesController(ZonesService service) : ControllerBase
{
    private Guid CurrentUserId => Guid.Parse(
        User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")!);

    [HttpGet]
    public async Task<ActionResult<UserZonesDto>> Get([FromQuery] int? zoneTypeId, CancellationToken ct) =>
        Ok(await service.GetUserZonesAsync(CurrentUserId, zoneTypeId, ct));

    [HttpPut]
    public async Task<IActionResult> Save([FromBody] SaveUserZonesRequest request, CancellationToken ct)
    {
        await service.SaveUserZonesAsync(CurrentUserId, request, ct);
        return NoContent();
    }
}
