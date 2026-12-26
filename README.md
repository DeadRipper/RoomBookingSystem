# RoomBookingSystem

[![CI](https://github.com/DeadRipper/RoomBookingSystem/actions/workflows/ci.yml/badge.svg)](https://github.com/DeadRipper/RoomBookingSystem/actions/workflows/ci.yml)

A .NET 11 Web API for booking meeting rooms. It has JWT-protected endpoints for users and admins, a SQL Server database via EF Core, and unit tests for the data layer. It also has a **Model Context Protocol (MCP) server**, so AI assistants (VS Code / Visual Studio Copilot, Claude, MCP Inspector) can call the API as tools.

## What it does

- Lists rooms (with a search filter), books and unbooks a room, and changes the settings of an existing booking.
- Registers users and returns user data.
- Gives admins a dashboard API: room count, today's bookings, total bookings, all reservations, room configs, adding rooms and cancelling bookings.
- Exposes room and user operations as **MCP tools** over Streamable HTTP, behind the same JWT authentication.
- Returns errors as RFC 9457 **ProblemDetails** from one global exception handler.
- Hashes user and admin passwords with salted PBKDF2.
- Queues booking-setting changes in an in-memory cache (`RBA.CacheBookings`).

## Tech stack

- ASP.NET Core 11 Web API, JWT bearer authentication
- [MCP C# SDK](https://csharp.sdk.modelcontextprotocol.io/) (`ModelContextProtocol.AspNetCore`), stateless HTTP transport
- Entity Framework Core 11 + SQL Server
- `IExceptionHandler` + ProblemDetails, `CancellationToken` passed through to EF Core
- Application Insights logging provider, HTTP request/response logging
- NUnit + Moq test project `RBA.DBase.Tests` (EF Core InMemory)
- GitHub Actions CI: restore, build and test on every push to `main` and every PR

## Solution layout

```
RoomBookingApp/
  RoomBookingApp.slnx
  .mcp.json              MCP client config for Visual Studio / VS Code
  RoomBookingApp/        API: controllers, MCP tools (Tools/), middlewares, exception handler, Program.cs
  RBA.DBase/             AppDbContext, managers and workers, migrations, seed scripts, PasswordHasher
  RBA.Models/            request/response models and states
  RBA.CacheBookings/     in-memory queue for booking-setting changes
  RBA.DBase.Tests/       tests for room, admin and password code
```

## REST API

All routes start with `api/`. Everything except `Health` and `Token/getToken` requires a bearer token.

| Controller | Endpoints |
|---|---|
| Health | `GET /api/Health` |
| Token | `POST /api/Token/getToken` (body: `clientId`, `clientSecret`) |
| RoomBooking | `POST getAllrooms`, `bookRoom`, `unbookRoom`, `changeBookingSettings` |
| User | `POST getUserId`, `getUserById`, `registrate`; `GET getAllUsersId` |
| Admin | `POST login`, `logout`, `addRoom`, `cancelBooking`; `GET getAllRoomsCount`, `getTodayBookings`, `totalBookings`, `getAllReservations`, `getRoomConfigs` |

In Development the OpenAPI document is served at `/openapi`. Ready-made requests are in `RoomBookingApp/RoomBookingApp/RoomBookingApp.http`.

## MCP server

The API itself hosts the MCP server. The endpoint is mapped in `Program.cs`:

```csharp
app.MapMcp("/roomBooking/mcp").RequireAuthorization();
```

- **Transport:** Streamable HTTP, stateless.
- **Endpoint:** `https://localhost:7126/roomBooking/mcp` (the `https` launch profile).
- **Auth:** the same JWT as the REST API, sent as `Authorization: Bearer <token>`.

| Tool | What it does | Annotations |
|---|---|---|
| `get_all_rooms` | Returns all rooms (id, name, floor, capacity, amenities, image) | read-only, idempotent |
| `register_user` | Registers a new user (username, password, email) | write, not idempotent: the client asks for confirmation |

Tools live in `RoomBookingApp/RoomBookingApp/Tools/`. They call the same managers as the controllers, so business logic and DI are shared.

### Get a token

```http
POST https://localhost:7126/api/Token/getToken
Content-Type: application/json

{ "clientId": "<admin username>", "clientSecret": "<admin secret>" }
```

Client credentials are rows in `AdminInfo`. For local data, see `RBA.DBase/Scripts/SeedAdminData.sql`.

### Connect from Visual Studio / VS Code

`RoomBookingApp/.mcp.json` is already in the repo. The token is asked for when the client connects, so it is never committed:

```json
{
  "inputs": [
    { "type": "promptString", "id": "rb-token", "description": "RoomBooking JWT", "password": true }
  ],
  "servers": {
    "roombooking": {
      "type": "http",
      "url": "https://localhost:7126/roomBooking/mcp",
      "headers": { "Authorization": "Bearer ${input:rb-token}" }
    }
  }
}
```

VS Code reads the same content from `.vscode/mcp.json`. VS Code can refuse the self-signed dev certificate on `https://localhost`. In that case, trust the certificate with `dotnet dev-certs https --trust` or use MCP Inspector.

### Test with MCP Inspector

```bash
npx @modelcontextprotocol/inspector
```

1. Transport: **Streamable HTTP**. URL: `https://localhost:7126/roomBooking/mcp`.
2. Authentication → Custom Headers: `Authorization` = `Bearer <token>`.
3. Connect → **Tools** → List Tools → run `get_all_rooms`.

Without a valid token the endpoint returns `401`.

## Getting started

Prerequisites: [.NET 11 SDK](https://dotnet.microsoft.com/download) and a SQL Server instance.

`appsettings.json` contains no connection string and no JWT key, so set them as user secrets:

```bash
cd RoomBookingApp/RoomBookingApp
dotnet user-secrets set "ConnectionStrings:ConnStr" "<your SQL Server connection string>"
dotnet user-secrets set "Jwt:Key" "<a random string of at least 32 characters>"
dotnet run --launch-profile https
```

The database schema is created on startup. Seed scripts are in `RBA.DBase/Scripts/`.

## Tests

```bash
cd RoomBookingApp
dotnet test
```

## Trade-offs and known limitations

- **`EnsureCreated()` instead of migrations at startup.** It is quick for a demo, but it cannot evolve an existing schema. The `Migrations` folder exists and should drive the schema in production.
- **One shared token.** `Token/getToken` checks the client credentials, but then returns the first token stored in the database, generating a new one only if that token has expired. All clients get the same token, so a token does not identify a user. Client secrets are compared as plain text.
- **`RequireHttpsMetadata` is off.**
- **`register_user` takes a password as a tool argument.** The password passes through the AI client's context and logs. Fine for a demo; in a real system, keep registration and login out of MCP.
- **The change queue is a stub.** `RBA.CacheBookings` stores requests and reports them as pending, but nothing processes them yet.
- **No end-to-end API or MCP tests.** Only the data layer is covered.
- **No frontend on `main`.** A React/Vite client lives in the `feature/frontend` branch.

## What I would do for production

- Issue tokens per user/client with role-based authorization, and hash client secrets.
- Use MCP OAuth (protected resource metadata) instead of a pasted bearer token.
- Add more read-only MCP tools (room availability, my bookings) before any write tools.
- Apply EF Core migrations in the deployment pipeline.
- Process the change queue in a background service with a durable store.
- Add integration tests for the API and the MCP endpoint (`WebApplicationFactory`).
