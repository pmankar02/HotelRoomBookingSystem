using HotelRoomBookingSystem.Areas.Admin.ViewModels;
using HotelRoomBookingSystem.Constants;
using HotelRoomBookingSystem.Data;
using HotelRoomBookingSystem.Enums;
using HotelRoomBookingSystem.Helpers;
using HotelRoomBookingSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HotelRoomBookingSystem.Services;

public class DashboardService : IDashboardService
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;

    private static readonly BookingStatus[] BlockingStatuses =
    {
        BookingStatus.Pending,
        BookingStatus.Confirmed,
        BookingStatus.CheckedIn
    };

    public DashboardService(ApplicationDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task<DashboardViewModel> GetDashboardDataAsync()
    {
        var today = DateHelper.GetHotelToday(_configuration["HotelSettings:TimeZoneId"]);
        var tomorrow = today.AddDays(1);

        var totalRooms = await _context.Rooms.CountAsync();
        var activeRooms = await _context.Rooms.CountAsync(r => r.IsActive && r.Status == RoomStatus.Active);
        var maintenanceRooms = await _context.Rooms.CountAsync(r => r.Status == RoomStatus.Maintenance);

        // Rooms occupied today: active rooms with a blocking booking covering [today, tomorrow)
        var occupiedRoomIdsToday = await _context.Bookings
            .Where(b =>
                BlockingStatuses.Contains(b.BookingStatus) &&
                b.CheckInDate < tomorrow &&
                b.CheckOutDate > today)
            .Select(b => b.RoomId)
            .Distinct()
            .CountAsync();

        var availableRoomsToday = Math.Max(0, activeRooms - occupiedRoomIdsToday);

        var totalBookings = await _context.Bookings.CountAsync();
        var confirmedBookings = await _context.Bookings.CountAsync(b => b.BookingStatus == BookingStatus.Confirmed);
        var cancelledBookings = await _context.Bookings.CountAsync(b => b.BookingStatus == BookingStatus.Cancelled);

        var todaysCheckIns = await _context.Bookings.CountAsync(b =>
            b.CheckInDate == today &&
            (b.BookingStatus == BookingStatus.Confirmed || b.BookingStatus == BookingStatus.CheckedIn));

        var todaysCheckOuts = await _context.Bookings.CountAsync(b =>
            b.CheckOutDate == today &&
            (b.BookingStatus == BookingStatus.CheckedIn || b.BookingStatus == BookingStatus.CheckedOut));

        // Guests count (users in Guest role)
        var guestRoleId = await _context.Roles
            .Where(r => r.Name == RoleConstants.Guest)
            .Select(r => r.Id)
            .FirstOrDefaultAsync();

        var totalGuests = guestRoleId == null
            ? 0
            : await _context.UserRoles.CountAsync(ur => ur.RoleId == guestRoleId);

        var completedRevenue = await _context.Bookings
            .Where(b => b.BookingStatus == BookingStatus.CheckedOut)
            .SumAsync(b => (decimal?)b.TotalAmount) ?? 0m;

        var confirmedUpcomingRevenue = await _context.Bookings
            .Where(b => b.BookingStatus == BookingStatus.Confirmed || b.BookingStatus == BookingStatus.CheckedIn)
            .SumAsync(b => (decimal?)b.TotalAmount) ?? 0m;

        var recentBookings = await _context.Bookings
            .AsNoTracking()
            .Include(b => b.User)
            .Include(b => b.Room)
            .OrderByDescending(b => b.CreatedAt)
            .Take(8)
            .ToListAsync();

        // Monthly completed-stay revenue for last 6 months
        var sixMonthsAgo = new DateTime(today.Year, today.Month, 1).AddMonths(-5);
        var monthlyRaw = await _context.Bookings
            .AsNoTracking()
            .Where(b => b.BookingStatus == BookingStatus.CheckedOut && b.CheckOutDate >= sixMonthsAgo)
            .Select(b => new { b.CheckOutDate.Year, b.CheckOutDate.Month, b.TotalAmount })
            .ToListAsync();

        var labels = new List<string>();
        var values = new List<decimal>();
        for (int i = 0; i < 6; i++)
        {
            var m = sixMonthsAgo.AddMonths(i);
            labels.Add(m.ToString("MMM yyyy"));
            values.Add(monthlyRaw
                .Where(x => x.Year == m.Year && x.Month == m.Month)
                .Sum(x => x.TotalAmount));
        }

        var statusCounts = new Dictionary<string, int>();
        foreach (BookingStatus s in Enum.GetValues(typeof(BookingStatus)))
        {
            statusCounts[s.ToString()] = await _context.Bookings.CountAsync(b => b.BookingStatus == s);
        }

        var occupancyRate = activeRooms > 0
            ? Math.Round((double)occupiedRoomIdsToday / activeRooms * 100, 1)
            : 0;

        return new DashboardViewModel
        {
            TotalRooms = totalRooms,
            ActiveRooms = activeRooms,
            MaintenanceRooms = maintenanceRooms,
            AvailableRoomsToday = availableRoomsToday,
            OccupiedRoomsToday = occupiedRoomIdsToday,
            TotalBookings = totalBookings,
            ConfirmedBookings = confirmedBookings,
            CancelledBookings = cancelledBookings,
            TodaysCheckIns = todaysCheckIns,
            TodaysCheckOuts = todaysCheckOuts,
            TotalRegisteredGuests = totalGuests,
            CompletedStayRevenue = completedRevenue,
            ConfirmedUpcomingRevenue = confirmedUpcomingRevenue,
            RecentBookings = recentBookings,
            MonthlyLabels = labels,
            MonthlyRevenue = values,
            BookingStatusCounts = statusCounts,
            OccupancyRateToday = occupancyRate
        };
    }
}
