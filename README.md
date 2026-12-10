# HotelRoomBookingSystem — Aurelia Grand Hotel

A complete, responsive, production-structured **Hotel Room Booking System** built with **ASP.NET Core MVC (.NET 10 LTS)**, **C#**, **Entity Framework Core (Code First)**, **ASP.NET Core Identity**, and **Microsoft SQL Server**.

---

## Project Overview & Problem Statement

A boutique hotel needs a reliable online reservation portal where guests can search room availability by exact check-in and check-out dates, view transparent pricing, book rooms with instant confirmation, and manage or cancel their stays—while hotel staff have a dedicated admin portal to manage rooms, room types, maintenance statuses, guest check-ins/check-outs, and occupancy/revenue analytics.

---

## Key Features

### Guest Portal
- **Browse & Search Rooms**: Real-time availability search by check-in date, check-out date, guest count, room type, min/max price, and sorting.
- **Room Details**: Full descriptions, amenities, occupancy limits, and live date-range availability validation.
- **Online Booking (Pay at Hotel)**: Server-calculated night counts and total amounts, locked-in nightly rate snapshot, and unique booking reference (`BK-YYYYMMDD-XXXXXX`).
- **Booking Management**: Printable booking confirmation, categorized *My Bookings* (Upcoming, Previous, Cancelled), and self-service cancellation before check-in.
- **Account & Security**: Guest registration (always assigned `Guest` role), email/password login with Remember Me, show/hide password toggle, and profile management.

### Admin / Hotel Staff Portal (`/Admin`)
- **Live Analytics Dashboard**: 12 real-time KPI cards (total/active/maintenance rooms, today's availability & occupancy rate, today's check-ins/outs, registered guests, completed-stay revenue vs projected pipeline), Chart.js monthly revenue bar chart, and booking status doughnut chart.
- **Room & Room Type Management**: Full CRUD, JPG/PNG/WebP image upload (max 5 MB with magic-byte validation), status toggles (Active, Maintenance, Inactive) with future-booking guards, and soft-deactivation.
- **Booking Management**: Search by reference/guest/room, filter by status and date range, pagination, CSV export, and validated status transitions (`Confirm`, `Check In`, `Check Out`, `Cancel`).
- **Registered Guests**: View guest directory, booking counts, and completed-stay spend.

---

## Technology Stack

- **Framework**: ASP.NET Core MVC on **.NET 10 LTS** (`net10.0`)
- **Language**: C#
- **Database**: Microsoft SQL Server (Code First via Entity Framework Core 10)
- **Authentication**: ASP.NET Core Identity (Role-based: `Admin`, `Guest`)
- **Frontend**: Razor Views (`.cshtml`), HTML5, CSS3, Bootstrap 5.3, Bootstrap Icons, jQuery, Chart.js
- **Testing**: xUnit, EF Core InMemory, EF Core SQLite (relational transaction concurrency tests)

---

## Project Architecture & Folder Structure

```text
Hotel Room Booking System/
├── src/
│   ├── HotelRoomBookingSystem.sln
│   ├── HotelRoomBookingSystem/
│   │   ├── Areas/Admin/
│   │   │   ├── Controllers/        # DashboardController, RoomsController, BookingsController, GuestsController
│   │   │   ├── ViewModels/         # AdminViewModels.cs
│   │   │   └── Views/              # Admin Razor views & _AdminLayout.cshtml
│   │   ├── Constants/              # AppConstants.cs, RoleConstants.cs
│   │   ├── Controllers/            # HomeController, RoomsController, BookingsController, AccountController
│   │   ├── Data/                   # ApplicationDbContext.cs, DbInitializer.cs
│   │   ├── Enums/                  # RoomStatus.cs, BookingStatus.cs
│   │   ├── Helpers/                # CurrencyHelper.cs, DateHelper.cs, BookingReferenceGenerator.cs
│   │   ├── Migrations/             # EF Core Code First migrations
│   │   ├── Models/                 # ApplicationUser, RoomType, Room, Booking, ErrorViewModel
│   │   ├── Services/               # RoomService, BookingService, FileUploadService, DashboardService
│   │   │   └── Interfaces/         # IRoomService, IBookingService, IFileUploadService, IDashboardService
│   │   ├── ViewModels/             # Guest & Auth ViewModels
│   │   ├── Views/                  # Guest Razor views & _Layout.cshtml
│   │   └── wwwroot/                # css/site.css, js/site.js, images/rooms/*.svg
│   └── HotelRoomBookingSystem.Tests/
│       ├── BookingServiceTests.cs
│       └── RoomServiceTests.cs
├── database/
│   ├── HotelBookingDB.sql          # Idempotent SQL schema + seed script
│   └── HotelBookingDB.bak          # SQL Server backup (when generated locally)
├── screenshots/                    # Desktop & mobile screenshots
├── AI_TOOLS_USED.md
├── INTERVIEW_GUIDE.md
└── README.md
```

---

## Database Schema & ER Diagram

```mermaid
erDiagram
    ApplicationUser ||--o{ Booking : places
    RoomType ||--o{ Room : categorizes
    Room ||--o{ Booking : reserved_in

    ApplicationUser {
        string Id PK
        string FullName
        string Email
        string PhoneNumber
        datetime CreatedAt
    }

    RoomType {
        int Id PK
        string Name UK
        string Description
        datetime CreatedAt
    }

    Room {
        int Id PK
        string RoomNumber UK
        string Name
        int RoomTypeId FK
        decimal PricePerNight
        int MaxOccupancy
        string ImageUrl
        string Amenities
        int Status
        bool IsActive
        datetime CreatedAt
        datetime UpdatedAt
    }

    Booking {
        int Id PK
        string BookingReference UK
        string UserId FK
        int RoomId FK
        date CheckInDate
        date CheckOutDate
        int NumberOfGuests
        int NumberOfNights
        decimal PricePerNight
        decimal TotalAmount
        int BookingStatus
        string SpecialRequests
        datetime CreatedAt
        datetime UpdatedAt
        datetime CancelledAt
    }
```

---

## Prerequisites & Setup

1. **.NET 10 SDK** (or compatible .NET SDK)
2. **Microsoft SQL Server** (LocalDB `(localdb)\MSSQLLocalDB` or SQL Server Express)
3. **EF Core CLI** (`dotnet tool install --global dotnet-ef` if not installed)

### 1. Configure Connection String
In `src/HotelRoomBookingSystem/appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=HotelRoomBookingDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
}
```

### 2. Configure Development Admin Account (User Secrets)
Never hardcode passwords in source code. Configure the development admin credentials using .NET User Secrets:
```powershell
cd "src/HotelRoomBookingSystem"
dotnet user-secrets init
dotnet user-secrets set "AdminSeed:Email" "admin@aureliagrand.in"
dotnet user-secrets set "AdminSeed:Password" "Admin@12345"
dotnet user-secrets set "AdminSeed:FullName" "Hotel Administrator"
```

### 3. Apply Database Migrations
```powershell
dotnet ef database update --project src/HotelRoomBookingSystem
```
On first run, `DbInitializer.SeedAsync` automatically applies pending migrations and idempotently seeds:
- Roles: `Admin`, `Guest`
- Room Types: `Standard`, `Deluxe`, `Executive`, `Suite`
- 12 sample rooms across all tiers
- Development Admin user (if `AdminSeed:Email` and `AdminSeed:Password` are configured)

### 4. Run the Application
```powershell
dotnet run --project src/HotelRoomBookingSystem
```

### 5. Run Automated Tests
```powershell
dotnet test src/HotelRoomBookingSystem.sln
```

---

## Design Decisions

1. **Why ASP.NET Core MVC was selected**: Provides server-rendered Razor views, strong model binding, built-in anti-forgery protection, and clean separation of concerns without the overhead of a separate SPA build pipeline.
2. **Why Entity Framework Core was selected**: Code First migrations keep the C# domain model and SQL Server schema synchronized, while LINQ enables type-safe availability and reporting queries.
3. **Why ASP.NET Core Identity was selected**: Delivers battle-tested PBKDF2 password hashing, account lockout, secure cookie management, and role-based authorization out of the box.
4. **Why Guest and Admin roles were selected**: Clearly separates public/guest self-service flows from privileged hotel operations, with public registration locked strictly to `Guest`.
5. **How room availability is calculated**: Availability is never stored as a global `Booked` flag on `Room`. Instead, it is computed dynamically for `[RequestedCheckIn, RequestedCheckOut)` using the overlap rule `Existing.CheckInDate < RequestedCheckOut && Existing.CheckOutDate > RequestedCheckIn` across `Pending`, `Confirmed`, and `CheckedIn` bookings. Same-day turnover (`Existing.CheckOutDate == RequestedCheckIn`) is permitted.
6. **How double booking is prevented**: `BookingService.CreateBookingAsync` wraps the final availability check and `INSERT` inside a relational `Serializable` transaction (`IsolationLevel.Serializable`) and handles `DbUpdateException` conflicts cleanly.
7. **Why room deactivation is preferred over deletion**: Rooms with booking history must never be physically deleted so financial snapshots and guest history remain intact. Status transitions to `Maintenance` or `Inactive` are also blocked if future confirmed or checked-in bookings exist.
8. **Why Pay at Hotel was selected**: Eliminates third-party payment gateway PCI/sandbox friction while still enforcing server-side price calculation and rate snapshotting (`Booking.PricePerNight`).
9. **Which business rules were implemented**: Past check-in rejection, minimum 1-night stay, capacity enforcement, server-side total calculation, immutable booking price snapshots, guest cancellation only before check-in date, and strict admin status transition rules (`Pending -> Confirmed -> CheckedIn -> CheckedOut`).
10. **What additional features would be implemented with more time**: Email confirmation notifications via SMTP/SendGrid, multi-room group bookings in a single cart, seasonal/weekend dynamic pricing rules, and automated invoice PDF generation.

---

## AI Tools Used

See [AI_TOOLS_USED.md](AI_TOOLS_USED.md) for the detailed breakdown of AI assistance, prompts, and developer verification.

---

## GitHub Repository Setup

```powershell
git add .
git commit -m "Complete HotelRoomBookingSystem ASP.NET Core MVC implementation"
git branch -M main
git remote add origin https://github.com/<your-username>/HotelRoomBookingSystem.git
git push -u origin main
```

---

## Known Limitations & Future Enhancements
- **No online payment gateway**: Uses Pay-at-Hotel policy; revenue tracking distinguishes completed-stay (`CheckedOut`) revenue from projected pipeline (`Confirmed`/`CheckedIn`).
- **Single-room per booking**: Each reservation books one room; multi-room itineraries require separate bookings.
- **Email notifications**: Reservation confirmations are displayed on-screen and printable rather than emailed.
