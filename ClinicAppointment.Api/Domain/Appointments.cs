namespace ClinicAppointment.Api.Domain;

// Member 3 (booking) and Member 4 (workflow) share this file.
// Agreed 2026-12-26: Member 4 writes it, Member 3 uses it.
public enum AppointmentStatus
{
    Requested,
    Confirmed,
    CheckedIn,
    Completed,
    Cancelled,
    NoShow
}

public record Appointment
{
    public int Id { get; init; }
    public int SlotId { get; init; }
    public int PatientId { get; init; } // User.Id of the patient
    public string? Reason { get; init; }
    public AppointmentStatus Status { get; init; } = AppointmentStatus.Requested;
    public DateTime CreatedUtc { get; init; }
    public DateTime? CancelledUtc { get; init; }
}
