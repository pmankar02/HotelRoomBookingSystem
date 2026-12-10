using System.ComponentModel.DataAnnotations;
using HotelRoomBookingSystem.Enums;

namespace HotelRoomBookingSystem.Models;

/// <summary>
/// Represents a physical hotel room that can be booked across date ranges.
/// </summary>
public class Room
{
    public int Id { get; set; }

    [Required]
    [MaxLength(20)]
    public string RoomNumber { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    public int RoomTypeId { get; set; }

    [Required]
    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, 1000000)]
    public decimal PricePerNight { get; set; }

    [Range(1, 20)]
    public int MaxOccupancy { get; set; }

    [MaxLength(300)]
    public string ImageUrl { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Amenities { get; set; } = string.Empty;

    public RoomStatus Status { get; set; } = RoomStatus.Active;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public RoomType? RoomType { get; set; }

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
