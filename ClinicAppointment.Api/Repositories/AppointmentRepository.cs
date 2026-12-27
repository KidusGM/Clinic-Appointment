using ClinicAppointment.Api.Common;
using ClinicAppointment.Api.Domain;

namespace ClinicAppointment.Api.Repositories;

// Member 3 (booking) and Member 4 (workflow) share this file.
// Agreed 2026-12-26: Member 4 writes it, Member 3 uses it.
public interface IAppointmentRepository
{
    Task<Appointment?> GetAsync(int id, CancellationToken ct);
    Task<PagedResult<Appointment>> ForPatientAsync(
        int patientId, int page, int limit, CancellationToken ct);

    Task<PagedResult<Appointment>> ForSlotsAsync(
        IReadOnlyCollection<int> slotIds, int page, int limit, CancellationToken ct);

    // Returns the saved appointment, or null if the slot is taken.
    // A cancelled appointment does not block the slot.
    Task<Appointment?> TryBookAsync(Appointment appointment, CancellationToken ct);

    Task UpdateAsync(Appointment appointment, CancellationToken ct);
}

public class InMemoryAppointmentRepository : IAppointmentRepository
{
    private readonly object _gate = new();
    private readonly List<Appointment> _appointments = new()
    {
        // Seeded so Member 4 workflow can be tested before booking is merged.
        // Patient 1 (Hana) on slot 1, patient 2 (Dawit) on slot 2.
        new Appointment
        {
            Id = 1, SlotId = 1, PatientId = 1, Reason = "Headache",
            Status = AppointmentStatus.Requested, CreatedUtc = DateTime.UtcNow
        },
        new Appointment
        {
            Id = 2, SlotId = 2, PatientId = 2, Reason = "Check-up",
            Status = AppointmentStatus.Confirmed, CreatedUtc = DateTime.UtcNow
        }
    };

    public Task<Appointment?> GetAsync(int id, CancellationToken ct)
    {
        lock (_gate) return Task.FromResult(_appointments.Find(a => a.Id == id));
    }

    public Task<PagedResult<Appointment>> ForPatientAsync(
        int patientId, int page, int limit, CancellationToken ct)
    {
        lock (_gate)
        {
            var mine = _appointments
                .Where(a => a.PatientId == patientId)
                .OrderBy(a => a.Id)
                .ToList();
            var items = mine.Skip((page - 1) * limit).Take(limit).ToList();
            return Task.FromResult(new PagedResult<Appointment>(items, mine.Count, page, limit));
        }
    }

    public Task<PagedResult<Appointment>> ForSlotsAsync(
        IReadOnlyCollection<int> slotIds, int page, int limit, CancellationToken ct)
    {
        lock (_gate)
        {
            var ids = slotIds.ToHashSet();
            var mine = _appointments
                .Where(a => ids.Contains(a.SlotId))
                .OrderBy(a => a.Id)
                .ToList();
            var items = mine.Skip((page - 1) * limit).Take(limit).ToList();
            return Task.FromResult(new PagedResult<Appointment>(items, mine.Count, page, limit));
        }
    }

    public Task<Appointment?> TryBookAsync(Appointment appointment, CancellationToken ct)
    {
        lock (_gate)
        {
            // Double-booking lock: one slot, at most one not-cancelled appointment.
            // The lock makes check + save one step, so two requests cannot both win.
            var taken = _appointments.Exists(a =>
                a.SlotId == appointment.SlotId && a.Status != AppointmentStatus.Cancelled);
            if (taken) return Task.FromResult<Appointment?>(null);

            var saved = appointment with { Id = _appointments.Count + 1 };
            _appointments.Add(saved);
            return Task.FromResult<Appointment?>(saved);
        }
    }

    public Task UpdateAsync(Appointment appointment, CancellationToken ct)
    {
        lock (_gate)
        {
            var index = _appointments.FindIndex(a => a.Id == appointment.Id);
            if (index >= 0) _appointments[index] = appointment;
            return Task.CompletedTask;
        }
    }
}
