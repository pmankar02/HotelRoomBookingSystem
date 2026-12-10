namespace HotelRoomBookingSystem.Enums;

/// <summary>
/// Represents the operational status of a hotel room.
/// Availability for specific dates is computed dynamically from bookings, not stored here.
/// </summary>
public enum RoomStatus
{
    Active = 1,
    Maintenance = 2,
    Inactive = 3
}
