using HotelRoomBookingSystem.Areas.Admin.ViewModels;
using HotelRoomBookingSystem.Constants;
using HotelRoomBookingSystem.Data;
using HotelRoomBookingSystem.Enums;
using HotelRoomBookingSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelRoomBookingSystem.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = RoleConstants.Admin)]
public class GuestsController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _context;

    public GuestsController(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
    {
        _userManager = userManager;
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var guests = await _userManager.GetUsersInRoleAsync(RoleConstants.Guest);
        var bookingStats = await _context.Bookings
            .AsNoTracking()
            .GroupBy(b => b.UserId)
            .Select(g => new
            {
                UserId = g.Key,
                Count = g.Count(),
                CompletedSpend = g.Where(x => x.BookingStatus == BookingStatus.CheckedOut).Sum(x => (decimal?)x.TotalAmount) ?? 0m
            })
            .ToDictionaryAsync(x => x.UserId);

        var model = guests
            .OrderByDescending(u => u.CreatedAt)
            .Select(u =>
            {
                bookingStats.TryGetValue(u.Id, out var stat);
                return new AdminGuestViewModel
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    Email = u.Email ?? string.Empty,
                    PhoneNumber = u.PhoneNumber,
                    CreatedAt = u.CreatedAt,
                    TotalBookings = stat?.Count ?? 0,
                    TotalCompletedSpend = stat?.CompletedSpend ?? 0m
                };
            })
            .ToList();

        return View(model);
    }
}
