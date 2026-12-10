namespace HotelRoomBookingSystem.Services.Interfaces;

public record ServiceResult(bool Succeeded, string? ErrorMessage = null)
{
    public static ServiceResult Ok() => new(true);
    public static ServiceResult Fail(string message) => new(false, message);
}

public record ServiceResult<T>(bool Succeeded, T? Data = default, string? ErrorMessage = null)
{
    public static ServiceResult<T> Ok(T data) => new(true, data);
    public static ServiceResult<T> Fail(string message) => new(false, default, message);
}
