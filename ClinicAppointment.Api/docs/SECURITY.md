# Security

## Identity
- Passwords are hashed with ASP.NET Core `PasswordHasher`; plain passwords are never stored.
- Access tokens are JWTs signed with HMAC-SHA256 and expire after 15 minutes.
- Refresh tokens are random, stored only as SHA-256 hashes, last 7 days and are rotated on every use.
- Registration always creates a Patient. The client cannot send a role.
- Seeded development accounts share the password `Passw0rd!`. They are for local testing only.

## Permissions
- Every endpoint requires a token unless marked anonymous (`FallbackPolicy`).
- Anonymous auth endpoints: register, login, refresh. The health check is also anonymous.

| Action | Patient | Clinician |
| --- | --- | --- |
| Book an appointment | Yes | No |
| Read or cancel an appointment | Own only | Own slots only |
| Confirm, check in, complete, no-show | No | Own slots only |

## Input
- Requests use DTOs, so clients cannot set IDs, roles or status on an account.
- Phone, name and password are validated. Request bodies are limited to 64 KB.

## Transport
- HTTPS redirection and HSTS outside development.
- CORS allows only the origins listed in configuration.
- Headers: `X-Content-Type-Options`, `X-Frame-Options`, `Referrer-Policy`, `Content-Security-Policy`.
- The `Server` header is removed.

## Abuse
- Register and login are limited to 10 requests per minute per IP, returning 429 with `Retry-After`.

## Secrets
- The JWT signing key is kept in .NET user secrets; `appsettings.json` holds an empty value.
- The app refuses to start if the key is shorter than 32 characters.
- Git history checked on 27 December 2026: no real signing key, API key or mail password found. The only password is the development test password `Passw0rd!`.

## Threat model
| Threat | Protection |
| --- | --- |
| Password guessing | Rate limit and one message for wrong phone or password |
| Forged or altered token | Signature, issuer, audience and lifetime checks |
| Stolen refresh token | Single use, hashed at rest, revoked on logout |
| Registering as a clinician | No role field in the request |
| Reading another patient's data | Ownership checks on appointments |
| Sensitive data in logs | Request log records method, path, status and duration only |

## Known limitations
- Logout does not cancel the current access token; it lasts up to 15 minutes.
- Reusing an old refresh token is rejected but does not revoke the newer ones.
- Data and rate limits are in memory, for a single instance, and reset on restart.
- Users behind the same IP share a rate limit.
