using System.ComponentModel.DataAnnotations;

namespace HotelRoomBookingSystem.Models;

/// <summary>
/// Categorizes hotel rooms (e.g., Standard, Deluxe, Executive, Suite).
/// </summary>
public class RoomType
{
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Room> Rooms { get; set; } = new List<Room>();
}
