# DharmaPatro

DharmaPatro is an ASP.NET Core MVC web application (.NET 10) for Nepali religious and cultural services — a single platform where visitors can explore the Nepali calendar and panchang, read about festivals, puja guides and mantras, find verified pandits, and book pujas/rituals online.

## Features

- **Calendar & Panchang** — monthly BS/AD calendar, tithi, muhurat, festivals and holidays
- **Content library** — festivals, puja guides (procedures, samagri, mantras), mantra library and vrat katha
- **Pandit directory** — search/filter pandits, profiles, services with per-service pricing, reviews
- **Bookings** — users book a pandit's religious service, track and cancel bookings; pandits manage their bookings and services
- **Messaging** — one-to-one conversations between users and pandits
- **Notifications** — per-user notifications and admin broadcasts
- **Accounts & roles** — User, Pandit, Admin, SuperAdmin, with a "Use as a User" mode for pandits
- **Admin panel** — dashboard with stats/charts, user & role management, pandit verification, bookings, content CRUD, review moderation, contact messages and newsletter subscribers
- **Search** — role-aware search across users, bookings, pandits, festivals, puja guides and mantras

## Tech stack

- ASP.NET Core MVC / Razor Pages (.NET 10)
- Entity Framework Core with SQL Server (LocalDB by default)
- ASP.NET Core Identity (roles, cookie auth)
- Session for the "Use as a User" mode switch
- Vanilla CSS/JS design system (no frontend build step)

## Repository layout

```
WebApplication3.slnx              Solution
WebApplication3/                  ASP.NET Core web app
  Controllers/                    MVC controllers (Admin, Booking, Pandit, Puja, ...)
  Models/                         EF Core entities
  ViewModels/                     View models
  Services/                       Business logic services + DbSeeder
  Views/                          Razor views and layouts
  Data/                           ApplicationDbContext
  Migrations/                     EF Core migrations
  wwwroot/                        Static assets (css, js, images, lib)
README.md
PROJECT_STATUS.md                 Feature status snapshot
PROJECT_MEMORY.md                 Engineering notes / changelog
WORK_DONE_UNTIL_TODAY.md          Work log
BACKEND_WORK.md                   Backend notes
```

## Getting started

Prerequisites: [.NET 10 SDK](https://dotnet.microsoft.com/) and SQL Server Express LocalDB (installed with Visual Studio).

```bash
# restore packages
dotnet restore

# apply database migrations (creates DharmaPatroDb in LocalDB)
dotnet ef database update --project WebApplication3

# run the app (http://localhost:5223)
dotnet run --project WebApplication3
```

The connection string defaults to `Server=(localdb)\mssqllocaldb;Database=DharmaPatroDb;Trusted_Connection=True;MultipleActiveResultSets=true` and can be overridden with `ConnectionStrings:DefaultConnection` in `appsettings.json`. On startup `DbSeeder` applies migrations and seeds baseline data (roles, festivals, puja guides, mantras, etc.).

## Roles

| Role | Capabilities |
|------|--------------|
| **User** | Browse content, book pandits, review, message pandits, manage own bookings |
| **Pandit** | Manage profile, services & prices, bookings, reviews, messages; can switch to a user view |
| **Admin** | Admin panel: manage users, pandits, bookings, content, reviews, contact messages, newsletters |
| **SuperAdmin** | Full access including role management and destructive actions |
