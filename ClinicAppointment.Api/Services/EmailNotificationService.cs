using ClinicAppointment.Api.Domain;

namespace ClinicAppointment.Api.Services;

// Member 4: email notification for workflow changes.
// V1 logs the message. No mail server or password is stored in the repo;
// a real SMTP sender can replace this class later without changing callers.
public interface IEmailNotificationService
{
    Task NotifyAsync(Appointment appointment, string action, CancellationToken ct);
}

public class LogEmailNotificationService(ILogger<LogEmailNotificationService> logger)
    : IEmailNotificationService
{
    public Task NotifyAsync(Appointment appointment, string action, CancellationToken ct)
    {
        logger.LogInformation(
            "Email notification: appointment {AppointmentId} for patient {PatientId} was {Action}. Status is now {Status}.",
            appointment.Id, appointment.PatientId, action, appointment.Status);
        return Task.CompletedTask;
    }
}
