using System.Diagnostics;
using HotelRoomBookingSystem.Helpers;
using HotelRoomBookingSystem.Models;
using HotelRoomBookingSystem.Services.Interfaces;
using HotelRoomBookingSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace HotelRoomBookingSystem.Controllers;

public class HomeController : Controller
{
    private readonly IRoomService _roomService;
    private readonly IConfiguration _configuration;

    public HomeController(IRoomService roomService, IConfiguration configuration)
    {
        _roomService = roomService;
        _configuration = configuration;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var today = DateHelper.GetHotelToday(_configuration["HotelSettings:TimeZoneId"]);
        var featured = await _roomService.GetFeaturedRoomsAsync(4);
        var roomTypes = await _roomService.GetAllRoomTypesAsync();

        var model = new HomeViewModel
        {
            FeaturedRooms = featured,
            RoomTypes = roomTypes,
            Search = new RoomSearchViewModel
            {
                CheckInDate = today.AddDays(1),
                CheckOutDate = today.AddDays(2),
                NumberOfGuests = 2,
                RoomTypes = roomTypes
            }
        };

        return View(model);
    }

    [HttpGet]
    public IActionResult About()
    {
        return View();
    }

    [HttpGet]
    public IActionResult Contact()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Contact(string name, string email, string message)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(message))
        {
            TempData["ErrorMessage"] = "Please fill in your name, email, and message.";
            return View();
        }

        TempData["SuccessMessage"] = "Thank you for reaching out! Our concierge team will respond shortly.";
        return RedirectToAction(nameof(Contact));
    }

    [HttpGet]
    public new IActionResult StatusCode(int code)
    {
        if (code == 404)
        {
            Response.StatusCode = 404;
            return View("NotFound");
        }
        return View("Error", new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
