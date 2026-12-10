using HotelRoomBookingSystem.Data;
using HotelRoomBookingSystem.Enums;
using HotelRoomBookingSystem.Helpers;
using HotelRoomBookingSystem.Models;
using HotelRoomBookingSystem.Services;
using HotelRoomBookingSystem.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace HotelRoomBookingSystem.Tests;

public class RoomServiceTests
{
    private static IConfiguration BuildConfig() =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["HotelSettings:TimeZoneId"] = "India Standard Time"
            })
            .Build();

    [Fact]
    public async Task SearchAvailableRooms_ExcludesMaintenanceAndOverlappingRooms()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase($"RoomSearch_{Guid.NewGuid()}")
            .Options;

        await using var ctx = new ApplicationDbContext(options);
        var today = DateHelper.GetHotelToday("India Standard Time");

        ctx.RoomTypes.Add(new RoomType { Id = 1, Name = "Standard" });
        ctx.Rooms.AddRange(
            new Room { Id = 1, RoomNumber = "101", Name = "Available Room", RoomTypeId = 1, Description = "D", PricePerNight = 3000m, MaxOccupancy = 2, Status = RoomStatus.Active, IsActive = true },
            new Room { Id = 2, RoomNumber = "102", Name = "Booked Room", RoomTypeId = 1, Description = "D", PricePerNight = 3200m, MaxOccupancy = 2, Status = RoomStatus.Active, IsActive = true },
            new Room { Id = 3, RoomNumber = "103", Name = "Maintenance Room", RoomTypeId = 1, Description = "D", PricePerNight = 3000m, MaxOccupancy = 2, Status = RoomStatus.Maintenance, IsActive = false }
        );
        ctx.Bookings.Add(new Booking
        {
            BookingReference = "BK-OVERLAP",
            UserId = "u1",
            RoomId = 2,
            CheckInDate = today.AddDays(2),
            CheckOutDate = today.AddDays(5),
            NumberOfGuests = 1,
            NumberOfNights = 3,
            PricePerNight = 3200m,
            TotalAmount = 9600m,
            BookingStatus = BookingStatus.Confirmed
        });
        await ctx.SaveChangesAsync();

        var service = new RoomService(ctx, BuildConfig());
        var result = await service.SearchAvailableRoomsAsync(new RoomSearchViewModel
        {
            CheckInDate = today.AddDays(3),
            CheckOutDate = today.AddDays(4),
            NumberOfGuests = 2
        });

        Assert.Null(result.ValidationError);
        Assert.Single(result.Rooms);
        Assert.Equal("101", result.Rooms[0].RoomNumber);
    }

    [Fact]
    public async Task SetRoomStatus_PreventsDeactivation_WhenFutureConfirmedBookingExists()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase($"RoomGuard_{Guid.NewGuid()}")
            .Options;

        await using var ctx = new ApplicationDbContext(options);
        var today = DateHelper.GetHotelToday("India Standard Time");

        ctx.RoomTypes.Add(new RoomType { Id = 1, Name = "Standard" });
        ctx.Rooms.Add(new Room { Id = 1, RoomNumber = "101", Name = "Room 101", RoomTypeId = 1, Description = "D", PricePerNight = 3000m, MaxOccupancy = 2, Status = RoomStatus.Active, IsActive = true });
        ctx.Bookings.Add(new Booking
        {
            BookingReference = "BK-FUTURE",
            UserId = "u1",
            RoomId = 1,
            CheckInDate = today.AddDays(2),
            CheckOutDate = today.AddDays(4),
            NumberOfGuests = 1,
            NumberOfNights = 2,
            PricePerNight = 3000m,
            TotalAmount = 6000m,
            BookingStatus = BookingStatus.Confirmed
        });
        await ctx.SaveChangesAsync();

        var service = new RoomService(ctx, BuildConfig());
        var res = await service.SetRoomStatusAsync(1, RoomStatus.Maintenance);

        Assert.False(res.Succeeded);
        Assert.Contains("active or future confirmed bookings", res.ErrorMessage, StringComparison.OrdinalIgnoreCase);
    }
}
