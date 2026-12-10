using System.Text;
using HotelRoomBookingSystem.Areas.Admin.ViewModels;
using HotelRoomBookingSystem.Constants;
using HotelRoomBookingSystem.Enums;
using HotelRoomBookingSystem.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelRoomBookingSystem.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = RoleConstants.Admin)]
public class BookingsController : Controller
{
    private readonly IBookingService _bookingService;

    public BookingsController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? search, BookingStatus? status, DateTime? fromDate, DateTime? toDate, int page = 1)
    {
        var pageSize = AppConstants.DefaultPageSize;
        var (items, totalCount) = await _bookingService.GetAdminBookingsAsync(search, status, fromDate, toDate, page, pageSize);

        var model = new AdminBookingListViewModel
        {
            Search = search,
            Status = status,
            FromDate = fromDate,
            ToDate = toDate,
            Page = Math.Max(1, page),
            PageSize = pageSize,
            TotalCount = totalCount,
            Bookings = items
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var booking = await _bookingService.GetBookingByIdAsync(id);
        if (booking == null) return NotFound();
        return View(booking);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, BookingStatus targetStatus)
    {
        var result = await _bookingService.TransitionBookingStatusAsync(id, targetStatus);
        if (result.Succeeded)
        {
            TempData["SuccessMessage"] = $"Booking updated to {targetStatus}.";
        }
        else
        {
            TempData["ErrorMessage"] = result.ErrorMessage ?? "Invalid booking status transition.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> ExportCsv(string? search, BookingStatus? status, DateTime? fromDate, DateTime? toDate)
    {
        var csv = await _bookingService.ExportBookingsCsvAsync(search, status, fromDate, toDate);
        var bytes = Encoding.UTF8.GetBytes(csv);
        return File(bytes, "text/csv", $"bookings-{DateTime.UtcNow:yyyyMMdd-HHmm}.csv");
    }
}
