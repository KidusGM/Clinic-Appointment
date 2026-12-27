# Clinic Appointment API
Deployed it in Vercel
https://clinic-appointment-sand.vercel.app/

A .NET 8 Web API for clinic appointment booking, clinician availability, and appointment workflow management.

## Requirements

- .NET 8 SDK

## Run the application

```bash
cd ClinicAppointment.Api
dotnet user-secrets set "Jwt:SigningKey" "replace-with-a-random-string-of-32-or-more-characters"
dotnet run
```

Swagger: http://localhost:5217/swagger

## Development accounts

All development accounts use the password `Passw0rd!`.

| Role | Phone | Name |
|---|---|---|
| Patient | `0911000001` | Hana Tesfaye |
| Patient | `0911000002` | Dawit Alemu |
| Clinician | `0911000003` | Dr Almaz Bekele |
| Clinician | `0911000004` | Dr Yonas Girma |

Login through `POST /api/v1/auth/login` and use the returned access token in Swagger's **Authorize** option.

---

## Member 2 — Clinic, Clinician and Slot Management

Implemented clinic, clinician, and appointment slot models with an in-memory demo repository and seeded data.

### Available endpoints

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/api/v1/clinicians` | Get a paginated list of clinicians |
| `GET` | `/api/v1/clinicians/{id}` | Get clinician details by ID |
| `GET` | `/api/v1/slots` | Get available slots, optionally filtered by clinician |
| `POST` | `/api/v1/clinicians/{id}/slots` | Create a slot for a clinician |

### Demo clinics and clinicians

| Clinic ID | Clinic | Area | Clinician ID | Clinician | Speciality |
|---|---|---|---|---|---|
| 1 | Bole Medical Clinic | Bole | 1 | Dr Almaz Bekele | General Medicine |
| 2 | Kazanchis Health Center | Kazanchis | 2 | Dr Yonas Girma | Cardiology |

### Pagination and filtering

Clinician listing supports:

- `page` — page number (default: 1).
- `limit` — number of records per page (default: 10, maximum: 100).

Slot listing supports:

- `clinicianId` — optional clinician filter.
- `page` — page number.
- `limit` — number of records per page.

Example:

```http
GET /api/v1/slots?clinicianId=1&page=1&limit=10
```

### Create a clinician slot

A clinician must be authenticated and can create slots only for their own clinician account.

Example:

```http
POST /api/v1/clinicians/1/slots
```

Request body:

```json
{
  "startUtc": "2027-01-05T09:00:00Z",
  "durationMin": 30
}
```

Validation and security rules:

- Slot start time must be supplied in UTC.
- Slot start time must be in the future.
- Slot duration must be between 15 and 240 minutes.
- Overlapping slots for the same clinician are rejected.
- Only users with the `Clinician` role can create slots.
- A clinician cannot create slots for another clinician.

### Member 2 test results

| Test | Expected result | Status |
|---|---|---|
| List clinicians | `200 OK` | Passed |
| Get clinician by ID | `200 OK` | Passed |
| List slots by clinician | `200 OK` | Passed |
| Create a slot | `201 Created` | Passed |
| Create an overlapping slot | `409 Conflict` | Passed |
| Create a slot for another clinician | `403 Forbidden` | Passed |

---

## Member 3 — Appointment Booking

Implements appointment booking, appointment retrieval, patient appointment listing, and booking conflict protection.

### Available endpoints

| Method | Endpoint | Description |
|---|---|---|
| `POST` | `/api/v1/appointments` | Book an appointment |
| `GET` | `/api/v1/appointments/{id}` | Get appointment details |
| `GET` | `/api/v1/appointments/mine` | Get the authenticated patient's appointments |

### Booking rules

- Patients must be authenticated to book appointments.
- A booking must reference a valid appointment slot.
- A slot cannot be booked more than once.
- Concurrent booking attempts are handled safely so only one booking can succeed.
- Patients can access their own appointments.
- The assigned clinician can access the appointment.
- Other patients cannot access another patient's appointment.

### Member 3 test results

| Test | Expected result | Status |
|---|---|---|
| Patient login | `200 OK` | Passed |
| Book an appointment | `201 Created` | Passed |
| Retrieve appointment by ID | `200 OK` | Passed |
| Retrieve patient's appointments | `200 OK` | Passed |
| Book an already-booked slot | `409 Conflict` | Passed |
| Access another patient's appointment | `403 Forbidden` | Passed |
| Assigned clinician accesses appointment | `200 OK` | Passed |
| Concurrent booking attempts | One `201 Created`, one `409 Conflict` | Passed |

Postman collection: `Clinic Appointment API - Member 3 Booking`.

---

## Member 4 — Appointment Workflow

### Appointment status flow

```text
Requested -> Confirmed -> CheckedIn -> Completed
Requested/Confirmed -> Cancelled
Confirmed -> NoShow
```

### Workflow endpoints

| Endpoint | Who | From -> To |
|---|---|---|
| `POST /api/v1/appointments/{id}/confirm` | Slot clinician | Requested -> Confirmed |
| `POST /api/v1/appointments/{id}/cancel` | Patient owner or slot clinician | Requested/Confirmed -> Cancelled |
| `POST /api/v1/appointments/{id}/check-in` | Slot clinician | Confirmed -> CheckedIn |
| `POST /api/v1/appointments/{id}/complete` | Slot clinician | CheckedIn -> Completed |
| `POST /api/v1/appointments/{id}/no-show` | Slot clinician | Confirmed -> NoShow |

Login is required.

### Workflow errors

| HTTP Status | Error Code | Description |
|---|---|---|
| `403` | `NOT_YOUR_APPOINTMENT` | Not your appointment or wrong role |
| `404` | `APPOINTMENT_NOT_FOUND` | Appointment does not exist |
| `409` | `ALREADY_CONFIRMED` | Appointment is already confirmed |
| `409` | `ALREADY_CHECKED_IN` | Appointment is already checked in |
| `409` | `ALREADY_COMPLETED` | Appointment is already completed |
| `409` | `ALREADY_CANCELLED` | Appointment is already cancelled |
| `409` | `ALREADY_NO_SHOW` | Appointment is already marked as no-show |
| `409` | `ILLEGAL_TRANSITION` | Requested status change is not allowed |

Cancelling an appointment sets `CancelledUtc` and frees the slot for a new booking.

### Email notifications

Confirm and cancel actions also send email notifications.

The current development sender logs email messages. No mail password is stored in this repository.

### Seeded appointments for testing

| Appointment ID | Status | Patient | Slot | Clinician |
|---|---|---|---|---|
| 1 | Requested | `0911000001` | 1 | `0911000003` |
| 2 | Confirmed | `0911000002` | 2 | `0911000004` |

Postman collection: `postman/member4-workflow.postman_collection.json`.

---

## Security

- JWT-based authentication.
- Role-based authorization for clinician operations.
- Patient appointment ownership checks.
- Clinician appointment and slot ownership checks.
- Prevention of duplicate and overlapping bookings.
- Input validation and appropriate HTTP error responses.
- Development JWT signing key is configured using .NET User Secrets and must not be committed to the repository.

## Notes

The current repositories use in-memory demo data. Data is reset when the application restarts.

Development accounts and demo data are intended for local testing, not production use.
