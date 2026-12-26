using System.Security.Claims;
using ClinicAppointment.Api.Common;
using ClinicAppointment.Api.Dtos;
using ClinicAppointment.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicAppointment.Api.Controllers;

// Member 4: workflow endpoints. Login required (FallbackPolicy).
// Confirm/check-in/complete/no-show: slot clinician only.
// Cancel: patient owner or slot clinician.
// Errors: 403 NOT_YOUR_APPOINTMENT, 404 APPOINTMENT_NOT_FOUND,
// 409 ALREADY_* / ILLEGAL_TRANSITION.
[Authorize]
[ApiController]
[Route("api/v1/appointments")]
public class AppointmentWorkflowController(AppointmentWorkflowService workflow) : ControllerBase
{
    private string Role => User.FindFirstValue(ClaimTypes.Role) ?? "";

    [HttpPost("{id:int}/confirm")]
    [ProducesResponseType(200), ProducesResponseType(401), ProducesResponseType(403),
     ProducesResponseType(404), ProducesResponseType(409)]
    public async Task<ActionResult<AppointmentWorkflowDto>> Confirm(int id, CancellationToken ct) =>
        this.ToResponse(await workflow.ConfirmAsync(id, this.CurrentUserId(), Role, ct));

    [HttpPost("{id:int}/cancel")]
    [ProducesResponseType(200), ProducesResponseType(401), ProducesResponseType(403),
     ProducesResponseType(404), ProducesResponseType(409)]
    public async Task<ActionResult<AppointmentWorkflowDto>> Cancel(int id, CancellationToken ct) =>
        this.ToResponse(await workflow.CancelAsync(id, this.CurrentUserId(), Role, ct));

    [HttpPost("{id:int}/check-in")]
    [ProducesResponseType(200), ProducesResponseType(401), ProducesResponseType(403),
     ProducesResponseType(404), ProducesResponseType(409)]
    public async Task<ActionResult<AppointmentWorkflowDto>> CheckIn(int id, CancellationToken ct) =>
        this.ToResponse(await workflow.CheckInAsync(id, this.CurrentUserId(), Role, ct));

    [HttpPost("{id:int}/complete")]
    [ProducesResponseType(200), ProducesResponseType(401), ProducesResponseType(403),
     ProducesResponseType(404), ProducesResponseType(409)]
    public async Task<ActionResult<AppointmentWorkflowDto>> Complete(int id, CancellationToken ct) =>
        this.ToResponse(await workflow.CompleteAsync(id, this.CurrentUserId(), Role, ct));

    [HttpPost("{id:int}/no-show")]
    [ProducesResponseType(200), ProducesResponseType(401), ProducesResponseType(403),
     ProducesResponseType(404), ProducesResponseType(409)]
    public async Task<ActionResult<AppointmentWorkflowDto>> NoShow(int id, CancellationToken ct) =>
        this.ToResponse(await workflow.NoShowAsync(id, this.CurrentUserId(), Role, ct));
}
