using System.ComponentModel.DataAnnotations;
using HotelRoomBookingSystem.Enums;
using HotelRoomBookingSystem.Models;

namespace HotelRoomBookingSystem.Areas.Admin.ViewModels;

public class DashboardViewModel
{
    public int TotalRooms { get; set; }
    public int ActiveRooms { get; set; }
    public int MaintenanceRooms { get; set; }
    public int AvailableRoomsToday { get; set; }
    public int OccupiedRoomsToday { get; set; }

    public int TotalBookings { get; set; }
    public int ConfirmedBookings { get; set; }
    public int CancelledBookings { get; set; }
    public int TodaysCheckIns { get; set; }
    public int TodaysCheckOuts { get; set; }
    public int TotalRegisteredGuests { get; set; }

    public decimal CompletedStayRevenue { get; set; }
    public decimal ConfirmedUpcomingRevenue { get; set; }

    public IReadOnlyList<Booking> RecentBookings { get; set; } = Array.Empty<Booking>();
    public IReadOnlyList<string> MonthlyLabels { get; set; } = Array.Empty<string>();
    public IReadOnlyList<decimal> MonthlyRevenue { get; set; } = Array.Empty<decimal>();
    public Dictionary<string, int> BookingStatusCounts { get; set; } = new();
    public double OccupancyRateToday { get; set; }
}

public class AdminRoomFormViewModel
{
    public int Id { get; set; }

    [Required]
    [MaxLength(20)]
    [Display(Name = "Room Number")]
    public string RoomNumber { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    [Display(Name = "Room Name")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Room Type")]
    public int RoomTypeId { get; set; }

    [Required]
    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [Range(1, 1000000, ErrorMessage = "Price per night must be greater than zero.")]
    [Display(Name = "Price Per Night (INR)")]
    public decimal PricePerNight { get; set; }

    [Required]
    [Range(1, 20)]
    [Display(Name = "Max Occupancy")]
    public int MaxOccupancy { get; set; } = 2;

    [MaxLength(500)]
    public string Amenities { get; set; } = string.Empty;

    public RoomStatus Status { get; set; } = RoomStatus.Active;

    public string? ExistingImageUrl { get; set; }

    [Display(Name = "Room Image (JPG, PNG, WebP, max 5 MB)")]
    public IFormFile? ImageFile { get; set; }

    public IReadOnlyList<RoomType> RoomTypes { get; set; } = Array.Empty<RoomType>();
}

public class AdminRoomListViewModel
{
    public string? Search { get; set; }
    public int? RoomTypeId { get; set; }
    public RoomStatus? Status { get; set; }
    public IReadOnlyList<Room> Rooms { get; set; } = Array.Empty<Room>();
    public IReadOnlyList<RoomType> RoomTypes { get; set; } = Array.Empty<RoomType>();
}

public class AdminBookingListViewModel
{
    public string? Search { get; set; }
    public BookingStatus? Status { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public int TotalCount { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    public IReadOnlyList<Booking> Bookings { get; set; } = Array.Empty<Booking>();
}

public class RoomTypeFormViewModel
{
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;
}

public class AdminGuestViewModel
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public DateTime CreatedAt { get; set; }
    public int TotalBookings { get; set; }
    public decimal TotalCompletedSpend { get; set; }
}
