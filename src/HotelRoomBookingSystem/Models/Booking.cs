using System.ComponentModel.DataAnnotations;
using HotelRoomBookingSystem.Enums;

namespace HotelRoomBookingSystem.Models;

/// <summary>
/// Represents a guest reservation for a specific room and date range.
/// </summary>
public class Booking
{
    public int Id { get; set; }

    [Required]
    [MaxLength(30)]
    public string BookingReference { get; set; } = string.Empty;

    [Required]
    public string UserId { get; set; } = string.Empty;

    public int RoomId { get; set; }

    public DateTime CheckInDate { get; set; }

    public DateTime CheckOutDate { get; set; }

    [Range(1, 20)]
    public int NumberOfGuests { get; set; }

    [Range(1, 365)]
    public int NumberOfNights { get; set; }

    [Range(0.01, 1000000)]
    public decimal PricePerNight { get; set; }

    [Range(0.01, 100000000)]
    public decimal TotalAmount { get; set; }

    public BookingStatus BookingStatus { get; set; } = BookingStatus.Confirmed;

    [MaxLength(500)]
    public string? SpecialRequests { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? CancelledAt { get; set; }

    public ApplicationUser? User { get; set; }

    public Room? Room { get; set; }
}
