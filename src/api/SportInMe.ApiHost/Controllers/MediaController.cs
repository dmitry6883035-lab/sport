using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportInMe.Logic.Media;

namespace SportInMe.ApiHost.Controllers;

[ApiController]
[Route("Media")]
[AllowAnonymous]
public sealed class MediaController(MediaService service) : ControllerBase
{
    [HttpGet("Img/{id:int}")]
    [ResponseCache(Duration = 86400, Location = ResponseCacheLocation.Any, VaryByQueryKeys = ["size"])]
    public async Task<IActionResult> Img(int id, [FromQuery] string? size, CancellationToken ct)
    {
        if (!LegacyImageSizeExtensions.TryParse(size, out var imageSize))
            return BadRequest("Unknown image size.");

        var result = await service.GetImageAsync(id, imageSize, ct);
        if (result is null) return NotFound();

        return File(result.Value.Body, result.Value.ContentType);
    }
}
