# AI Tools Used

| Tool | Version / Plan | Purpose | Tasks Assisted |
| :--- | :--- | :--- | :--- |
| Antigravity (Google DeepMind) | Gemini (Hydrogen) | Full-stack architecture, code generation, testing, and documentation | Project scaffolding, EF Core Fluent API & services, Razor views, Bootstrap 5 styling, xUnit tests, README & Interview Guide |

## Useful Prompts Used

1. *"Design an EF Core Code First schema and overlap query for hotel room availability that supports same-day checkout/checkin turnover and prevents concurrent double bookings using SQL Server transactions."*
2. *"Implement an ASP.NET Core MVC BookingService that calculates nights and totals on the server, snapshots room prices at booking time, and enforces valid admin status transitions."*
3. *"Build a responsive Bootstrap 5 hotel UI with a dark navy and warm gold theme, plus an Admin Area dashboard using Chart.js."*

## Developer Review & Verification

- Verified `BookingService` overlap logic (`CheckInDate < RequestedCheckOut && CheckOutDate > RequestedCheckIn`) and same-day turnover behavior via xUnit tests.
- Verified concurrent double-booking prevention using relational SQLite in-memory transactions.
- Verified `dotnet build` and `dotnet test` pass with zero compilation or test failures.
- Verified sensitive credentials (admin seed password, connection strings) are excluded from source code and configured via .NET User Secrets / Integrated Security.
