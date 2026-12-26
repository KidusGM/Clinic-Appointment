# Clinic Appointment API

Needs the .NET 8 SDK.

```bash
cd ClinicAppointment.Api
dotnet user-secrets set "Jwt:SigningKey" "replace-with-a-random-string-of-32-or-more-characters"
dotnet run
```

Swagger: http://localhost:5217/swagger

Development accounts (password `Passw0rd!`): patients 0911000001 and 0911000002,
clinicians 0911000003 and 0911000004.
