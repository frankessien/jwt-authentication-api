
# 🏗️ Equipment Rental API

A RESTful API for managing equipment inventory, member bookings,
maintenance tracking, and damage reports — with JWT-based
authentication and role-based authorization.

## Tech Stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core 8 Web API |
| ORM | Entity Framework Core (SQLite) |
| Auth | JWT Bearer + BCrypt password hashing |
| Docs | Swagger / OpenAPI |

## Features

- **Equipment CRUD** with status lifecycle
  (Available → Booked → InMaintenance → Retired)
- **Booking state machine** with validated transitions
  (Pending → Confirmed → Active → Returned / Cancelled)
- **Date-range overlap detection** — prevents double-booking
- **Role-based access** — Admin vs. Member with custom
  authorization policies (e.g. members can only cancel
  their own *pending* bookings)
- **Refresh token rotation** for session management
- **Damage reporting** tied to individual bookings

## Getting Started

```bash
git clone https://github.com/frankessien/jwt-authentication-api.git
cd jwt-authentication-api
dotnet restore
dotnet ef database update
dotnet run
