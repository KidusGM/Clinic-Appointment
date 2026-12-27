
using ClinicAppointment.Api.Domain;

namespace ClinicAppointment.Api.Repositories;

public interface ISlotRepository
{
    Task<Slot?> GetSlotAsync(int id, CancellationToken ct);
    Task<Clinician?> GetClinicianAsync(int id, CancellationToken ct);
    Task<Clinician?> GetClinicianByUserAsync(int userId, CancellationToken ct);
    Task<Clinic?> GetClinicAsync(int id, CancellationToken ct);

    Task<(IReadOnlyList<Clinician> Items, int TotalCount)>
        GetCliniciansAsync(int page, int pageSize, CancellationToken ct);

    Task<(IReadOnlyList<Slot> Items, int TotalCount)>
        GetSlotsAsync(int? clinicianId, int page, int pageSize, CancellationToken ct);

    Task<bool> HasOverlappingSlotAsync(
        int clinicianId,
        DateTime startUtc,
        int durationMin,
        CancellationToken ct);

    Task<Slot> CreateSlotAsync(Slot slot, CancellationToken ct);

    // Checks for overlap and creates the slot in one atomic operation.
    Task<Slot?> TryCreateSlotAsync(Slot slot, CancellationToken ct);
}

public class InMemoryDemoSlotRepository : ISlotRepository
{
    private readonly object _lock = new();

    private readonly List<Clinic> _clinics = new()
    {
        new() { Id = 1, Name = "Bole Medical Clinic", Area = "Bole" },
        new() { Id = 2, Name = "Kazanchis Health Center", Area = "Kazanchis" }
    };

    private readonly List<Clinician> _clinicians = new()
    {
        new() { Id = 1, UserId = 3, ClinicId = 1, Speciality = "General Medicine" },
        new() { Id = 2, UserId = 4, ClinicId = 2, Speciality = "Cardiology" }
    };

    private readonly List<Slot> _slots = new()
    {
        new() { Id = 1, ClinicianId = 1, StartUtc = DateTime.UtcNow.AddDays(1), DurationMin = 30 },
        new() { Id = 2, ClinicianId = 2, StartUtc = DateTime.UtcNow.AddDays(2), DurationMin = 30 },
        new() { Id = 3, ClinicianId = 1, StartUtc = DateTime.UtcNow.AddDays(3), DurationMin = 30 },
        new() { Id = 4, ClinicianId = 2, StartUtc = DateTime.UtcNow.AddDays(4), DurationMin = 30 },
        new() { Id = 5, ClinicianId = 1, StartUtc = DateTime.UtcNow.AddDays(5), DurationMin = 30 }
    };

    private int _nextSlotId = 6;

    public Task<Slot?> GetSlotAsync(int id, CancellationToken ct)
    {
        lock (_lock)
        {
            return Task.FromResult(_slots.Find(s => s.Id == id));
        }
    }

    public Task<Clinician?> GetClinicianAsync(int id, CancellationToken ct)
    {
        lock (_lock)
        {
            return Task.FromResult(_clinicians.Find(c => c.Id == id));
        }
    }

    public Task<Clinician?> GetClinicianByUserAsync(int userId, CancellationToken ct)
    {
        lock (_lock)
        {
            return Task.FromResult(_clinicians.Find(c => c.UserId == userId));
        }
    }

    public Task<Clinic?> GetClinicAsync(int id, CancellationToken ct)
    {
        lock (_lock)
        {
            return Task.FromResult(_clinics.Find(c => c.Id == id));
        }
    }

    public Task<(IReadOnlyList<Clinician> Items, int TotalCount)>
        GetCliniciansAsync(int page, int pageSize, CancellationToken ct)
    {
        lock (_lock)
        {
            var items = _clinicians
                .OrderBy(c => c.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return Task.FromResult<(IReadOnlyList<Clinician>, int)>(
                (items, _clinicians.Count));
        }
    }

    public Task<(IReadOnlyList<Slot> Items, int TotalCount)>
        GetSlotsAsync(int? clinicianId, int page, int pageSize, CancellationToken ct)
    {
        lock (_lock)
        {
            IEnumerable<Slot> query = _slots;

            if (clinicianId.HasValue)
            {
                query = query.Where(s => s.ClinicianId == clinicianId.Value);
            }

            var ordered = query
                .OrderBy(s => s.StartUtc)
                .ToList();

            var items = ordered
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return Task.FromResult<(IReadOnlyList<Slot>, int)>(
                (items, ordered.Count));
        }
    }

    public Task<bool> HasOverlappingSlotAsync(
        int clinicianId,
        DateTime startUtc,
        int durationMin,
        CancellationToken ct)
    {
        lock (_lock)
        {
            var endUtc = startUtc.AddMinutes(durationMin);

            var overlap = _slots.Any(s =>
                s.ClinicianId == clinicianId &&
                startUtc < s.StartUtc.AddMinutes(s.DurationMin) &&
                s.StartUtc < endUtc);

            return Task.FromResult(overlap);
        }
    }

    // Kept for compatibility with existing repository consumers.
    public Task<Slot> CreateSlotAsync(Slot slot, CancellationToken ct)
    {
        lock (_lock)
        {
            var created = slot with { Id = _nextSlotId++ };
            _slots.Add(created);

            return Task.FromResult(created);
        }
    }

    // Use this method for new slot creation through the API.
    // The overlap check and insertion happen under the same lock.
    public Task<Slot?> TryCreateSlotAsync(Slot slot, CancellationToken ct)
    {
        lock (_lock)
        {
            var endUtc = slot.StartUtc.AddMinutes(slot.DurationMin);

            var overlaps = _slots.Any(s =>
                s.ClinicianId == slot.ClinicianId &&
                slot.StartUtc < s.StartUtc.AddMinutes(s.DurationMin) &&
                s.StartUtc < endUtc);

            if (overlaps)
            {
                return Task.FromResult<Slot?>(null);
            }

            var created = slot with { Id = _nextSlotId++ };
            _slots.Add(created);

            return Task.FromResult<Slot?>(created);
        }
    }
}
