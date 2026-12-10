using HotelRoomBookingSystem.Enums;
using HotelRoomBookingSystem.Helpers;
using HotelRoomBookingSystem.Services.Interfaces;
using HotelRoomBookingSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace HotelRoomBookingSystem.Controllers;

public class RoomsController : Controller
{
    private readonly IRoomService _roomService;
    private readonly IBookingService _bookingService;
    private readonly IConfiguration _configuration;

    public RoomsController(
        IRoomService roomService,
        IBookingService bookingService,
        IConfiguration configuration)
    {
        _roomService = roomService;
        _bookingService = bookingService;
        _configuration = configuration;
    }

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] RoomSearchViewModel filter)
    {
        var result = await _roomService.SearchAvailableRoomsAsync(filter);
        return View(result);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, DateTime? checkInDate, DateTime? checkOutDate, int? numberOfGuests)
    {
        var room = await _roomService.GetRoomByIdAsync(id);
        if (room == null || !room.IsActive || room.Status != RoomStatus.Active)
        {
            return NotFound();
        }

        var today = DateHelper.GetHotelToday(_configuration["HotelSettings:TimeZoneId"]);
        var checkIn = (checkInDate ?? today.AddDays(1)).Date;
        var checkOut = (checkOutDate ?? checkIn.AddDays(1)).Date;
        var guests = Math.Clamp(numberOfGuests ?? 1, 1, room.MaxOccupancy);

        bool? isAvailable = null;
        string? availabilityMessage = null;

        if (checkIn < today)
        {
            isAvailable = false;
            availabilityMessage = "Check-in date cannot be in the past.";
        }
        else if (checkOut <= checkIn)
        {
            isAvailable = false;
            availabilityMessage = "Check-out date must be after the check-in date.";
        }
        else
        {
            isAvailable = await _bookingService.IsRoomAvailableAsync(id, checkIn, checkOut);
            availabilityMessage = isAvailable.Value
                ? $"Available for {DateHelper.CalculateNights(checkIn, checkOut)} night(s) ({checkIn:dd MMM} – {checkOut:dd MMM})."
                : "This room is already reserved for the selected dates. Please try different dates.";
        }

        var model = new RoomDetailsViewModel
        {
            Room = room,
            CheckInDate = checkIn,
            CheckOutDate = checkOut,
            NumberOfGuests = guests,
            IsAvailableForSelectedDates = isAvailable,
            AvailabilityMessage = availabilityMessage
        };

        return View(model);
    }
}
