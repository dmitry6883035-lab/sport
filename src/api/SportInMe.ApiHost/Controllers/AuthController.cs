using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SportInMe.ApiContracts.Auth;
using SportInMe.Core.Entities;
using SportInMe.Data.Db;
using SportInMe.Logic.Auth;

namespace SportInMe.ApiHost.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(
    UserManager<AppUser> userManager,
    JwtService jwtService,
    IConfiguration config) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<TokenResponse>> Register([FromBody] RegisterRequest req)
    {
        if (!Enum.TryParse<UserRole>(req.Role, ignoreCase: true, out var role))
            role = UserRole.Athlete;

        var user = new AppUser
        {
            Id = Guid.NewGuid(),
            Email = req.Email,
            UserName = req.Email,
            DisplayName = req.DisplayName,
            Role = role,
            CreatedAt = DateTime.UtcNow
        };
        var result = await userManager.CreateAsync(user, req.Password);
        if (!result.Succeeded)
            return BadRequest(new { errors = result.Errors.Select(e => e.Description) });

        return Ok(BuildTokenResponse(user));
    }

    [HttpPost("login")]
    public async Task<ActionResult<TokenResponse>> Login([FromBody] LoginRequest req)
    {
        var user = await userManager.FindByEmailAsync(req.Email);
        if (user is null)
            return Unauthorized(new { error = "Invalid credentials" });

        var passwordValid = await userManager.CheckPasswordAsync(user, req.Password);
        if (!passwordValid
            && user.PasswordHash?.StartsWith("LEGACY:", StringComparison.Ordinal) == true
            && LegacyPasswordHasher.Verify(user.PasswordHash["LEGACY:".Length..], req.Password, user.Email ?? req.Email))
        {
            passwordValid = true;
        }

        if (!passwordValid)
            return Unauthorized(new { error = "Invalid credentials" });

        return Ok(BuildTokenResponse(user));
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<UserProfileDto>> Me()
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub")!);
        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null) return NotFound();
        return Ok(new UserProfileDto
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty,
            DisplayName = user.DisplayName,
            Role = user.Role.ToString()
        });
    }

    [HttpPut("me")]
    [Authorize]
    public async Task<ActionResult<UserProfileDto>> UpdateMe([FromBody] UpdateProfileRequest req)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub")!);
        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null) return NotFound();
        user.DisplayName = req.DisplayName.Trim();
        await userManager.UpdateAsync(user);
        return Ok(new UserProfileDto
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty,
            DisplayName = user.DisplayName,
            Role = user.Role.ToString()
        });
    }

    [HttpGet("external/{provider}")]
    public IActionResult ExternalLogin(string provider, [FromQuery] string? returnUrl = null)
    {
        var redirectUrl = Url.Action(nameof(ExternalCallback), new { provider, returnUrl });
        var props = new AuthenticationProperties { RedirectUri = redirectUrl };
        return Challenge(props, provider);
    }

    [HttpGet("external/{provider}/callback")]
    public async Task<IActionResult> ExternalCallback(string provider, [FromQuery] string? returnUrl = null)
    {
        var result = await HttpContext.AuthenticateAsync(provider);
        if (!result.Succeeded) return BadRequest("External auth failed");

        var externalId = result.Principal!.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var email = result.Principal.FindFirstValue(ClaimTypes.Email) ?? $"{provider}_{externalId}@noemail.local";
        var displayName = result.Principal.FindFirstValue(ClaimTypes.Name) ?? email;

        var loginInfo = new UserLoginInfo(provider, externalId, provider);
        var user = await userManager.FindByLoginAsync(provider, externalId);

        if (user is null)
        {
            user = await userManager.FindByEmailAsync(email);
            if (user is null)
            {
                user = new AppUser
                {
                    Id = Guid.NewGuid(),
                    Email = email,
                    UserName = email,
                    DisplayName = displayName,
                    Role = UserRole.Athlete,
                    CreatedAt = DateTime.UtcNow
                };
                await userManager.CreateAsync(user);
            }
            await userManager.AddLoginAsync(user, loginInfo);
        }

        var (token, expiresIn) = jwtService.GenerateToken(user);
        var frontendUrl = config["FrontendUrl"] ?? "http://localhost:5000";
        return Redirect($"{frontendUrl}/auth/callback?token={token}&expires_in={expiresIn}");
    }

    private TokenResponse BuildTokenResponse(AppUser user)
    {
        var (token, expiresIn) = jwtService.GenerateToken(user);
        return new TokenResponse
        {
            AccessToken = token,
            ExpiresIn = expiresIn,
            User = new UserProfileDto
            {
                Id = user.Id,
                Email = user.Email ?? string.Empty,
                DisplayName = user.DisplayName,
                Role = user.Role.ToString()
            }
        };
    }
}
