
using System.ComponentModel.DataAnnotations;

namespace ClinicAppointment.Api.Dtos;

public record CreateAppointmentRequest
{
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "A valid SlotId is required.")]
    public int SlotId { get; init; }

    [StringLength(280, ErrorMessage = "Reason cannot exceed 280 characters.")]
    public string? Reason { get; init; }
}

public record AppointmentDto(
    int Id,
    string Reference,
    string Status,
    string ClinicianName,
    string ClinicArea,
    DateTime StartUtc
);
