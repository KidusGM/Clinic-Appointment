
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using ClinicAppointment.Api.Common;
using ClinicAppointment.Api.Domain;
using ClinicAppointment.Api.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicAppointment.Api.Controllers;

public record ClinicianResponse(
    int Id,
    int UserId,
    string Name,
    int ClinicId,
    string Speciality,
    string ClinicName,
    string Area);

public record SlotResponse(
    int Id,
    int ClinicianId,
    DateTime StartUtc,
    int DurationMin);

public record CreateSlotRequest(
    [Required] DateTime StartUtc,
    [Range(15, 240)] int DurationMin);

[Authorize]
[ApiController]
public class CliniciansController(
    ISlotRepository repository,
    IUserRepository userRepository) : ControllerBase
{
    private string Role => User.FindFirstValue(ClaimTypes.Role) ?? "";

    [HttpGet("api/v1/clinicians")]
    public async Task<ActionResult<PagedResult<ClinicianResponse>>> GetClinicians(
        [FromQuery] int page = 1,
        [FromQuery] int limit = 10,
        CancellationToken ct = default)
    {
        if (page < 1 || limit < 1 || limit > 100)
            return BadRequest(new
            {
                code = Errors.ValidationFailed.Code,
                message = "Page must be at least 1 and limit must be between 1 and 100."
            });

        var result = await repository.GetCliniciansAsync(page, limit, ct);

        var items = new List<ClinicianResponse>();

        foreach (var clinician in result.Items)
        {
            var user = await userRepository.GetAsync(clinician.UserId, ct);
            var clinic = await repository.GetClinicAsync(clinician.ClinicId, ct);

            items.Add(new ClinicianResponse(
                clinician.Id,
                clinician.UserId,
                user?.FullName ?? "Unknown Clinician",
                clinician.ClinicId,
                clinician.Speciality,
                clinic?.Name ?? "",
                clinic?.Area ?? ""));
        }

        return Ok(new PagedResult<ClinicianResponse>(
            items, result.TotalCount, page, limit));
    }

    [HttpGet("api/v1/clinicians/{id:int}")]
    public async Task<ActionResult<ClinicianResponse>> GetClinician(
        int id,
        CancellationToken ct)
    {
        var clinician = await repository.GetClinicianAsync(id, ct);

        if (clinician is null)
            return NotFound(new
            {
                code = Errors.ClinicianNotFound.Code,
                message = Errors.ClinicianNotFound.Message
            });

        var user = await userRepository.GetAsync(clinician.UserId, ct);
        var clinic = await repository.GetClinicAsync(clinician.ClinicId, ct);

        return Ok(new ClinicianResponse(
            clinician.Id,
            clinician.UserId,
            user?.FullName ?? "Unknown Clinician",
            clinician.ClinicId,
            clinician.Speciality,
            clinic?.Name ?? "",
            clinic?.Area ?? ""));
    }

    [HttpGet("api/v1/slots")]
    public async Task<ActionResult<PagedResult<SlotResponse>>> GetSlots(
        [FromQuery] int? clinicianId,
        [FromQuery] int page = 1,
        [FromQuery] int limit = 10,
        CancellationToken ct = default)
    {
        if (page < 1 || limit < 1 || limit > 100)
            return BadRequest(new
            {
                code = Errors.ValidationFailed.Code,
                message = "Page must be at least 1 and limit must be between 1 and 100."
            });

        if (clinicianId.HasValue &&
            await repository.GetClinicianAsync(clinicianId.Value, ct) is null)
        {
            return NotFound(new
            {
                code = Errors.ClinicianNotFound.Code,
                message = Errors.ClinicianNotFound.Message
            });
        }

        var result = await repository.GetSlotsAsync(
            clinicianId, page, limit, ct);

        var items = result.Items
            .Select(s => new SlotResponse(
                s.Id,
                s.ClinicianId,
                s.StartUtc,
                s.DurationMin))
            .ToList();

        return Ok(new PagedResult<SlotResponse>(
            items, result.TotalCount, page, limit));
    }

    [HttpPost("api/v1/clinicians/{id:int}/slots")]
    [Authorize(Roles = Roles.Clinician)]
    public async Task<ActionResult<SlotResponse>> CreateSlot(
        int id,
        CreateSlotRequest request,
        CancellationToken ct)
    {
        var clinician = await repository.GetClinicianAsync(id, ct);

        if (clinician is null)
            return NotFound(new
            {
                code = Errors.ClinicianNotFound.Code,
                message = Errors.ClinicianNotFound.Message
            });

        if (clinician.UserId != this.CurrentUserId())
            return Forbid();

        var startUtc = request.StartUtc;

        if (startUtc.Kind != DateTimeKind.Utc)
            return BadRequest(new
            {
                code = Errors.ValidationFailed.Code,
                message = "StartUtc must be supplied in UTC."
            });

        if (startUtc <= DateTime.UtcNow)
            return BadRequest(new
            {
                code = Errors.SlotInPast.Code,
                message = Errors.SlotInPast.Message
            });

        if (request.DurationMin < 15 || request.DurationMin > 240)
            return BadRequest(new
            {
                code = Errors.ValidationFailed.Code,
                message = "Duration must be between 15 and 240 minutes."
            });

        var slot = new Slot
        {
            ClinicianId = id,
            StartUtc = startUtc,
            DurationMin = request.DurationMin
        };

        var created = await repository.TryCreateSlotAsync(slot, ct);

        if (created is null)
            return Conflict(new
            {
                code = Errors.SlotOverlap.Code,
                message = Errors.SlotOverlap.Message
            });

        return StatusCode(201, new SlotResponse(
            created.Id,
            created.ClinicianId,
            created.StartUtc,
            created.DurationMin));
    }
}
