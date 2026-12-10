using HotelRoomBookingSystem.Enums;
using HotelRoomBookingSystem.Models;
using HotelRoomBookingSystem.ViewModels;

namespace HotelRoomBookingSystem.Services.Interfaces;

public interface IRoomService
{
    Task<RoomSearchViewModel> SearchAvailableRoomsAsync(RoomSearchViewModel filter);
    Task<IReadOnlyList<Room>> GetFeaturedRoomsAsync(int count = 4);
    Task<Room?> GetRoomByIdAsync(int id);
    Task<IReadOnlyList<RoomType>> GetAllRoomTypesAsync();
    Task<RoomType?> GetRoomTypeByIdAsync(int id);

    // Admin room management
    Task<IReadOnlyList<Room>> GetAdminRoomsAsync(string? search, int? roomTypeId, RoomStatus? status);
    Task<ServiceResult<Room>> CreateRoomAsync(Room room);
    Task<ServiceResult<Room>> UpdateRoomAsync(Room room);
    Task<ServiceResult> SetRoomStatusAsync(int roomId, RoomStatus newStatus);
    Task<bool> HasBookingHistoryAsync(int roomId);

    // Admin room type management
    Task<ServiceResult<RoomType>> CreateRoomTypeAsync(string name, string description);
    Task<ServiceResult<RoomType>> UpdateRoomTypeAsync(int id, string name, string description);
    Task<ServiceResult> DeleteRoomTypeAsync(int id);
}
