using HotelRoomBookingSystem.Models;

namespace HotelRoomBookingSystem.ViewModels;

public class MyBookingsViewModel
{
    public IReadOnlyList<Booking> UpcomingBookings { get; set; } = Array.Empty<Booking>();
    public IReadOnlyList<Booking> PreviousBookings { get; set; } = Array.Empty<Booking>();
    public IReadOnlyList<Booking> CancelledBookings { get; set; } = Array.Empty<Booking>();
    public DateTime HotelToday { get; set; }
}

public class HomeViewModel
{
    public RoomSearchViewModel Search { get; set; } = new();
    public IReadOnlyList<Room> FeaturedRooms { get; set; } = Array.Empty<Room>();
    public IReadOnlyList<RoomType> RoomTypes { get; set; } = Array.Empty<RoomType>();
}
