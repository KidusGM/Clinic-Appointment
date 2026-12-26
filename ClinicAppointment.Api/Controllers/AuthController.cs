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
public class AuthController(AuthService auth) : ControllerBase
{
    [AllowAnonymous, EnableRateLimiting("auth"), HttpPost("register")]
    [ProducesResponseType(201), ProducesResponseType(400), ProducesResponseType(409), ProducesResponseType(429)]
    public async Task<ActionResult<UserDto>> Register(RegisterRequest r, CancellationToken ct) =>
        this.ToResponse(await auth.RegisterAsync(r, ct), 201);

    [AllowAnonymous, EnableRateLimiting("auth"), HttpPost("login")]
    [ProducesResponseType(200), ProducesResponseType(400), ProducesResponseType(401), ProducesResponseType(429)]
    public async Task<ActionResult<TokenDto>> Login(LoginRequest r, CancellationToken ct) =>
        this.ToResponse(await auth.LoginAsync(r, ct));

    [AllowAnonymous, HttpPost("refresh")]
    [ProducesResponseType(200), ProducesResponseType(400), ProducesResponseType(401)]
    public async Task<ActionResult<TokenDto>> Refresh(RefreshRequest r, CancellationToken ct) =>
        this.ToResponse(await auth.RefreshAsync(r.RefreshToken, ct));

    [HttpPost("logout")]
    [ProducesResponseType(204), ProducesResponseType(400), ProducesResponseType(401)]
    public async Task<IActionResult> Logout(RefreshRequest r, CancellationToken ct)
    {
        await auth.LogoutAsync(r.RefreshToken, this.CurrentUserId(), ct);
        return NoContent();
    }
}
