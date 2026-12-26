using ClinicAppointment.Api.Domain;
using Microsoft.AspNetCore.Identity;

namespace ClinicAppointment.Api.Repositories;

public interface IUserRepository
{
    Task<User?> GetAsync(int id, CancellationToken ct);
    Task<User?> ByPhoneAsync(string phone, CancellationToken ct);
    Task<User?> TryAddAsync(User user, CancellationToken ct); // null if the phone is taken
}

public interface IRefreshTokenRepository
{
    Task<RefreshToken> AddAsync(RefreshToken token, CancellationToken ct);
    Task<RefreshToken?> TryRevokeAsync(string hash, CancellationToken ct); // only one caller can win
}

public class InMemoryUserRepository : IUserRepository
{
    private readonly object _gate = new();
    private readonly List<User> _users = new();

    public InMemoryUserRepository(IPasswordHasher<User> hasher)
    {
        // Development accounts. Member 2: clinicians are user IDs 3 and 4.
        Seed(hasher, 1, "0911000001", "Hana Tesfaye", Roles.Patient);
        Seed(hasher, 2, "0911000002", "Dawit Alemu", Roles.Patient);
        Seed(hasher, 3, "0911000003", "Dr Almaz Bekele", Roles.Clinician);
        Seed(hasher, 4, "0911000004", "Dr Yonas Girma", Roles.Clinician);
    }

    private void Seed(IPasswordHasher<User> hasher, int id, string phone, string name, string role)
    {
        var user = new User { Id = id, Phone = phone, FullName = name, Role = role, CreatedUtc = DateTime.UtcNow };
        user.PasswordHash = hasher.HashPassword(user, "Passw0rd!");
        _users.Add(user);
    }

    public Task<User?> GetAsync(int id, CancellationToken ct)
    {
        lock (_gate) return Task.FromResult(_users.Find(u => u.Id == id));
    }

    public Task<User?> ByPhoneAsync(string phone, CancellationToken ct)
    {
        lock (_gate) return Task.FromResult(_users.Find(u => u.Phone == phone));
    }

    public Task<User?> TryAddAsync(User user, CancellationToken ct)
    {
        lock (_gate)
        {
            if (_users.Exists(u => u.Phone == user.Phone)) return Task.FromResult<User?>(null);
            var saved = user with { Id = _users.Count + 1 };
            _users.Add(saved);
            return Task.FromResult<User?>(saved);
        }
    }
}

public class InMemoryRefreshTokenRepository : IRefreshTokenRepository
{
    private readonly object _gate = new();
    private readonly List<RefreshToken> _tokens = new();

    public Task<RefreshToken> AddAsync(RefreshToken token, CancellationToken ct)
    {
        lock (_gate)
        {
            var saved = token with { Id = _tokens.Count + 1 };
            _tokens.Add(saved);
            return Task.FromResult(saved);
        }
    }

    public Task<RefreshToken?> TryRevokeAsync(string hash, CancellationToken ct)
    {
        lock (_gate)
        {
            var token = _tokens.Find(t => t.TokenHash == hash && t.RevokedUtc == null && t.ExpiresUtc > DateTime.UtcNow);
            if (token != null) token.RevokedUtc = DateTime.UtcNow;
            return Task.FromResult(token);
        }
    }
}
