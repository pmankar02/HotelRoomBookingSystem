using HotelRoomBookingSystem.Constants;
using HotelRoomBookingSystem.Data;
using HotelRoomBookingSystem.Enums;
using HotelRoomBookingSystem.Helpers;
using HotelRoomBookingSystem.Models;
using HotelRoomBookingSystem.Services.Interfaces;
using HotelRoomBookingSystem.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace HotelRoomBookingSystem.Services;

public class RoomService : IRoomService
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;

    private static readonly BookingStatus[] BlockingStatuses =
    {
        BookingStatus.Pending,
        BookingStatus.Confirmed,
        BookingStatus.CheckedIn
    };

    public RoomService(ApplicationDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task<RoomSearchViewModel> SearchAvailableRoomsAsync(RoomSearchViewModel filter)
    {
        var hotelToday = DateHelper.GetHotelToday(_configuration["HotelSettings:TimeZoneId"]);
        var roomTypes = await GetAllRoomTypesAsync();
        filter.RoomTypes = roomTypes;

        if (filter.CheckInDate.HasValue ^ filter.CheckOutDate.HasValue)
        {
            filter.ValidationError = "Please select both check-in and check-out dates.";
            filter.Rooms = Array.Empty<Room>();
            return filter;
        }

        if (filter.CheckInDate.HasValue && filter.CheckOutDate.HasValue)
        {
            var checkIn = filter.CheckInDate.Value.Date;
            var checkOut = filter.CheckOutDate.Value.Date;

            if (checkIn < hotelToday)
            {
                filter.ValidationError = "Check-in date cannot be in the past.";
                filter.Rooms = Array.Empty<Room>();
                return filter;
            }

            if (checkOut <= checkIn)
            {
                filter.ValidationError = "Check-out date must be after the check-in date (minimum 1 night).";
                filter.Rooms = Array.Empty<Room>();
                return filter;
            }
        }

        IQueryable<Room> query = _context.Rooms
            .AsNoTracking()
            .Include(r => r.RoomType)
            .Where(r => r.IsActive && r.Status == RoomStatus.Active);

        if (filter.NumberOfGuests > 0)
        {
            query = query.Where(r => r.MaxOccupancy >= filter.NumberOfGuests);
        }

        if (filter.RoomTypeId.HasValue && filter.RoomTypeId.Value > 0)
        {
            query = query.Where(r => r.RoomTypeId == filter.RoomTypeId.Value);
        }

        if (filter.MinPrice.HasValue && filter.MinPrice.Value > 0)
        {
            query = query.Where(r => r.PricePerNight >= filter.MinPrice.Value);
        }

        if (filter.MaxPrice.HasValue && filter.MaxPrice.Value > 0)
        {
            query = query.Where(r => r.PricePerNight <= filter.MaxPrice.Value);
        }

        if (filter.CheckInDate.HasValue && filter.CheckOutDate.HasValue)
        {
            var reqCheckIn = filter.CheckInDate.Value.Date;
            var reqCheckOut = filter.CheckOutDate.Value.Date;

            query = query.Where(r => !r.Bookings.Any(b =>
                BlockingStatuses.Contains(b.BookingStatus) &&
                b.CheckInDate < reqCheckOut &&
                b.CheckOutDate > reqCheckIn));
        }

        query = filter.SortBy switch
        {
            "price_desc" => query.OrderByDescending(r => r.PricePerNight),
            "capacity_desc" => query.OrderByDescending(r => r.MaxOccupancy).ThenBy(r => r.PricePerNight),
            _ => query.OrderBy(r => r.PricePerNight)
        };

        filter.Rooms = await query.ToListAsync();
        return filter;
    }

    public async Task<IReadOnlyList<Room>> GetFeaturedRoomsAsync(int count = 4)
    {
        return await _context.Rooms
            .AsNoTracking()
            .Include(r => r.RoomType)
            .Where(r => r.IsActive && r.Status == RoomStatus.Active)
            .OrderBy(r => r.PricePerNight)
            .Take(count)
            .ToListAsync();
    }

    public async Task<Room?> GetRoomByIdAsync(int id)
    {
        return await _context.Rooms
            .AsNoTracking()
            .Include(r => r.RoomType)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<IReadOnlyList<RoomType>> GetAllRoomTypesAsync()
    {
        return await _context.RoomTypes
            .AsNoTracking()
            .OrderBy(rt => rt.Id)
            .ToListAsync();
    }

    public async Task<RoomType?> GetRoomTypeByIdAsync(int id)
    {
        return await _context.RoomTypes
            .AsNoTracking()
            .FirstOrDefaultAsync(rt => rt.Id == id);
    }

    public async Task<IReadOnlyList<Room>> GetAdminRoomsAsync(string? search, int? roomTypeId, RoomStatus? status)
    {
        IQueryable<Room> query = _context.Rooms
            .AsNoTracking()
            .Include(r => r.RoomType);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(r =>
                r.RoomNumber.ToLower().Contains(term) ||
                r.Name.ToLower().Contains(term));
        }

        if (roomTypeId.HasValue && roomTypeId.Value > 0)
        {
            query = query.Where(r => r.RoomTypeId == roomTypeId.Value);
        }

        if (status.HasValue)
        {
            query = query.Where(r => r.Status == status.Value);
        }

        return await query.OrderBy(r => r.RoomNumber).ToListAsync();
    }

    public async Task<ServiceResult<Room>> CreateRoomAsync(Room room)
    {
        if (room.PricePerNight <= 0)
        {
            return ServiceResult<Room>.Fail("Room price must be greater than zero.");
        }

        var normalizedNumber = room.RoomNumber.Trim();
        var duplicate = await _context.Rooms.AnyAsync(r => r.RoomNumber == normalizedNumber);
        if (duplicate)
        {
            return ServiceResult<Room>.Fail($"Room number '{normalizedNumber}' already exists.");
        }

        room.RoomNumber = normalizedNumber;
        room.Name = room.Name.Trim();
        room.Description = room.Description.Trim();
        room.Amenities = room.Amenities?.Trim() ?? string.Empty;
        room.ImageUrl = string.IsNullOrWhiteSpace(room.ImageUrl) ? AppConstants.DefaultRoomImage : room.ImageUrl;
        room.IsActive = room.Status == RoomStatus.Active;
        room.CreatedAt = DateTime.UtcNow;
        room.UpdatedAt = DateTime.UtcNow;

        _context.Rooms.Add(room);
        await _context.SaveChangesAsync();

        return ServiceResult<Room>.Ok(room);
    }

    public async Task<ServiceResult<Room>> UpdateRoomAsync(Room room)
    {
        if (room.PricePerNight <= 0)
        {
            return ServiceResult<Room>.Fail("Room price must be greater than zero.");
        }

        var existing = await _context.Rooms.FirstOrDefaultAsync(r => r.Id == room.Id);
        if (existing == null)
        {
            return ServiceResult<Room>.Fail("Room not found.");
        }

        var normalizedNumber = room.RoomNumber.Trim();
        var duplicate = await _context.Rooms.AnyAsync(r => r.RoomNumber == normalizedNumber && r.Id != room.Id);
        if (duplicate)
        {
            return ServiceResult<Room>.Fail($"Another room with number '{normalizedNumber}' already exists.");
        }

        if (room.Status != RoomStatus.Active && existing.Status == RoomStatus.Active)
        {
            var guardResult = await ValidateNoFutureActiveBookingsAsync(existing.Id, room.Status);
            if (!guardResult.Succeeded)
            {
                return ServiceResult<Room>.Fail(guardResult.ErrorMessage!);
            }
        }

        existing.RoomNumber = normalizedNumber;
        existing.Name = room.Name.Trim();
        existing.RoomTypeId = room.RoomTypeId;
        existing.Description = room.Description.Trim();
        existing.PricePerNight = room.PricePerNight;
        existing.MaxOccupancy = room.MaxOccupancy;
        existing.Amenities = room.Amenities?.Trim() ?? string.Empty;
        existing.Status = room.Status;
        existing.IsActive = room.Status == RoomStatus.Active;
        if (!string.IsNullOrWhiteSpace(room.ImageUrl))
        {
            existing.ImageUrl = room.ImageUrl;
        }
        existing.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return ServiceResult<Room>.Ok(existing);
    }

    public async Task<ServiceResult> SetRoomStatusAsync(int roomId, RoomStatus newStatus)
    {
        var room = await _context.Rooms.FirstOrDefaultAsync(r => r.Id == roomId);
        if (room == null)
        {
            return ServiceResult.Fail("Room not found.");
        }

        if (newStatus != RoomStatus.Active)
        {
            var guardResult = await ValidateNoFutureActiveBookingsAsync(roomId, newStatus);
            if (!guardResult.Succeeded)
            {
                return guardResult;
            }
        }

        room.Status = newStatus;
        room.IsActive = newStatus == RoomStatus.Active;
        room.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<bool> HasBookingHistoryAsync(int roomId)
    {
        return await _context.Bookings.AnyAsync(b => b.RoomId == roomId);
    }

    public async Task<ServiceResult<RoomType>> CreateRoomTypeAsync(string name, string description)
    {
        var cleanName = name.Trim();
        if (string.IsNullOrWhiteSpace(cleanName))
        {
            return ServiceResult<RoomType>.Fail("Room type name is required.");
        }

        if (await _context.RoomTypes.AnyAsync(rt => rt.Name.ToLower() == cleanName.ToLower()))
        {
            return ServiceResult<RoomType>.Fail($"Room type '{cleanName}' already exists.");
        }

        var roomType = new RoomType
        {
            Name = cleanName,
            Description = description?.Trim() ?? string.Empty,
            CreatedAt = DateTime.UtcNow
        };

        _context.RoomTypes.Add(roomType);
        await _context.SaveChangesAsync();
        return ServiceResult<RoomType>.Ok(roomType);
    }

    public async Task<ServiceResult<RoomType>> UpdateRoomTypeAsync(int id, string name, string description)
    {
        var existing = await _context.RoomTypes.FirstOrDefaultAsync(rt => rt.Id == id);
        if (existing == null)
        {
            return ServiceResult<RoomType>.Fail("Room type not found.");
        }

        var cleanName = name.Trim();
        if (await _context.RoomTypes.AnyAsync(rt => rt.Name.ToLower() == cleanName.ToLower() && rt.Id != id))
        {
            return ServiceResult<RoomType>.Fail($"Room type '{cleanName}' already exists.");
        }

        existing.Name = cleanName;
        existing.Description = description?.Trim() ?? string.Empty;
        await _context.SaveChangesAsync();
        return ServiceResult<RoomType>.Ok(existing);
    }

    public async Task<ServiceResult> DeleteRoomTypeAsync(int id)
    {
        var existing = await _context.RoomTypes.FirstOrDefaultAsync(rt => rt.Id == id);
        if (existing == null)
        {
            return ServiceResult.Fail("Room type not found.");
        }

        var inUse = await _context.Rooms.AnyAsync(r => r.RoomTypeId == id);
        if (inUse)
        {
            return ServiceResult.Fail("Cannot delete a room type that is assigned to existing rooms.");
        }

        _context.RoomTypes.Remove(existing);
        await _context.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    private async Task<ServiceResult> ValidateNoFutureActiveBookingsAsync(int roomId, RoomStatus targetStatus)
    {
        var hotelToday = DateHelper.GetHotelToday(_configuration["HotelSettings:TimeZoneId"]);
        var hasBlockingBookings = await _context.Bookings.AnyAsync(b =>
            b.RoomId == roomId &&
            (b.BookingStatus == BookingStatus.Confirmed ||
             b.BookingStatus == BookingStatus.CheckedIn ||
             b.BookingStatus == BookingStatus.Pending) &&
            b.CheckOutDate > hotelToday);

        if (hasBlockingBookings)
        {
            return ServiceResult.Fail(
                $"Cannot change room status to {targetStatus} while active or future confirmed bookings exist. Cancel or complete those bookings first.");
        }

        return ServiceResult.Ok();
    }
}
