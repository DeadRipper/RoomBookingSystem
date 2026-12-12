# RoomBookingSystem

[![CI](https://github.com/DeadRipper/RoomBookingSystem/actions/workflows/ci.yml/badge.svg)](https://github.com/DeadRipper/RoomBookingSystem/actions/workflows/ci.yml)

A .NET 10 Web API for booking meeting rooms: JWT-protected endpoints for users and admins, a SQL Server database via EF Core, and unit tests for the data layer.

## What it does

- Lists rooms (with a search filter), books and unbooks a room, and changes the settings of an existing booking.
- Registers users and returns user data.
- Gives admins a dashboard API: room count, today's bookings, total bookings, all reservations, room configs, adding rooms and cancelling bookings.
- Hashes user and admin passwords with salted PBKDF2.
- Queues booking-setting changes in an in-memory cache (`RBA.CacheBookings`).

## Tech stack

- ASP.NET Core 10 Web API, JWT bearer authentication
- Entity Framework Core 10 + SQL Server
- Application Insights logging provider, HTTP request/response logging
- NUnit + Moq test project `RBA.DBase.Tests` (EF Core InMemory)

## Solution layout

```
RoomBookingApp/
  RoomBookingApp.slnx
  RoomBookingApp/        API: controllers, middlewares, Program.cs
  RBA.DBase/             AppDbContext, managers and workers, migrations, PasswordHasher
  RBA.Models/            request/response models and states
  RBA.CacheBookings/     in-memory queue for booking-setting changes
  RBA.DBase.Tests/       tests for room, admin and password code
```

## API

All routes start with `api/`. Everything except `Health` and `Token/getToken` requires a bearer token.

| Controller | Endpoints |
|---|---|
| Health | `GET /api/Health` |
| Token | `GET /api/Token/getToken` |
| RoomBooking | `POST getAllrooms`, `bookRoom`, `unbookRoom`, `changeBookingSettings` |
| User | `POST getUserId`, `getUserById`, `registrate`; `GET getAllUsersId` |
| Admin | `POST login`, `logout`, `addRoom`, `cancelBooking`; `GET getAllRoomsCount`, `getTodayBookings`, `totalBookings`, `getAllReservations`, `getRoomConfigs` |

In Development the OpenAPI document is served at `/openapi`. Ready-made requests are in `RoomBookingApp/RoomBookingApp/RoomBookingApp.http`.

## Getting started

Prerequisites: [.NET 10 SDK](https://dotnet.microsoft.com/download) and a SQL Server instance.

`appsettings.json` contains no connection string and no JWT key, so set them as user secrets:

```bash
cd RoomBookingApp/RoomBookingApp
dotnet user-secrets set "ConnectionStrings:ConnStr" "<your SQL Server connection string>"
dotnet user-secrets set "Jwt:Key" "<a random string of at least 32 characters>"
dotnet run
```

The database schema is created on startup. The URL is printed in the console.

## Tests

```bash
cd RoomBookingApp
dotnet test
```

## Trade-offs and known limitations

- **`EnsureCreated()` instead of migrations at startup.** It is quick for a demo, but it cannot evolve an existing schema. The `Migrations` folder exists and should drive the schema in production.
- **`Token/getToken` is anonymous.** Anyone can obtain a token, so the bearer check does not identify a user yet.
- **JWT validation is minimal.** Issuer and audience are not validated and `RequireHttpsMetadata` is off.
- **The change queue is a stub.** `RBA.CacheBookings` stores requests and reports them as pending, but nothing processes them yet.
- **No CI and no end-to-end API tests.** Only the data layer is covered.
- **No frontend on `main`.** A React/Vite client lives in the `feature/frontend` branch.

## What I would do for production

- Replace the anonymous token endpoint with a real login flow and role-based authorization.
- Validate issuer, audience and lifetime, and require HTTPS.
- Apply EF Core migrations in the deployment pipeline.
- Process the change queue in a background service with a durable store.
- Add API integration tests and a GitHub Actions workflow.
