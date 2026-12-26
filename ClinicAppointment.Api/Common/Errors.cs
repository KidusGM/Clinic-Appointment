namespace ClinicAppointment.Api.Common;

public static class Errors
{
    public static readonly Error ValidationFailed = new("VALIDATION_FAILED", 400, "The request is not valid.");
    public static readonly Error SlotInPast = new("SLOT_IN_PAST", 400, "That time has passed.");
    public static readonly Error InvalidCredentials = new("INVALID_CREDENTIALS", 401, "Invalid phone or password.");
    public static readonly Error InvalidRefreshToken = new("INVALID_REFRESH_TOKEN", 401, "The refresh token is not valid.");
    public static readonly Error NotYourAppointment = new("NOT_YOUR_APPOINTMENT", 403, "This is not your appointment.");
    public static readonly Error ClinicianNotFound = new("CLINICIAN_NOT_FOUND", 404, "Clinician not found.");
    public static readonly Error SlotNotFound = new("SLOT_NOT_FOUND", 404, "Slot not found.");
    public static readonly Error AppointmentNotFound = new("APPOINTMENT_NOT_FOUND", 404, "Appointment not found.");
    public static readonly Error PhoneAlreadyRegistered = new("PHONE_ALREADY_REGISTERED", 409, "That phone is already registered.");
    public static readonly Error SlotTaken = new("SLOT_TAKEN", 409, "Someone booked this slot first.");
    public static readonly Error SlotOverlap = new("SLOT_OVERLAP", 409, "This slot overlaps another slot.");
    public static readonly Error AlreadyConfirmed = new("ALREADY_CONFIRMED", 409, "Already confirmed.");
    public static readonly Error AlreadyCheckedIn = new("ALREADY_CHECKED_IN", 409, "Already checked in.");
    public static readonly Error AlreadyCompleted = new("ALREADY_COMPLETED", 409, "Already completed.");
    public static readonly Error AlreadyCancelled = new("ALREADY_CANCELLED", 409, "Already cancelled.");
    public static readonly Error AlreadyNoShow = new("ALREADY_NO_SHOW", 409, "Already marked as no-show.");
    public static readonly Error IllegalTransition = new("ILLEGAL_TRANSITION", 409, "That status change is not allowed.");
    public static readonly Error RateLimited = new("RATE_LIMITED", 429, "Too many attempts. Try again later.");
    public static readonly Error Unauthorized = new("UNAUTHORIZED", 401, "A valid token is required.");
    public static readonly Error Forbidden = new("FORBIDDEN", 403, "You are not allowed to do this.");
}
