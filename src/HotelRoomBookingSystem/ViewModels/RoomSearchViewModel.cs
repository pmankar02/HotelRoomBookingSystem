using HotelRoomBookingSystem.Models;

namespace HotelRoomBookingSystem.ViewModels;

public class RoomSearchViewModel
{
    public DateTime? CheckInDate { get; set; }
    public DateTime? CheckOutDate { get; set; }
    public int NumberOfGuests { get; set; } = 1;
    public int? RoomTypeId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string SortBy { get; set; } = "price_asc";

    public IReadOnlyList<Room> Rooms { get; set; } = Array.Empty<Room>();
    public IReadOnlyList<RoomType> RoomTypes { get; set; } = Array.Empty<RoomType>();
    public string? ValidationError { get; set; }
    public bool HasDateFilter => CheckInDate.HasValue && CheckOutDate.HasValue;
}
