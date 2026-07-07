using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportInMe.ApiContracts.Training;
using SportInMe.Logic.Training;

namespace SportInMe.ApiHost.Controllers;

[ApiController]
[Route("api/coach-notes")]
[Authorize]
public sealed class CoachNotesController(CoachNotesService service) : ControllerBase
{
    private Guid CurrentUserId => Guid.Parse(
        User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")!);

    [HttpGet]
    public async Task<ActionResult<List<CoachNoteDto>>> GetRange(
        [FromQuery] DateOnly start,
        [FromQuery] DateOnly end,
        CancellationToken ct) =>
        Ok(await service.GetRangeAsync(CurrentUserId, start, end, CurrentUserId, ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CoachNoteDto>> Get(Guid id, CancellationToken ct)
    {
        var note = await service.GetByIdAsync(CurrentUserId, id, ct);
        return note is null ? NotFound() : Ok(note);
    }

    [HttpPost]
    public async Task<ActionResult<CoachNoteDto>> Create([FromBody] SaveCoachNoteRequest request, CancellationToken ct)
    {
        var note = await service.CreateAsync(CurrentUserId, CurrentUserId, request, ct);
        return CreatedAtAction(nameof(Get), new { id = note.Id }, note);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<CoachNoteDto>> Update(Guid id, [FromBody] SaveCoachNoteRequest request, CancellationToken ct)
    {
        var note = await service.UpdateAsync(CurrentUserId, id, request, ct);
        return note is null ? NotFound() : Ok(note);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var deleted = await service.DeleteAsync(CurrentUserId, id, ct);
        return deleted ? NoContent() : NotFound();
    }
}
