# Technical Review & Interview Guide — HotelRoomBookingSystem

This guide explains every architectural layer, design choice, and critical file in **HotelRoomBookingSystem** so you can confidently walk through and defend any part of the codebase during the 20-minute review call.

---

## 1. Core Architecture & Request Lifecycle

### Overall Architecture
The project uses **ASP.NET Core MVC** with a **Service Layer** and **Repository/DbContext** pattern:
- **Controllers** (`Controllers/`, `Areas/Admin/Controllers/`): Handle HTTP requests, anti-forgery validation, model binding, authorization checks, and return Razor Views or redirects.
- **ViewModels** (`ViewModels/`, `Areas/Admin/ViewModels/`): Strongly typed DTOs for views—preventing overposting attacks by exposing only editable fields.
- **Services** (`Services/`, `Services/Interfaces/`): Encapsulate all business rules (`RoomService`, `BookingService`, `FileUploadService`, `DashboardService`).
- **Data** (`Data/ApplicationDbContext.cs`, `Data/DbInitializer.cs`): Entity Framework Core Code First database context and idempotent startup seeder.
- **Models & Enums** (`Models/`, `Enums/`): Domain entities (`ApplicationUser`, `RoomType`, `Room`, `Booking`) and state enums (`RoomStatus`, `BookingStatus`).

### MVC Request Lifecycle
1. Browser sends HTTP request (e.g., `POST /Bookings/Create`).
2. Middleware pipeline in `Program.cs` runs: HTTPS redirection → Static Files → Routing → Authentication (reads Identity cookie) → Authorization (`[Authorize]` / `[Authorize(Roles = "Admin")]`).
3. Anti-forgery filter validates the `__RequestVerificationToken`.
4. `BookingsController.Create` binds `BookingCreateViewModel`, reads `userId` from `UserManager.GetUserId(User)`, and delegates to `IBookingService.CreateBookingAsync`.
5. `BookingService` opens a `Serializable` SQL Server transaction, re-checks availability, calculates `NumberOfNights` and `TotalAmount`, saves the `Booking`, commits, and returns `ServiceResult<Booking>`.
6. Controller redirects to `Bookings/Confirmation/{id}` (PRG pattern: Post-Redirect-Get).

---

## 2. Key Files & Methods Explained

- **`Program.cs`**: Configures `ApplicationDbContext` (SQL Server), `AddIdentity<ApplicationUser, IdentityRole>` (PBKDF2 hashing, lockout, unique email), secure cookies, DI registrations (`AddScoped`), Admin Area routing, and calls `DbInitializer.SeedAsync`.
- **`Data/ApplicationDbContext.cs`**: Configures Fluent API rules—unique indexes on `Room.RoomNumber` and `Booking.BookingReference`, `decimal(18,2)` precision on prices/totals, `date` column type for `CheckInDate`/`CheckOutDate`, composite index on `(RoomId, CheckInDate, CheckOutDate, BookingStatus)`, and `DeleteBehavior.Restrict` to prevent accidental cascade deletions.
- **`Services/RoomService.cs`**:
  - `SearchAvailableRoomsAsync`: Filters active rooms by capacity, room type, price range, and excludes rooms with overlapping `Pending`, `Confirmed`, or `CheckedIn` bookings.
  - `SetRoomStatusAsync`: Guards against setting a room to `Maintenance` or `Inactive` if future confirmed or checked-in bookings exist.
- **`Services/BookingService.cs`**:
  - `CreateBookingAsync`: Validates dates against hotel timezone (`DateHelper.GetHotelToday`), enforces capacity and room status, runs inside `IsolationLevel.Serializable` transaction, snapshots `room.PricePerNight`, calculates `TotalAmount` on the server, and generates a unique `BookingReference`.
  - `CancelBookingByGuestAsync`: Enforces ownership (`b.UserId == userId`), blocks cancellation of `CheckedIn`/`CheckedOut`, and requires `CheckInDate > hotelToday`.
  - `TransitionBookingStatusAsync`: Enforces valid admin state transitions (`Pending -> Confirmed/Cancelled`, `Confirmed -> CheckedIn/Cancelled`, `CheckedIn -> CheckedOut`).
- **`Services/FileUploadService.cs`**: Validates extension (`.jpg`, `.png`, `.webp`), 5 MB size limit, magic-byte file signature, generates a safe GUID filename, and verifies canonical path to prevent path traversal.

---

## 3. 25+ Technical Review Questions & Answers

1. **Why did you use ASP.NET Core MVC instead of a React/Angular SPA?**
   MVC delivers fast server-rendered Razor views, built-in anti-forgery tokens, and clean model validation without maintaining a separate frontend build pipeline—ideal for a 24-hour production-ready deliverable.
2. **Why is there no `Booked` status on the `Room` table?**
   A room can be booked for next week while being free today. Storing a single `Booked` flag cannot represent date ranges. Instead, `Room.Status` tracks operational state (`Active`, `Maintenance`, `Inactive`), and date availability is computed dynamically from `Bookings`.
3. **Explain the exact booking overlap formula.**
   Two date ranges `[A.Start, A.End)` and `[B.Start, B.End)` overlap if and only if `A.Start < B.End && A.End > B.Start`. In LINQ: `b.CheckInDate < requestedCheckOut && b.CheckOutDate > requestedCheckIn`.
4. **How does your system allow same-day checkout and check-in?**
   Because we use strict `<` and `>` (`b.CheckOutDate > requestedCheckIn`), if Guest A checks out on Dec 15 (`CheckOutDate = Dec 15`) and Guest B checks in on Dec 15 (`requestedCheckIn = Dec 15`), `Dec 15 > Dec 15` is `false`, so Guest B can book that room.
5. **Which booking statuses block availability?**
   Only `Pending`, `Confirmed`, and `CheckedIn`. `Cancelled` and `CheckedOut` bookings do not block future reservations.
6. **How do you prevent two guests from booking the same room simultaneously (race condition)?**
   `BookingService.CreateBookingAsync` wraps the overlap check and `SaveChangesAsync()` inside `Database.BeginTransactionAsync(IsolationLevel.Serializable)`. On SQL Server, serializable range locks prevent phantom inserts for the same room/date range, and any `DbUpdateException` triggers a rollback and friendly conflict message.
7. **Why do you store `PricePerNight` on `Booking` when `Room` already has `PricePerNight`?**
   So that future room price updates by the admin never alter the agreed total of historical or existing confirmed bookings (price snapshotting).
8. **Why is `TotalAmount` calculated on the server instead of trusting a hidden form field?**
   Hidden form fields can be tampered with in browser DevTools. The server reads `room.PricePerNight` directly from the database and computes `NumberOfNights * room.PricePerNight`.
9. **How do you prevent a guest from viewing or cancelling another guest's booking (IDOR)?**
   Every guest action in `BookingsController` reads `var userId = _userManager.GetUserId(User)` from the authenticated claims principal and queries `b.Id == id && b.UserId == userId`.
10. **How do you ensure public users cannot register as Admin?**
    `AccountController.Register` ignores any role input and unconditionally calls `_userManager.AddToRoleAsync(user, RoleConstants.Guest)`.
11. **Where are Admin credentials stored during development?**
    In .NET User Secrets (`AdminSeed:Email`, `AdminSeed:Password`) or environment variables—never hardcoded in `appsettings.json` or C# files.
12. **Why did you use `DeleteBehavior.Restrict` in `ApplicationDbContext`?**
    To prevent accidental cascade deletion of `Room` or `ApplicationUser` records that have financial/booking history.
13. **How do you handle room deletion when a room has past bookings?**
    Rooms with booking history are deactivated (`RoomStatus.Inactive`, `IsActive = false`) rather than physically deleted, preserving booking and revenue records.
14. **What happens if an admin tries to put a room into `Maintenance` while it has a future confirmed booking?**
    `RoomService.ValidateNoFutureActiveBookingsAsync` blocks the change and instructs the admin to cancel or complete those bookings first so guests are never silently stranded.
15. **How does the admin booking state machine work?**
    `TransitionBookingStatusAsync` uses a C# switch expression to allow only valid transitions: `Pending -> Confirmed/Cancelled`, `Confirmed -> CheckedIn/Cancelled`, `CheckedIn -> CheckedOut`. Early check-in before `CheckInDate` is also rejected.
16. **Why did you separate `CompletedStayRevenue` from `ConfirmedUpcomingRevenue` on the dashboard?**
    Because the hotel uses Pay-at-Hotel; only `CheckedOut` stays represent completed stays, whereas `Confirmed`/`CheckedIn` bookings are projected pipeline revenue.
17. **How is file upload security handled for room images?**
    `FileUploadService` checks extension (`.jpg`, `.jpeg`, `.png`, `.webp`), enforces a 5 MB limit, inspects magic-byte headers (so a renamed `.exe` is rejected), generates a `Guid` filename, and validates `Path.GetFullPath` against path traversal.
18. **What is the purpose of `ViewModels`?**
    ViewModels decouple UI forms from EF Core entities, prevent overposting attacks (e.g., someone submitting `IsActive` or `BookingStatus` in a form), and carry validation attributes.
19. **How does `[ValidateAntiForgeryToken]` protect the app?**
    It mitigates CSRF attacks by requiring a cryptographically signed form token that matches the anti-forgery cookie on every state-changing `POST` request.
20. **How does `DbHelper` / `DateHelper.GetHotelToday` handle timezones?**
    It converts `DateTime.UtcNow` to the configured `India Standard Time` (with IANA `Asia/Kolkata` fallback) so date-based rules (like "check-in cannot be in the past") are consistent regardless of server OS timezone.
21. **Why use `AsNoTracking()` on read-only queries?**
    It skips EF Core change-tracker overhead for search, listing, and dashboard queries, improving read performance and lowering memory usage.
22. **How is pagination implemented in Admin Bookings?**
    `BookingService.GetAdminBookingsAsync` executes `CountAsync()` and `.Skip((page - 1) * pageSize).Take(pageSize)` in SQL Server so only the current page's rows are fetched.
23. **How does CSV export work safely?**
    `BookingService.ExportBookingsCsvAsync` applies the exact same search/status/date filters and escapes double quotes (`""`) per RFC 4180.
24. **How did you test concurrency without a live SQL Server dependency in unit tests?**
    `BookingServiceTests.ConcurrentDoubleBooking_WithRelationalTransaction_AllowsOnlyOneBooking` uses an in-memory SQLite relational connection with two concurrent `DbContext` instances calling `CreateBookingAsync` via `Task.WhenAll`, asserting that exactly one succeeds.
25. **What does `DbInitializer.SeedAsync` do on startup?**
    It runs `context.Database.MigrateAsync()` and idempotently seeds the `Admin`/`Guest` roles, 4 `RoomType`s, 12 sample `Room`s, and the configured development admin account without duplicating data on restarts.
