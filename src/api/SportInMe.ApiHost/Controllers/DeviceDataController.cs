using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportInMe.ApiContracts.Training;
using SportInMe.Core.Entities;
using SportInMe.Logic.Training;

namespace SportInMe.ApiHost.Controllers;

[ApiController]
[Route("api/device-data")]
[Authorize]
public sealed class DeviceDataController(DeviceDataService service) : ControllerBase
{
    private Guid CurrentUserId => Guid.Parse(
        User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")!);

    [HttpGet]
    public async Task<ActionResult<DeviceDataListDto>> List(
        [FromQuery] int page = 1,
        [FromQuery] int? pageSize = null,
        CancellationToken ct = default) =>
        Ok(await service.GetListAsync(CurrentUserId, page, pageSize, ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<DeviceDataDetailsDto>> Details(Guid id, CancellationToken ct)
    {
        var item = await service.GetDetailsAsync(CurrentUserId, id, ct);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost("upload")]
    [RequestSizeLimit(50_000_000)]
    public async Task<ActionResult<DeviceDataDetailsDto>> Upload(IFormFile file, CancellationToken ct)
    {
        if (file.Length == 0) return BadRequest(new { error = "Empty file." });

        await using var stream = file.OpenReadStream();
        using var memory = new MemoryStream();
        await stream.CopyToAsync(memory, ct);
        var item = await service.CreateFromUploadAsync(
            CurrentUserId,
            file.FileName,
            file.ContentType,
            file.Length,
            memory.ToArray(),
            ct);

        return CreatedAtAction(nameof(Details), new { id = item.Id }, item);
    }

    [HttpPost("{id:guid}/recalculate")]
    public async Task<IActionResult> Recalculate(Guid id, CancellationToken ct)
    {
        var ok = await service.SetStatusAsync(CurrentUserId, id, DeviceDataParseStatus.New, ct);
        return ok ? NoContent() : NotFound();
    }

    [HttpPost("{id:guid}/attention")]
    public async Task<IActionResult> Attention(Guid id, CancellationToken ct)
    {
        var ok = await service.SetStatusAsync(CurrentUserId, id, DeviceDataParseStatus.Attention, ct);
        return ok ? NoContent() : NotFound();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var ok = await service.SetStatusAsync(CurrentUserId, id, DeviceDataParseStatus.Delete, ct);
        return ok ? NoContent() : NotFound();
    }
}
