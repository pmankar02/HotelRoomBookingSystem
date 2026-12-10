using System.Globalization;

namespace HotelRoomBookingSystem.Helpers;

public static class CurrencyHelper
{
    private static readonly CultureInfo IndianCulture = new("en-IN");

    public static string FormatInr(decimal amount)
    {
        return string.Format(IndianCulture, "₹{0:N0}", amount);
    }

    public static string FormatInrExact(decimal amount)
    {
        return string.Format(IndianCulture, "₹{0:N2}", amount);
    }
}
