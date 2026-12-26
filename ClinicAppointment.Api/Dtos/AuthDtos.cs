using System.ComponentModel.DataAnnotations;

namespace ClinicAppointment.Api.Dtos;

// No Role here: every registered account is a patient.
public record RegisterRequest(
    [Required, RegularExpression(@"^09\d{8}$")] string Phone,
    [Required, StringLength(80, MinimumLength = 2)] string FullName,
    [Required, StringLength(100, MinimumLength = 8)] string Password);
public record LoginRequest([Required] string Phone, [Required, MaxLength(100)] string Password);
public record RefreshRequest([Required] string RefreshToken);
public record UserDto(int Id, string FullName, string Role);
public record TokenDto(string AccessToken, string RefreshToken);
