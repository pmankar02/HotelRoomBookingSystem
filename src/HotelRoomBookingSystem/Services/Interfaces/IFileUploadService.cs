namespace HotelRoomBookingSystem.Services.Interfaces;

public interface IFileUploadService
{
    Task<ServiceResult<string>> UploadRoomImageAsync(IFormFile file);
}
