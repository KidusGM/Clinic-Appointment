using System.Security.Cryptography;
using System.Text;
using ClinicAppointment.Api.Common;
using ClinicAppointment.Api.Domain;
using ClinicAppointment.Api.Dtos;
using ClinicAppointment.Api.Repositories;
using Microsoft.AspNetCore.Identity;

namespace ClinicAppointment.Api.Services;

public class AuthService(IUserRepository users, IRefreshTokenRepository tokens,
    IPasswordHasher<User> hasher, ITokenService jwt)
{
    public async Task<Result<UserDto>> RegisterAsync(RegisterRequest r, CancellationToken ct)
    {
        var user = new User { Phone = r.Phone, FullName = r.FullName, Role = Roles.Patient, CreatedUtc = DateTime.UtcNow };
        user.PasswordHash = hasher.HashPassword(user, r.Password);
        var saved = await users.TryAddAsync(user, ct);
        return saved is null
            ? Result<UserDto>.Fail(Errors.PhoneAlreadyRegistered)
            : Result<UserDto>.Ok(new(saved.Id, saved.FullName, saved.Role));
    }

    public async Task<Result<TokenDto>> LoginAsync(LoginRequest r, CancellationToken ct)
    {
        var user = await users.ByPhoneAsync(r.Phone, ct);
        if (user is null || hasher.VerifyHashedPassword(user, user.PasswordHash, r.Password) == PasswordVerificationResult.Failed)
            return Result<TokenDto>.Fail(Errors.InvalidCredentials);
        var (pair, _) = await IssueAsync(user, ct);
        return Result<TokenDto>.Ok(pair);
    }

    public async Task<Result<TokenDto>> RefreshAsync(string refreshToken, CancellationToken ct)
    {
        var old = await tokens.TryRevokeAsync(Hash(refreshToken), ct);
        var user = old is null ? null : await users.GetAsync(old.UserId, ct);
        if (user is null) return Result<TokenDto>.Fail(Errors.InvalidRefreshToken);
        var (pair, id) = await IssueAsync(user, ct);
        old!.ReplacedById = id;
        return Result<TokenDto>.Ok(pair);
    }

    public async Task LogoutAsync(string refreshToken, int userId, CancellationToken ct)
    {
        // Possession of the token is required; only its owner's session is ended.
        var token = await tokens.TryRevokeAsync(Hash(refreshToken), ct);
        if (token is not null && token.UserId != userId) token.RevokedUtc = null;
    }

    private async Task<(TokenDto, int)> IssueAsync(User user, CancellationToken ct)
    {
        var raw = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
        var saved = await tokens.AddAsync(new RefreshToken
        { UserId = user.Id, TokenHash = Hash(raw), ExpiresUtc = DateTime.UtcNow.AddDays(7) }, ct);
        return (new TokenDto(jwt.CreateAccessToken(user), raw), saved.Id);
    }

    private static string Hash(string value) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
}
