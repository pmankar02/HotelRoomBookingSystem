namespace HotelRoomBookingSystem.Enums;

/// <summary>
/// Represents the lifecycle state of a room booking.
/// </summary>
public enum BookingStatus
{
    Pending = 1,
    Confirmed = 2,
    CheckedIn = 3,
    CheckedOut = 4,
    Cancelled = 5
}
