using System.Data;
using System.Text;
using HotelRoomBookingSystem.Data;
using HotelRoomBookingSystem.Enums;
using HotelRoomBookingSystem.Helpers;
using HotelRoomBookingSystem.Models;
using HotelRoomBookingSystem.Services.Interfaces;
using HotelRoomBookingSystem.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace HotelRoomBookingSystem.Services;

public class BookingService : IBookingService
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;

    private static readonly BookingStatus[] BlockingStatuses =
    {
        BookingStatus.Pending,
        BookingStatus.Confirmed,
        BookingStatus.CheckedIn
    };

    public BookingService(ApplicationDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task<bool> IsRoomAvailableAsync(int roomId, DateTime checkInDate, DateTime checkOutDate)
    {
        var checkIn = checkInDate.Date;
        var checkOut = checkOutDate.Date;

        var room = await _context.Rooms
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == roomId);

        if (room == null || !room.IsActive || room.Status != RoomStatus.Active)
        {
            return false;
        }

        var hasOverlap = await _context.Bookings
            .AsNoTracking()
            .AnyAsync(b =>
                b.RoomId == roomId &&
                BlockingStatuses.Contains(b.BookingStatus) &&
                b.CheckInDate < checkOut &&
                b.CheckOutDate > checkIn);

        return !hasOverlap;
    }

    public async Task<ServiceResult<Booking>> CreateBookingAsync(string userId, BookingCreateViewModel model)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return ServiceResult<Booking>.Fail("User authentication is required to create a booking.");
        }

        var hotelToday = DateHelper.GetHotelToday(_configuration["HotelSettings:TimeZoneId"]);
        var checkIn = model.CheckInDate.Date;
        var checkOut = model.CheckOutDate.Date;

        if (checkIn < hotelToday)
        {
            return ServiceResult<Booking>.Fail("Check-in date cannot be in the past.");
        }

        if (checkOut <= checkIn)
        {
            return ServiceResult<Booking>.Fail("Check-out date must be after the check-in date (minimum 1 night).");
        }

        if (model.NumberOfGuests <= 0)
        {
            return ServiceResult<Booking>.Fail("Number of guests must be greater than zero.");
        }

        var nights = DateHelper.CalculateNights(checkIn, checkOut);
        if (nights < 1)
        {
            return ServiceResult<Booking>.Fail("Minimum booking duration is 1 night.");
        }

        var isRelational = _context.Database.IsRelational();
        await using var transaction = isRelational
            ? await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable)
            : null;

        try
        {
            var room = await _context.Rooms
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == model.RoomId);

            if (room == null)
            {
                return ServiceResult<Booking>.Fail("Selected room does not exist.");
            }

            if (!room.IsActive || room.Status != RoomStatus.Active)
            {
                return ServiceResult<Booking>.Fail("This room is currently unavailable for booking.");
            }

            if (room.PricePerNight <= 0)
            {
                return ServiceResult<Booking>.Fail("Room pricing is invalid. Please contact the hotel.");
            }

            if (model.NumberOfGuests > room.MaxOccupancy)
            {
                return ServiceResult<Booking>.Fail($"This room accommodates a maximum of {room.MaxOccupancy} guest(s).");
            }

            var hasOverlap = await _context.Bookings.AnyAsync(b =>
                b.RoomId == room.Id &&
                BlockingStatuses.Contains(b.BookingStatus) &&
                b.CheckInDate < checkOut &&
                b.CheckOutDate > checkIn);

            if (hasOverlap)
            {
                return ServiceResult<Booking>.Fail("Sorry, this room was just booked for overlapping dates. Please select different dates or another room.");
            }

            // Server-side calculation and price snapshot
            var totalAmount = nights * room.PricePerNight;
            var reference = await GenerateUniqueReferenceAsync();
            var now = DateTime.UtcNow;

            var booking = new Booking
            {
                BookingReference = reference,
                UserId = userId,
                RoomId = room.Id,
                CheckInDate = checkIn,
                CheckOutDate = checkOut,
                NumberOfGuests = model.NumberOfGuests,
                NumberOfNights = nights,
                PricePerNight = room.PricePerNight,
                TotalAmount = totalAmount,
                BookingStatus = BookingStatus.Confirmed,
                SpecialRequests = model.SpecialRequests?.Trim(),
                CreatedAt = now,
                UpdatedAt = now
            };

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            if (transaction != null)
            {
                await transaction.CommitAsync();
            }

            return ServiceResult<Booking>.Ok(booking);
        }
        catch (DbUpdateException)
        {
            if (transaction != null)
            {
                await transaction.RollbackAsync();
            }
            return ServiceResult<Booking>.Fail("A concurrent booking conflict occurred. Please try again.");
        }
    }

    public async Task<MyBookingsViewModel> GetGuestBookingsAsync(string userId)
    {
        var hotelToday = DateHelper.GetHotelToday(_configuration["HotelSettings:TimeZoneId"]);
        var all = await _context.Bookings
            .AsNoTracking()
            .Include(b => b.Room)
                .ThenInclude(r => r!.RoomType)
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();

        return new MyBookingsViewModel
        {
            HotelToday = hotelToday,
            UpcomingBookings = all.Where(b =>
                (b.BookingStatus == BookingStatus.Pending ||
                 b.BookingStatus == BookingStatus.Confirmed ||
                 b.BookingStatus == BookingStatus.CheckedIn) &&
                b.CheckOutDate >= hotelToday)
                .OrderBy(b => b.CheckInDate)
                .ToList(),
            PreviousBookings = all.Where(b =>
                b.BookingStatus == BookingStatus.CheckedOut ||
                ((b.BookingStatus == BookingStatus.Confirmed || b.BookingStatus == BookingStatus.Pending) &&
                 b.CheckOutDate < hotelToday))
                .ToList(),
            CancelledBookings = all.Where(b => b.BookingStatus == BookingStatus.Cancelled).ToList()
        };
    }

    public async Task<Booking?> GetBookingByIdForUserAsync(int bookingId, string userId)
    {
        return await _context.Bookings
            .AsNoTracking()
            .Include(b => b.Room)
                .ThenInclude(r => r!.RoomType)
            .Include(b => b.User)
            .FirstOrDefaultAsync(b => b.Id == bookingId && b.UserId == userId);
    }

    public async Task<ServiceResult> CancelBookingByGuestAsync(int bookingId, string userId)
    {
        var booking = await _context.Bookings
            .FirstOrDefaultAsync(b => b.Id == bookingId && b.UserId == userId);

        if (booking == null)
        {
            return ServiceResult.Fail("Booking not found or access denied.");
        }

        if (booking.BookingStatus == BookingStatus.CheckedIn || booking.BookingStatus == BookingStatus.CheckedOut)
        {
            return ServiceResult.Fail("Checked-in or checked-out bookings cannot be cancelled by guests.");
        }

        if (booking.BookingStatus == BookingStatus.Cancelled)
        {
            return ServiceResult.Fail("This booking is already cancelled.");
        }

        var hotelToday = DateHelper.GetHotelToday(_configuration["HotelSettings:TimeZoneId"]);
        if (booking.CheckInDate.Date <= hotelToday)
        {
            return ServiceResult.Fail("Guests can only cancel bookings before the check-in date. Please contact hotel staff for assistance.");
        }

        booking.BookingStatus = BookingStatus.Cancelled;
        booking.CancelledAt = DateTime.UtcNow;
        booking.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<(IReadOnlyList<Booking> Items, int TotalCount)> GetAdminBookingsAsync(
        string? search,
        BookingStatus? status,
        DateTime? fromDate,
        DateTime? toDate,
        int page,
        int pageSize)
    {
        var query = BuildAdminFilterQuery(search, status, fromDate, toDate);
        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(b => b.CreatedAt)
            .Skip((Math.Max(1, page) - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<Booking?> GetBookingByIdAsync(int bookingId)
    {
        return await _context.Bookings
            .AsNoTracking()
            .Include(b => b.Room)
                .ThenInclude(r => r!.RoomType)
            .Include(b => b.User)
            .FirstOrDefaultAsync(b => b.Id == bookingId);
    }

    public async Task<ServiceResult> TransitionBookingStatusAsync(int bookingId, BookingStatus targetStatus)
    {
        var booking = await _context.Bookings.FirstOrDefaultAsync(b => b.Id == bookingId);
        if (booking == null)
        {
            return ServiceResult.Fail("Booking not found.");
        }

        var current = booking.BookingStatus;
        if (current == targetStatus)
        {
            return ServiceResult.Fail($"Booking is already {targetStatus}.");
        }

        var hotelToday = DateHelper.GetHotelToday(_configuration["HotelSettings:TimeZoneId"]);

        bool isValidTransition = (current, targetStatus) switch
        {
            (BookingStatus.Pending, BookingStatus.Confirmed) => true,
            (BookingStatus.Pending, BookingStatus.Cancelled) => true,
            (BookingStatus.Confirmed, BookingStatus.CheckedIn) => true,
            (BookingStatus.Confirmed, BookingStatus.Cancelled) => true,
            (BookingStatus.CheckedIn, BookingStatus.CheckedOut) => true,
            _ => false
        };

        if (!isValidTransition)
        {
            return ServiceResult.Fail($"Invalid status transition from {current} to {targetStatus}.");
        }

        if (targetStatus == BookingStatus.CheckedIn)
        {
            if (hotelToday < booking.CheckInDate.Date || hotelToday >= booking.CheckOutDate.Date)
            {
                return ServiceResult.Fail("Check-in is only allowed on the check-in date or during the valid stay window.");
            }
        }

        booking.BookingStatus = targetStatus;
        booking.UpdatedAt = DateTime.UtcNow;
        if (targetStatus == BookingStatus.Cancelled)
        {
            booking.CancelledAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<string> ExportBookingsCsvAsync(string? search, BookingStatus? status, DateTime? fromDate, DateTime? toDate)
    {
        var bookings = await BuildAdminFilterQuery(search, status, fromDate, toDate)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("BookingReference,GuestName,GuestEmail,RoomNumber,RoomName,CheckInDate,CheckOutDate,Nights,Guests,PricePerNight,TotalAmount,Status,CreatedAt");

        foreach (var b in bookings)
        {
            sb.AppendLine(string.Join(",",
                EscapeCsv(b.BookingReference),
                EscapeCsv(b.User?.FullName ?? ""),
                EscapeCsv(b.User?.Email ?? ""),
                EscapeCsv(b.Room?.RoomNumber ?? ""),
                EscapeCsv(b.Room?.Name ?? ""),
                b.CheckInDate.ToString("yyyy-MM-dd"),
                b.CheckOutDate.ToString("yyyy-MM-dd"),
                b.NumberOfNights,
                b.NumberOfGuests,
                b.PricePerNight.ToString("F2"),
                b.TotalAmount.ToString("F2"),
                b.BookingStatus.ToString(),
                b.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss")));
        }

        return sb.ToString();
    }

    private IQueryable<Booking> BuildAdminFilterQuery(
        string? search,
        BookingStatus? status,
        DateTime? fromDate,
        DateTime? toDate)
    {
        IQueryable<Booking> query = _context.Bookings
            .AsNoTracking()
            .Include(b => b.User)
            .Include(b => b.Room)
                .ThenInclude(r => r!.RoomType);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(b =>
                b.BookingReference.ToLower().Contains(term) ||
                (b.User != null && b.User.FullName.ToLower().Contains(term)) ||
                (b.User != null && b.User.Email != null && b.User.Email.ToLower().Contains(term)) ||
                (b.Room != null && b.Room.RoomNumber.ToLower().Contains(term)));
        }

        if (status.HasValue)
        {
            query = query.Where(b => b.BookingStatus == status.Value);
        }

        if (fromDate.HasValue)
        {
            var from = fromDate.Value.Date;
            query = query.Where(b => b.CheckInDate >= from);
        }

        if (toDate.HasValue)
        {
            var to = toDate.Value.Date;
            query = query.Where(b => b.CheckOutDate <= to);
        }

        return query;
    }

    private async Task<string> GenerateUniqueReferenceAsync()
    {
        for (int attempt = 0; attempt < 5; attempt++)
        {
            var candidate = BookingReferenceGenerator.Generate();
            if (!await _context.Bookings.AnyAsync(b => b.BookingReference == candidate))
            {
                return candidate;
            }
        }
        return $"BK-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
    }

    private static string EscapeCsv(string value)
    {
        if (string.IsNullOrEmpty(value)) return "\"\"";
        return $"\"{value.Replace("\"", "\"\"")}\"";
    }
}
