
using System.Security.Claims;
using ClinicAppointment.Api.Common;
using ClinicAppointment.Api.Domain;
using ClinicAppointment.Api.Dtos;
using ClinicAppointment.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicAppointment.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/appointments")]
public class AppointmentsController(BookingService booking) : ControllerBase
{
    private string Role => User.FindFirstValue(ClaimTypes.Role) ?? "";

    // Patient books an available appointment slot.
    [HttpPost]
    [Authorize(Roles = Roles.Patient)]
    [ProducesResponseType(201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<ActionResult<AppointmentDto>> Book(
        CreateAppointmentRequest request,
        CancellationToken ct) =>
        this.ToResponse(
            await booking.BookAsync(
                this.CurrentUserId(), Role, request, ct),
            201);

    // Patient owner or assigned clinician gets one appointment.
    [HttpGet("{id:int}")]
    [ProducesResponseType(200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<AppointmentDto>> Get(
        int id,
        CancellationToken ct) =>
        this.ToResponse(
            await booking.GetAsync(
                id, this.CurrentUserId(), Role, ct));

    // Logged-in patient lists their own appointments.
    // Default page size is 3.
    [HttpGet("mine")]
    [Authorize(Roles = Roles.Patient)]
    [ProducesResponseType(200)]
    [ProducesResponseType(401)]
    public async Task<ActionResult<PagedResult<AppointmentDto>>> Mine(
        [FromQuery] int page = 1,
        [FromQuery] int limit = 3,
        CancellationToken ct = default) =>
        this.ToResponse(
            await booking.ListMineAsync(
                this.CurrentUserId(), Role, page, limit, ct));
}
