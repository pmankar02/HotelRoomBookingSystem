using System.ComponentModel.DataAnnotations;
using HotelRoomBookingSystem.Models;

namespace HotelRoomBookingSystem.ViewModels;

public class RoomDetailsViewModel
{
    public Room Room { get; set; } = null!;
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public int NumberOfGuests { get; set; } = 1;
    public bool? IsAvailableForSelectedDates { get; set; }
    public string? AvailabilityMessage { get; set; }
}

public class BookingCreateViewModel
{
    public int RoomId { get; set; }
    public string RoomName { get; set; } = string.Empty;
    public string RoomNumber { get; set; } = string.Empty;
    public string RoomTypeName { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public int MaxOccupancy { get; set; }
    public decimal PricePerNight { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Check-in Date")]
    public DateTime CheckInDate { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Check-out Date")]
    public DateTime CheckOutDate { get; set; }

    [Required]
    [Range(1, 20, ErrorMessage = "Number of guests must be at least 1.")]
    [Display(Name = "Number of Guests")]
    public int NumberOfGuests { get; set; } = 1;

    [MaxLength(500)]
    [Display(Name = "Special Requests")]
    public string? SpecialRequests { get; set; }

    public int NumberOfNights => Math.Max(0, (CheckOutDate.Date - CheckInDate.Date).Days);
    public decimal EstimatedTotal => NumberOfNights * PricePerNight;
}
