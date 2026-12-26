
using ClinicAppointment.Api.Domain;

namespace ClinicAppointment.Api.Repositories;

public interface ISlotRepository
{
    Task<Slot?> GetSlotAsync(int id, CancellationToken ct);
    Task<Clinician?> GetClinicianAsync(int id, CancellationToken ct);
    Task<Clinic?> GetClinicAsync(int id, CancellationToken ct);
}

public class InMemoryDemoSlotRepository : ISlotRepository
{
    private readonly List<Clinic> _clinics = new()
    {
        new Clinic
        {
            Id = 1,
            Name = "Bole Medical Clinic",
            Area = "Bole"
        },
        new Clinic
        {
            Id = 2,
            Name = "Kazanchis Health Center",
            Area = "Kazanchis"
        }
    };

    private readonly List<Clinician> _clinicians = new()
    {
        new Clinician
        {
            Id = 1,
            UserId = 3,
            ClinicId = 1,
            Speciality = "General Medicine"
        },
        new Clinician
        {
            Id = 2,
            UserId = 4,
            ClinicId = 2,
            Speciality = "Cardiology"
        }
    };

    private readonly List<Slot> _slots = new()
    {
        // Existing appointments already occupy slots 1 and 2.
        new Slot
        {
            Id = 1,
            ClinicianId = 1,
            StartUtc = DateTime.UtcNow.AddDays(1),
            DurationMin = 30
        },
        new Slot
        {
            Id = 2,
            ClinicianId = 2,
            StartUtc = DateTime.UtcNow.AddDays(2),
            DurationMin = 30
        },

        // Free slots for Member 3 booking tests.
        new Slot
        {
            Id = 3,
            ClinicianId = 1,
            StartUtc = DateTime.UtcNow.AddDays(3),
            DurationMin = 30
        },
        new Slot
        {
            Id = 4,
            ClinicianId = 2,
            StartUtc = DateTime.UtcNow.AddDays(4),
            DurationMin = 30
        },
        new Slot
        {
            Id = 5,
            ClinicianId = 1,
            StartUtc = DateTime.UtcNow.AddDays(5),
            DurationMin = 30
        }
    };

    public Task<Slot?> GetSlotAsync(int id, CancellationToken ct)
    {
        return Task.FromResult(_slots.Find(s => s.Id == id));
    }

    public Task<Clinician?> GetClinicianAsync(int id, CancellationToken ct)
    {
        return Task.FromResult(_clinicians.Find(c => c.Id == id));
    }

    public Task<Clinic?> GetClinicAsync(int id, CancellationToken ct)
    {
        return Task.FromResult(_clinics.Find(c => c.Id == id));
    }
}
