using HotelRoomBookingSystem.Areas.Admin.ViewModels;

namespace HotelRoomBookingSystem.Services.Interfaces;

public interface IDashboardService
{
    Task<DashboardViewModel> GetDashboardDataAsync();
}
