using HotelRoomBookingSystem.Constants;

namespace HotelRoomBookingSystem.Helpers;

/// <summary>
/// Provides consistent hotel-timezone date calculations across services and controllers.
/// </summary>
public static class DateHelper
{
    public static DateTime GetHotelToday(string? timeZoneId = null)
    {
        var tzId = string.IsNullOrWhiteSpace(timeZoneId) ? AppConstants.DefaultTimeZoneId : timeZoneId;
        try
        {
            var tz = TimeZoneInfo.FindSystemTimeZoneById(tzId);
            return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tz).Date;
        }
        catch (TimeZoneNotFoundException)
        {
            // Fallback for Linux/non-Windows environments using IANA ID
            try
            {
                var tz = TimeZoneInfo.FindSystemTimeZoneById("Asia/Kolkata");
                return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tz).Date;
            }
            catch
            {
                return DateTime.UtcNow.Date;
            }
        }
    }

    public static int CalculateNights(DateTime checkInDate, DateTime checkOutDate)
    {
        return (checkOutDate.Date - checkInDate.Date).Days;
    }
}
