namespace ClinicAppointment.Api.Dtos;

// Member 4 workflow response: the appointment after a status change.
public record AppointmentWorkflowDto(
    int Id, string Status, DateTime? CancelledUtc);
