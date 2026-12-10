using HotelRoomBookingSystem.Areas.Admin.ViewModels;
using HotelRoomBookingSystem.Constants;
using HotelRoomBookingSystem.Enums;
using HotelRoomBookingSystem.Models;
using HotelRoomBookingSystem.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelRoomBookingSystem.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = RoleConstants.Admin)]
public class RoomsController : Controller
{
    private readonly IRoomService _roomService;
    private readonly IFileUploadService _fileUploadService;

    public RoomsController(IRoomService roomService, IFileUploadService fileUploadService)
    {
        _roomService = roomService;
        _fileUploadService = fileUploadService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? search, int? roomTypeId, RoomStatus? status)
    {
        var rooms = await _roomService.GetAdminRoomsAsync(search, roomTypeId, status);
        var types = await _roomService.GetAllRoomTypesAsync();

        var model = new AdminRoomListViewModel
        {
            Search = search,
            RoomTypeId = roomTypeId,
            Status = status,
            Rooms = rooms,
            RoomTypes = types
        };
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var room = await _roomService.GetRoomByIdAsync(id);
        if (room == null) return NotFound();

        ViewBag.HasBookingHistory = await _roomService.HasBookingHistoryAsync(id);
        return View(room);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new AdminRoomFormViewModel
        {
            RoomTypes = await _roomService.GetAllRoomTypesAsync()
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AdminRoomFormViewModel model)
    {
        model.RoomTypes = await _roomService.GetAllRoomTypesAsync();
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        string imageUrl = AppConstants.DefaultRoomImage;
        if (model.ImageFile != null && model.ImageFile.Length > 0)
        {
            var uploadResult = await _fileUploadService.UploadRoomImageAsync(model.ImageFile);
            if (!uploadResult.Succeeded)
            {
                ModelState.AddModelError(nameof(model.ImageFile), uploadResult.ErrorMessage!);
                return View(model);
            }
            imageUrl = uploadResult.Data!;
        }

        var room = new Room
        {
            RoomNumber = model.RoomNumber,
            Name = model.Name,
            RoomTypeId = model.RoomTypeId,
            Description = model.Description,
            PricePerNight = model.PricePerNight,
            MaxOccupancy = model.MaxOccupancy,
            Amenities = model.Amenities,
            Status = model.Status,
            ImageUrl = imageUrl
        };

        var result = await _roomService.CreateRoomAsync(room);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            return View(model);
        }

        TempData["SuccessMessage"] = $"Room {room.RoomNumber} ({room.Name}) created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var room = await _roomService.GetRoomByIdAsync(id);
        if (room == null) return NotFound();

        var model = new AdminRoomFormViewModel
        {
            Id = room.Id,
            RoomNumber = room.RoomNumber,
            Name = room.Name,
            RoomTypeId = room.RoomTypeId,
            Description = room.Description,
            PricePerNight = room.PricePerNight,
            MaxOccupancy = room.MaxOccupancy,
            Amenities = room.Amenities,
            Status = room.Status,
            ExistingImageUrl = room.ImageUrl,
            RoomTypes = await _roomService.GetAllRoomTypesAsync()
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(AdminRoomFormViewModel model)
    {
        model.RoomTypes = await _roomService.GetAllRoomTypesAsync();
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        string? newImageUrl = null;
        if (model.ImageFile != null && model.ImageFile.Length > 0)
        {
            var uploadResult = await _fileUploadService.UploadRoomImageAsync(model.ImageFile);
            if (!uploadResult.Succeeded)
            {
                ModelState.AddModelError(nameof(model.ImageFile), uploadResult.ErrorMessage!);
                return View(model);
            }
            newImageUrl = uploadResult.Data;
        }

        var room = new Room
        {
            Id = model.Id,
            RoomNumber = model.RoomNumber,
            Name = model.Name,
            RoomTypeId = model.RoomTypeId,
            Description = model.Description,
            PricePerNight = model.PricePerNight,
            MaxOccupancy = model.MaxOccupancy,
            Amenities = model.Amenities,
            Status = model.Status,
            ImageUrl = newImageUrl ?? model.ExistingImageUrl ?? AppConstants.DefaultRoomImage
        };

        var result = await _roomService.UpdateRoomAsync(room);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            return View(model);
        }

        TempData["SuccessMessage"] = $"Room {room.RoomNumber} updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetStatus(int id, RoomStatus status)
    {
        var result = await _roomService.SetRoomStatusAsync(id, status);
        if (result.Succeeded)
        {
            TempData["SuccessMessage"] = $"Room status updated to {status}.";
        }
        else
        {
            TempData["ErrorMessage"] = result.ErrorMessage ?? "Failed to update room status.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> RoomTypes()
    {
        var types = await _roomService.GetAllRoomTypesAsync();
        return View(types);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateRoomType(RoomTypeFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Room type name is required.";
            return RedirectToAction(nameof(RoomTypes));
        }

        var result = await _roomService.CreateRoomTypeAsync(model.Name, model.Description);
        TempData[result.Succeeded ? "SuccessMessage" : "ErrorMessage"] =
            result.Succeeded ? $"Room type '{model.Name}' created." : result.ErrorMessage;

        return RedirectToAction(nameof(RoomTypes));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteRoomType(int id)
    {
        var result = await _roomService.DeleteRoomTypeAsync(id);
        TempData[result.Succeeded ? "SuccessMessage" : "ErrorMessage"] =
            result.Succeeded ? "Room type deleted." : result.ErrorMessage;
        return RedirectToAction(nameof(RoomTypes));
    }
}
