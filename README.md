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
│   ├── ER-Diagram.png              # Visual Entity Relationship Diagram
│   ├── HotelBookingDB.sql          # Idempotent SQL schema + sample seed script
│   └── HotelBookingDB.bak          # SQL Server backup of HotelRoomBookingDB
├── screenshots/                    # Desktop & mobile screenshots (16 PNGs)
├── AI_TOOLS_USED.md
├── INTERVIEW_GUIDE.md
└── README.md
```

---

## Database Schema & ER Diagram

Visual diagram: [database/ER-Diagram.png](database/ER-Diagram.png)

![HotelRoomBookingDB ER Diagram](database/ER-Diagram.png)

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

### 2. Configure Development Admin Account & Guest Registration

#### Development Admin Login Setup
Never hardcode passwords or production secrets in source code. Configure the development admin credentials using **.NET User Secrets** (or environment variables `AdminSeed__Email`, `AdminSeed__Password`, `AdminSeed__FullName`) from the MVC project directory:
```powershell
cd "src/HotelRoomBookingSystem"
dotnet user-secrets init
dotnet user-secrets set "AdminSeed:Email" "admin@aureliagrand.in"
dotnet user-secrets set "AdminSeed:Password" "<your-strong-admin-password>"
dotnet user-secrets set "AdminSeed:FullName" "Hotel Administrator"
cd ../..
```
On application startup, `DbInitializer.SeedAsync` creates this Admin account (and assigns the `Admin` role) only if `AdminSeed:Email` and `AdminSeed:Password` are configured. Sign in at `/Account/Login` to access the Admin Portal (`/Admin/Dashboard`).

#### Guest Registration
Public users can register a new account at `/Account/Register`. Public registration **always** assigns the `Guest` role and never permits self-registration as `Admin`. Guests can browse and search rooms without signing in, and are prompted to log in or register before confirming a booking.

### 3. Apply Database Migrations (from Solution Root)
Run all `dotnet` commands below from the **repository / solution root** (`Hotel Room Booking System/`):
```powershell
dotnet ef database update --project src/HotelRoomBookingSystem
```
On first run, `DbInitializer.SeedAsync` automatically applies pending migrations to `HotelRoomBookingDB` and idempotently seeds:
- Roles: `Admin`, `Guest`
- Room Types: `Standard`, `Deluxe`, `Executive`, `Suite`
- 12 sample rooms across all tiers
- Development Admin user (when `AdminSeed:Email` and `AdminSeed:Password` are configured)

### 4. Alternative Database Setup: Restore `.bak` or Execute `.sql`
The application's `DefaultConnection` targets the SQL Server database named **`HotelRoomBookingDB`**.

#### Option A: Restore [database/HotelBookingDB.bak](database/HotelBookingDB.bak) using SQL Server Management Studio (SSMS)
1. Open **SQL Server Management Studio (SSMS)** and connect to your SQL Server instance (e.g., `(localdb)\MSSQLLocalDB` or `localhost`).
2. Right-click **Databases** in Object Explorer and select **Restore Database...**.
3. Under **Source**, select **Device**, click **...**, and add `database/HotelBookingDB.bak`.
4. Under **Destination**, ensure **Database** is set to **`HotelRoomBookingDB`** (matching `appsettings.json`).
5. Open the **Files** page (if needed, check **Relocate all files to folder**), then click **OK** to restore.

#### Option B: Execute [database/HotelBookingDB.sql](database/HotelBookingDB.sql)
In **SSMS**:
1. Create a new database named **`HotelRoomBookingDB`** (`CREATE DATABASE HotelRoomBookingDB;`).
2. Open `database/HotelBookingDB.sql`, select **`HotelRoomBookingDB`** in the database dropdown, and click **Execute**.

Or via **Command Line (`sqlcmd`)** from the repository root:
```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -Q "IF DB_ID('HotelRoomBookingDB') IS NULL CREATE DATABASE HotelRoomBookingDB;"
sqlcmd -S "(localdb)\MSSQLLocalDB" -d "HotelRoomBookingDB" -i "database/HotelBookingDB.sql" -b
```

### 5. Run the Application (from Repository Root)
```powershell
dotnet run --project src/HotelRoomBookingSystem
```

### 6. Run Automated Tests (from Repository Root)
```powershell
dotnet test src/HotelRoomBookingSystem.sln
```
> **Note on Concurrency Testing Scope**: The automated concurrent booking test (`ConcurrentDoubleBooking_WithRelationalTransaction_AllowsOnlyOneBooking`) uses an **in-memory SQLite relational database** to verify `IsolationLevel.Serializable` transaction behavior; live SQL Server concurrent load testing was not separately executed.

---

## Build & Test Results

Verified solution build and automated xUnit test execution:

- **Build**: Successful
- **Build failures**: 0
- **Total test cases**: 16
- **Passed**: 16
- **Failed**: 0
- **Skipped**: 0
- **Test execution time**: 4.1 seconds
- **Test success rate**: 100%

---

## Screenshots

All desktop (`1440×900`) and mobile (`390×844`) screenshots are stored in `screenshots/`:

### Guest Portal
| Screen | Desktop | Mobile |
| :--- | :--- | :--- |
| Home Page | [01-home-desktop.png](screenshots/01-home-desktop.png) | [01-home-mobile.png](screenshots/01-home-mobile.png) |
| Rooms Listing & Filters | [02-rooms-desktop.png](screenshots/02-rooms-desktop.png) | [02-rooms-mobile.png](screenshots/02-rooms-mobile.png) |
| Room Details | [03-room-details-desktop.png](screenshots/03-room-details-desktop.png) | — |
| Login | [04-login-desktop.png](screenshots/04-login-desktop.png) | — |
| Register | [05-register-desktop.png](screenshots/05-register-desktop.png) | — |
| Create Booking | [06-booking-create-desktop.png](screenshots/06-booking-create-desktop.png) | — |
| Booking Confirmation | [07-booking-confirmation-desktop.png](screenshots/07-booking-confirmation-desktop.png) | — |
| My Bookings | [08-my-bookings-desktop.png](screenshots/08-my-bookings-desktop.png) | [08-my-bookings-mobile.png](screenshots/08-my-bookings-mobile.png) |

### Admin Portal
| Screen | Desktop | Mobile |
| :--- | :--- | :--- |
| Admin Dashboard | [09-admin-dashboard-desktop.png](screenshots/09-admin-dashboard-desktop.png) | [09-admin-dashboard-mobile.png](screenshots/09-admin-dashboard-mobile.png) |
| Manage Rooms | [10-admin-rooms-desktop.png](screenshots/10-admin-rooms-desktop.png) | — |
| Manage Bookings | [11-admin-bookings-desktop.png](screenshots/11-admin-bookings-desktop.png) | — |
| Registered Guests | [12-admin-guests-desktop.png](screenshots/12-admin-guests-desktop.png) | — |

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

## Completed Features, Unimplemented Features & Known Issues

### Completed Features
- Public & Guest room browsing, date-range availability search, filtering, and sorting
- Guest registration (`Guest` role), login, Remember Me, profile management, and Access Denied handling
- Server-validated room booking with Pay-at-Hotel policy, price snapshotting, unique booking reference, printable confirmation, and guest cancellation before check-in
- Admin Dashboard with 12 live KPI cards, occupancy rate, Chart.js analytics, and recent bookings
- Admin Room & Room Type CRUD, image upload (JPG/PNG/WebP with magic-byte check), maintenance/inactive guards, and soft-deactivation
- Admin Booking management (search, filter, pagination, CSV export, validated status transitions) and Registered Guests directory
- EF Core Code First migrations, `HotelBookingDB.sql`, `HotelBookingDB.bak`, `ER-Diagram.png`, and 16 passing xUnit tests

### Unimplemented Features (Out of Scope / Future Enhancements)
- **Online Payment Gateway**: Uses Pay-at-Hotel policy; revenue tracking distinguishes completed-stay (`CheckedOut`) revenue from projected pipeline (`Confirmed`/`CheckedIn`).
- **Multi-Room Cart Bookings**: Each reservation books one room; multi-room itineraries require separate bookings.
- **Email Notifications & PDF Invoices**: Reservation confirmations are displayed on-screen and printable rather than emailed via SMTP.
- **Dynamic Seasonal Pricing**: Room prices use a fixed nightly rate per room rather than seasonal/weekend rate tables.

### Known Issues & Notes
- **Concurrency Test Database Provider**: Automated concurrency tests verify transactional double-booking prevention using SQLite in-memory relational transactions rather than a live SQL Server stress test.
- **Admin Seed Requirement**: If `AdminSeed:Email` and `AdminSeed:Password` are not configured via User Secrets or environment variables, startup seeding skips admin account creation and logs an informational message.
- **Local Image Assets**: Default seeded rooms use local vector illustrations (`wwwroot/images/rooms/*.svg`); admins can upload custom JPG/PNG/WebP photos via the Admin portal.
