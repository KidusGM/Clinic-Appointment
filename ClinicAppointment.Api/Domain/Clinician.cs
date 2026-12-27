namespace ClinicAppointment.Api.Domain;

public record Clinician
{
    public int Id { get; init; }
    public int UserId { get; init; }
    public int ClinicId { get; init; }
    public string Speciality { get; init; } = "";
}