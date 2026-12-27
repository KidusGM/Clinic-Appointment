using ClinicAppointment.Api.Common;
using ClinicAppointment.Api.Dtos;
using ClinicAppointment.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace ClinicAppointment.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/auth")]
[Tags("Auth")]
public class AuthController(AuthService auth) : ControllerBase
{
    /// <summary>Registers a new patient.</summary>
    /// <response code="201">Account created.</response>
    /// <response code="400">VALIDATION_FAILED</response>
    /// <response code="409">PHONE_ALREADY_REGISTERED</response>
    /// <response code="429">RATE_LIMITED</response>
    [AllowAnonymous, EnableRateLimiting("auth"), HttpPost("register")]
    [ProducesResponseType(typeof(UserDto), 201), ProducesResponseType(400), ProducesResponseType(409), ProducesResponseType(429)]
    public async Task<ActionResult<UserDto>> Register(RegisterRequest r, CancellationToken ct) =>
        this.ToResponse(await auth.RegisterAsync(r, ct), 201);

    /// <summary>Logs in and returns an access token and a refresh token.</summary>
    /// <response code="200">Logged in.</response>
    /// <response code="400">VALIDATION_FAILED</response>
    /// <response code="401">INVALID_CREDENTIALS</response>
    /// <response code="429">RATE_LIMITED</response>
    [AllowAnonymous, EnableRateLimiting("auth"), HttpPost("login")]
    [ProducesResponseType(typeof(TokenDto), 200), ProducesResponseType(400), ProducesResponseType(401), ProducesResponseType(429)]
    public async Task<ActionResult<TokenDto>> Login(LoginRequest r, CancellationToken ct) =>
        this.ToResponse(await auth.LoginAsync(r, ct));

    /// <summary>Swaps a refresh token for a new pair. Each token works once.</summary>
    /// <response code="200">New tokens issued.</response>
    /// <response code="400">VALIDATION_FAILED</response>
    /// <response code="401">INVALID_REFRESH_TOKEN</response>
    [AllowAnonymous, HttpPost("refresh")]
    [ProducesResponseType(typeof(TokenDto), 200), ProducesResponseType(400), ProducesResponseType(401)]
    public async Task<ActionResult<TokenDto>> Refresh(RefreshRequest r, CancellationToken ct) =>
        this.ToResponse(await auth.RefreshAsync(r.RefreshToken, ct));

    /// <summary>Revokes your refresh token.</summary>
    /// <response code="204">Logged out.</response>
    /// <response code="400">VALIDATION_FAILED</response>
    /// <response code="401">UNAUTHORIZED</response>
    [HttpPost("logout")]
    [ProducesResponseType(204), ProducesResponseType(400), ProducesResponseType(401)]
    public async Task<IActionResult> Logout(RefreshRequest r, CancellationToken ct)
    {
        await auth.LogoutAsync(r.RefreshToken, this.CurrentUserId(), ct);
        return NoContent();
    }
}
