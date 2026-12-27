namespace ClinicAppointment.Api.Domain;

public record Slot
{
    public int Id { get; init; }
    public int ClinicianId { get; init; }
    public DateTime StartUtc { get; init; }
    public int DurationMin { get; init; }
}