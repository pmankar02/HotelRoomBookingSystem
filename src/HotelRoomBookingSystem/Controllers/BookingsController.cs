using HotelRoomBookingSystem.Enums;
using HotelRoomBookingSystem.Helpers;
using HotelRoomBookingSystem.Models;
using HotelRoomBookingSystem.Services.Interfaces;
using HotelRoomBookingSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HotelRoomBookingSystem.Controllers;

[Authorize]
public class BookingsController : Controller
{
    private readonly IBookingService _bookingService;
    private readonly IRoomService _roomService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IConfiguration _configuration;

    public BookingsController(
        IBookingService bookingService,
        IRoomService roomService,
        UserManager<ApplicationUser> userManager,
        IConfiguration configuration)
    {
        _bookingService = bookingService;
        _roomService = roomService;
        _userManager = userManager;
        _configuration = configuration;
    }

    [HttpGet]
    public async Task<IActionResult> Create(int roomId, DateTime? checkInDate, DateTime? checkOutDate, int? numberOfGuests)
    {
        var room = await _roomService.GetRoomByIdAsync(roomId);
        if (room == null || !room.IsActive || room.Status != RoomStatus.Active)
        {
            TempData["ErrorMessage"] = "The selected room is not available for booking.";
            return RedirectToAction("Index", "Rooms");
        }

        var today = DateHelper.GetHotelToday(_configuration["HotelSettings:TimeZoneId"]);
        var checkIn = (checkInDate ?? today.AddDays(1)).Date;
        var checkOut = (checkOutDate ?? checkIn.AddDays(1)).Date;

        var model = new BookingCreateViewModel
        {
            RoomId = room.Id,
            RoomName = room.Name,
            RoomNumber = room.RoomNumber,
            RoomTypeName = room.RoomType?.Name ?? "Standard",
            ImageUrl = room.ImageUrl,
            MaxOccupancy = room.MaxOccupancy,
            PricePerNight = room.PricePerNight,
            CheckInDate = checkIn,
            CheckOutDate = checkOut,
            NumberOfGuests = Math.Clamp(numberOfGuests ?? 1, 1, room.MaxOccupancy)
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookingCreateViewModel model)
    {
        var room = await _roomService.GetRoomByIdAsync(model.RoomId);
        if (room == null)
        {
            TempData["ErrorMessage"] = "Selected room was not found.";
            return RedirectToAction("Index", "Rooms");
        }

        // Repopulate display-only fields from server database, never trust client values
        model.RoomName = room.Name;
        model.RoomNumber = room.RoomNumber;
        model.RoomTypeName = room.RoomType?.Name ?? "Standard";
        model.ImageUrl = room.ImageUrl;
        model.MaxOccupancy = room.MaxOccupancy;
        model.PricePerNight = room.PricePerNight;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return Challenge();
        }

        var result = await _bookingService.CreateBookingAsync(userId, model);
        if (!result.Succeeded || result.Data == null)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Unable to complete booking.");
            return View(model);
        }

        TempData["SuccessMessage"] = $"Booking {result.Data.BookingReference} confirmed!";
        return RedirectToAction(nameof(Confirmation), new { id = result.Data.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Confirmation(int id)
    {
        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return Challenge();
        }

        var booking = await _bookingService.GetBookingByIdForUserAsync(id, userId);
        if (booking == null)
        {
            return NotFound();
        }

        return View(booking);
    }

    [HttpGet]
    public async Task<IActionResult> MyBookings()
    {
        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return Challenge();
        }

        var model = await _bookingService.GetGuestBookingsAsync(userId);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return Challenge();
        }

        var booking = await _bookingService.GetBookingByIdForUserAsync(id, userId);
        if (booking == null)
        {
            return NotFound();
        }

        ViewBag.HotelToday = DateHelper.GetHotelToday(_configuration["HotelSettings:TimeZoneId"]);
        return View(booking);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return Challenge();
        }

        var result = await _bookingService.CancelBookingByGuestAsync(id, userId);
        if (result.Succeeded)
        {
            TempData["SuccessMessage"] = "Your booking has been cancelled successfully.";
        }
        else
        {
            TempData["ErrorMessage"] = result.ErrorMessage ?? "Unable to cancel booking.";
        }

        return RedirectToAction(nameof(MyBookings));
    }
}
