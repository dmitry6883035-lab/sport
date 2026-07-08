using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportInMe.ApiContracts.Teams;
using SportInMe.Logic.Teams;

namespace SportInMe.ApiHost.Controllers;

[ApiController]
[Route("api/teams")]
[Authorize]
public sealed class TeamsController(TeamsService teamsService) : ControllerBase
{
    private Guid CurrentUserId => Guid.Parse(
        User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")!);

    [HttpGet]
    public async Task<ActionResult<CoachingCompanyListItemDto[]>> GetCompanies(CancellationToken ct)
    {
        var companies = await teamsService.GetCompaniesAsync(CurrentUserId, ct);
        return Ok(companies);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CoachingCompanyDetailDto>> GetCompany(Guid id, CancellationToken ct)
    {
        var company = await teamsService.GetCompanyAsync(CurrentUserId, id, ct);
        if (company is null) return NotFound();
        return Ok(company);
    }
}
