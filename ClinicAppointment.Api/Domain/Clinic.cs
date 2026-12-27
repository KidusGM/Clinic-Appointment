namespace ClinicAppointment.Api.Domain;

public record Clinic
{
    public int Id { get; init; }
    public string Name { get; init; } = "";
    public string Area { get; init; } = "";
}