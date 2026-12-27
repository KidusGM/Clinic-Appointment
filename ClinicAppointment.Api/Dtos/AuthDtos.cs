using System.ComponentModel.DataAnnotations;

namespace ClinicAppointment.Api.Dtos;

// No Role here: every registered account is a patient.
/// <summary>A new patient account.</summary>
/// <param name="Phone" example="0911000099">Ethiopian mobile number, 09xxxxxxxx.</param>
/// <param name="FullName" example="Sara Kebede">Full name.</param>
/// <param name="Password" example="Passw0rd!">At least 8 characters.</param>
public record RegisterRequest(
    [Required, RegularExpression(@"^09\d{8}$")] string Phone,
    [Required, StringLength(80, MinimumLength = 2)] string FullName,
    [Required, StringLength(100, MinimumLength = 8)] string Password);

/// <param name="Phone" example="0911000001">Registered phone number.</param>
/// <param name="Password" example="Passw0rd!">Account password.</param>
public record LoginRequest([Required] string Phone, [Required, MaxLength(100)] string Password);

/// <param name="RefreshToken" example="paste-your-refresh-token">Token from login or refresh.</param>
public record RefreshRequest([Required] string RefreshToken);

public record UserDto(int Id, string FullName, string Role);
public record TokenDto(string AccessToken, string RefreshToken);
