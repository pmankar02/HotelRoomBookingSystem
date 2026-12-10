using System.Security.Cryptography;

namespace HotelRoomBookingSystem.Helpers;

public static class BookingReferenceGenerator
{
    private const string Alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    public static string Generate()
    {
        var datePart = DateTime.UtcNow.ToString("yyyyMMdd");
        Span<byte> randomBytes = stackalloc byte[6];
        RandomNumberGenerator.Fill(randomBytes);

        Span<char> suffix = stackalloc char[6];
        for (int i = 0; i < 6; i++)
        {
            suffix[i] = Alphabet[randomBytes[i] % Alphabet.Length];
        }

        return $"BK-{datePart}-{new string(suffix)}";
    }
}
