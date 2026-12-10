using HotelRoomBookingSystem.Enums;
using HotelRoomBookingSystem.Models;
using HotelRoomBookingSystem.ViewModels;

namespace HotelRoomBookingSystem.Services.Interfaces;

public interface IBookingService
{
    Task<bool> IsRoomAvailableAsync(int roomId, DateTime checkInDate, DateTime checkOutDate);
    Task<ServiceResult<Booking>> CreateBookingAsync(string userId, BookingCreateViewModel model);
    Task<MyBookingsViewModel> GetGuestBookingsAsync(string userId);
    Task<Booking?> GetBookingByIdForUserAsync(int bookingId, string userId);
    Task<ServiceResult> CancelBookingByGuestAsync(int bookingId, string userId);

    // Admin booking management
    Task<(IReadOnlyList<Booking> Items, int TotalCount)> GetAdminBookingsAsync(
        string? search,
        BookingStatus? status,
        DateTime? fromDate,
        DateTime? toDate,
        int page,
        int pageSize);

    Task<Booking?> GetBookingByIdAsync(int bookingId);
    Task<ServiceResult> TransitionBookingStatusAsync(int bookingId, BookingStatus targetStatus);
    Task<string> ExportBookingsCsvAsync(string? search, BookingStatus? status, DateTime? fromDate, DateTime? toDate);
}
