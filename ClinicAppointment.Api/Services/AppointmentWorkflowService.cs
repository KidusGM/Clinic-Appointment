using ClinicAppointment.Api.Common;
using ClinicAppointment.Api.Domain;
using ClinicAppointment.Api.Dtos;
using ClinicAppointment.Api.Repositories;

namespace ClinicAppointment.Api.Services;

// Member 4: appointment status transitions.
// Requested -> Confirmed (clinician)
// Requested/Confirmed -> Cancelled (patient owner or clinician)
// Confirmed -> CheckedIn (clinician), Confirmed -> NoShow (clinician)
// CheckedIn -> Completed (clinician). Any other change returns 409.
public class AppointmentWorkflowService(
    IAppointmentRepository appointments,
    ISlotRepository slots,
    IEmailNotificationService email)
{
    // Real ownership lookup: Slot -> Clinician -> User.
    private async Task<int?> ClinicianUserIdForSlotAsync(
        int slotId, CancellationToken ct)
    {
        var slot = await slots.GetSlotAsync(slotId, ct);
        if (slot is null) return null;

        var clinician = await slots.GetClinicianAsync(slot.ClinicianId, ct);
        return clinician?.UserId;
    }

    public Task<Result<AppointmentWorkflowDto>> ConfirmAsync(
        int id, int userId, string role, CancellationToken ct) =>
        ChangeAsync(id, userId, role, AppointmentStatus.Confirmed, "confirmed", ct);

    public Task<Result<AppointmentWorkflowDto>> CancelAsync(
        int id, int userId, string role, CancellationToken ct) =>
        ChangeAsync(id, userId, role, AppointmentStatus.Cancelled, "cancelled", ct);

    public Task<Result<AppointmentWorkflowDto>> CheckInAsync(
        int id, int userId, string role, CancellationToken ct) =>
        ChangeAsync(id, userId, role, AppointmentStatus.CheckedIn, "checked in", ct);

    public Task<Result<AppointmentWorkflowDto>> CompleteAsync(
        int id, int userId, string role, CancellationToken ct) =>
        ChangeAsync(id, userId, role, AppointmentStatus.Completed, "completed", ct);

    public Task<Result<AppointmentWorkflowDto>> NoShowAsync(
        int id, int userId, string role, CancellationToken ct) =>
        ChangeAsync(id, userId, role, AppointmentStatus.NoShow, "marked as no-show", ct);

    private async Task<Result<AppointmentWorkflowDto>> ChangeAsync(
        int id, int userId, string role,
        AppointmentStatus target, string action, CancellationToken ct)
    {
        var appointment = await appointments.GetAsync(id, ct);
        if (appointment is null)
            return Result<AppointmentWorkflowDto>.Fail(Errors.AppointmentNotFound);

        var isPatientOwner = role == Roles.Patient && appointment.PatientId == userId;
        var clinicianUserId = await ClinicianUserIdForSlotAsync(
            appointment.SlotId, ct);
        var isSlotClinician = role == Roles.Clinician
            && clinicianUserId == userId;

        // 403 check: only the patient who booked, or the slot's clinician,
        // can change this appointment.
        if (!isPatientOwner && !isSlotClinician)
            return Result<AppointmentWorkflowDto>.Fail(Errors.NotYourAppointment);

        // Only cancel is open to the patient. The rest are clinician actions.
        if (target != AppointmentStatus.Cancelled && !isSlotClinician)
            return Result<AppointmentWorkflowDto>.Fail(Errors.NotYourAppointment);

        if (appointment.Status == target)
            return Result<AppointmentWorkflowDto>.Fail(AlreadyError(target));

        if (!IsLegal(appointment.Status, target))
            return Result<AppointmentWorkflowDto>.Fail(Errors.IllegalTransition);

        var updated = appointment with
        {
            Status = target,
            CancelledUtc = target == AppointmentStatus.Cancelled
                ? DateTime.UtcNow
                : appointment.CancelledUtc
        };
        await appointments.UpdateAsync(updated, ct);

        if (target is AppointmentStatus.Confirmed or AppointmentStatus.Cancelled)
            await email.NotifyAsync(updated, action, ct);

        return Result<AppointmentWorkflowDto>.Ok(
            new AppointmentWorkflowDto(updated.Id, updated.Status.ToString(), updated.CancelledUtc));
    }

    private static bool IsLegal(AppointmentStatus from, AppointmentStatus target) =>
        (from, target) switch
        {
            (AppointmentStatus.Requested, AppointmentStatus.Confirmed) => true,
            (AppointmentStatus.Requested, AppointmentStatus.Cancelled) => true,
            (AppointmentStatus.Confirmed, AppointmentStatus.Cancelled) => true,
            (AppointmentStatus.Confirmed, AppointmentStatus.CheckedIn) => true,
            (AppointmentStatus.Confirmed, AppointmentStatus.NoShow) => true,
            (AppointmentStatus.CheckedIn, AppointmentStatus.Completed) => true,
            _ => false
        };

    private static Error AlreadyError(AppointmentStatus target) => target switch
    {
        AppointmentStatus.Confirmed => Errors.AlreadyConfirmed,
        AppointmentStatus.CheckedIn => Errors.AlreadyCheckedIn,
        AppointmentStatus.Completed => Errors.AlreadyCompleted,
        AppointmentStatus.Cancelled => Errors.AlreadyCancelled,
        AppointmentStatus.NoShow => Errors.AlreadyNoShow,
        _ => Errors.IllegalTransition
    };
}
