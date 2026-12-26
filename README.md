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

## Appointment workflow (Member 4)

Status flow:

```text
Requested -> Confirmed -> CheckedIn -> Completed
Requested/Confirmed -> Cancelled
Confirmed -> NoShow
```

| Endpoint | Who | From -> To |
|---|---|---|
| `POST /api/v1/appointments/{id}/confirm` | Slot clinician | Requested -> Confirmed |
| `POST /api/v1/appointments/{id}/cancel` | Patient owner or slot clinician | Requested/Confirmed -> Cancelled |
| `POST /api/v1/appointments/{id}/check-in` | Slot clinician | Confirmed -> CheckedIn |
| `POST /api/v1/appointments/{id}/complete` | Slot clinician | CheckedIn -> Completed |
| `POST /api/v1/appointments/{id}/no-show` | Slot clinician | Confirmed -> NoShow |

Login is required. Errors: `403 NOT_YOUR_APPOINTMENT` (not your appointment
or wrong role), `404 APPOINTMENT_NOT_FOUND`, `409 ALREADY_CONFIRMED` /
`ALREADY_CHECKED_IN` / `ALREADY_COMPLETED` / `ALREADY_CANCELLED` /
`ALREADY_NO_SHOW` (already in that state), `409 ILLEGAL_TRANSITION`
(that status change is not allowed). Cancelling sets `CancelledUtc` and
frees the slot for a new booking.

Confirm and cancel also send an email notification. The current sender
logs the message; no mail password is stored in this repo.

Seeded appointments for testing: appointment 1 is `Requested`
(patient 0911000001, slot 1, clinician 0911000003) and appointment 2 is
`Confirmed` (patient 0911000002, slot 2, clinician 0911000004).
Postman requests: `postman/member4-workflow.postman_collection.json`.

Note: until Member 2 slots are merged, the workflow uses a temporary
seeded slot -> clinician mapping (slot 1 -> clinician user 3,
slot 2 -> clinician user 4) in `AppointmentWorkflowService`.
Replace that one method with the real Slot -> Clinician -> User lookup.
