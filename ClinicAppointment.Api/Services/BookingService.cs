
using ClinicAppointment.Api.Common;
using ClinicAppointment.Api.Domain;
using ClinicAppointment.Api.Dtos;
using ClinicAppointment.Api.Repositories;

namespace ClinicAppointment.Api.Services;

public class BookingService
{
    private readonly IAppointmentRepository _appointments;
    private readonly ISlotRepository _slots;
    private readonly IUserRepository _users;

    public BookingService(
        IAppointmentRepository appointments,
        ISlotRepository slots,
        IUserRepository users)
    {
        _appointments = appointments;
        _slots = slots;
        _users = users;
    }

    // Patient books an appointment.
    public async Task<Result<AppointmentDto>> BookAsync(
        int patientId,
        string role,
        CreateAppointmentRequest request,
        CancellationToken ct)
    {
        if (role != Roles.Patient)
            return Result<AppointmentDto>.Fail(Errors.NotYourAppointment);

        var slot = await _slots.GetSlotAsync(request.SlotId, ct);

        if (slot is null)
            return Result<AppointmentDto>.Fail(Errors.SlotNotFound);

        if (slot.StartUtc <= DateTime.UtcNow)
            return Result<AppointmentDto>.Fail(Errors.SlotInPast);

        var appointment = new Appointment
        {
            SlotId = slot.Id,
            PatientId = patientId,
            Reason = request.Reason,
            Status = AppointmentStatus.Requested,
            CreatedUtc = DateTime.UtcNow
        };

        // The repository performs the atomic check and save.
        // If another request already booked the slot, it returns null.
        var saved = await _appointments.TryBookAsync(appointment, ct);

        if (saved is null)
            return Result<AppointmentDto>.Fail(Errors.SlotTaken);

        return Result<AppointmentDto>.Ok(
            await MapToDtoAsync(saved, slot, ct));
    }

    // Patient owner or assigned clinician gets one appointment.
    public async Task<Result<AppointmentDto>> GetAsync(
        int appointmentId,
        int userId,
        string role,
        CancellationToken ct)
    {
        var appointment = await _appointments.GetAsync(appointmentId, ct);

        if (appointment is null)
            return Result<AppointmentDto>.Fail(Errors.AppointmentNotFound);

        var slot = await _slots.GetSlotAsync(appointment.SlotId, ct);

        if (slot is null)
            return Result<AppointmentDto>.Fail(Errors.SlotNotFound);

        var clinician = await _slots.GetClinicianAsync(slot.ClinicianId, ct);

        var isPatientOwner =
            role == Roles.Patient &&
            appointment.PatientId == userId;

        var isAssignedClinician =
            role == Roles.Clinician &&
            clinician?.UserId == userId;

        if (!isPatientOwner && !isAssignedClinician)
            return Result<AppointmentDto>.Fail(Errors.NotYourAppointment);

        return Result<AppointmentDto>.Ok(
            await MapToDtoAsync(appointment, slot, ct));
    }

    // Logged-in patient lists their own appointments.
    public async Task<Result<PagedResult<AppointmentDto>>> ListMineAsync(
        int patientId,
        string role,
        int page,
        int limit,
        CancellationToken ct)
    {
        if (role != Roles.Patient)
            return Result<PagedResult<AppointmentDto>>.Fail(
                Errors.NotYourAppointment);

        page = Math.Max(1, page);
        limit = Math.Clamp(limit, 1, 100);

        var result = await _appointments.ForPatientAsync(
            patientId, page, limit, ct);

        var items = new List<AppointmentDto>();

        foreach (var appointment in result.Items)
        {
            var slot = await _slots.GetSlotAsync(appointment.SlotId, ct);

            if (slot is null)
                continue;

            items.Add(await MapToDtoAsync(appointment, slot, ct));
        }

        return Result<PagedResult<AppointmentDto>>.Ok(
            new PagedResult<AppointmentDto>(
                items,
                result.Total,
                result.Page,
                result.Limit));
    }

    // Converts the appointment and its related data into the API response.
    private async Task<AppointmentDto> MapToDtoAsync(
        Appointment appointment,
        Slot slot,
        CancellationToken ct)
    {
        var clinician = await _slots.GetClinicianAsync(
            slot.ClinicianId, ct);

        var clinic = clinician is null
            ? null
            : await _slots.GetClinicAsync(clinician.ClinicId, ct);

        var clinicianUser = clinician is null
            ? null
            : await _users.GetAsync(clinician.UserId, ct);

        return new AppointmentDto(
            appointment.Id,
            $"APT-{appointment.Id:D6}",
            appointment.Status.ToString(),
            clinicianUser?.FullName ?? "Unknown clinician",
            clinic?.Area ?? "Unknown area",
            slot.StartUtc
        );
    }
}
