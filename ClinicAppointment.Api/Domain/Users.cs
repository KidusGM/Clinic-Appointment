namespace ClinicAppointment.Api.Domain;

public static class Roles
{
    public const string Patient = "Patient";
    public const string Clinician = "Clinician";
}

public record User
{
    public int Id { get; init; }
    public string Phone { get; init; } = "";
    public string FullName { get; init; } = "";
    public string Role { get; init; } = Roles.Patient;
    public string PasswordHash { get; set; } = "";
    public DateTime CreatedUtc { get; init; }
}

public record RefreshToken
{
    public int Id { get; init; }
    public int UserId { get; init; }
    public string TokenHash { get; init; } = "";
    public DateTime ExpiresUtc { get; init; }
    public DateTime? RevokedUtc { get; set; }
    public int? ReplacedById { get; set; }
}
