using HotelRoomBookingSystem.Data;
using HotelRoomBookingSystem.Enums;
using HotelRoomBookingSystem.Helpers;
using HotelRoomBookingSystem.Models;
using HotelRoomBookingSystem.Services;
using HotelRoomBookingSystem.ViewModels;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace HotelRoomBookingSystem.Tests;

public class BookingServiceTests
{
    private static IConfiguration BuildConfig() =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["HotelSettings:TimeZoneId"] = "India Standard Time"
            })
            .Build();

    private static ApplicationDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase($"HotelTestDb_{Guid.NewGuid()}")
            .Options;
        return new ApplicationDbContext(options);
    }

    private static async Task<(ApplicationUser User, Room Room)> SeedBasicRoomAndUserAsync(
        ApplicationDbContext ctx,
        decimal price = 5000m,
        int maxOccupancy = 2,
        RoomStatus status = RoomStatus.Active)
    {
        var user = new ApplicationUser
        {
            Id = "guest-1",
            UserName = "guest1@test.com",
            Email = "guest1@test.com",
            FullName = "Test Guest"
        };
        var rt = new RoomType { Id = 1, Name = "Deluxe", Description = "Deluxe Room" };
        var room = new Room
        {
            Id = 1,
            RoomNumber = "201",
            Name = "Deluxe King",
            RoomTypeId = 1,
            Description = "Test room",
            PricePerNight = price,
            MaxOccupancy = maxOccupancy,
            Status = status,
            IsActive = status == RoomStatus.Active
        };
        ctx.Users.Add(user);
        ctx.RoomTypes.Add(rt);
        ctx.Rooms.Add(room);
        await ctx.SaveChangesAsync();
        return (user, room);
    }

    [Fact]
    public void CalculateNights_ReturnsExpectedDayDifference()
    {
        var checkIn = new DateTime(2026, 12, 15);
        var checkOut = new DateTime(2026, 12, 18);
        Assert.Equal(3, DateHelper.CalculateNights(checkIn, checkOut));
    }

    [Fact]
    public async Task CreateBooking_CalculatesNightsAndTotalAmount_AndSnapshotsPrice()
    {
        await using var ctx = CreateInMemoryContext();
        var (user, room) = await SeedBasicRoomAndUserAsync(ctx, price: 4500m);
        var service = new BookingService(ctx, BuildConfig());
        var today = DateHelper.GetHotelToday("India Standard Time");

        var result = await service.CreateBookingAsync(user.Id, new BookingCreateViewModel
        {
            RoomId = room.Id,
            CheckInDate = today.AddDays(2),
            CheckOutDate = today.AddDays(5),
            NumberOfGuests = 2
        });

        Assert.True(result.Succeeded);
        Assert.NotNull(result.Data);
        Assert.Equal(3, result.Data!.NumberOfNights);
        Assert.Equal(4500m, result.Data.PricePerNight);
        Assert.Equal(13500m, result.Data.TotalAmount);
        Assert.Equal(BookingStatus.Confirmed, result.Data.BookingStatus);

        // Updating room price later must NOT change existing booking amount
        room.PricePerNight = 7000m;
        await ctx.SaveChangesAsync();
        var persisted = await ctx.Bookings.FindAsync(result.Data.Id);
        Assert.Equal(13500m, persisted!.TotalAmount);
        Assert.Equal(4500m, persisted.PricePerNight);
    }

    [Theory]
    [InlineData(2, 2)] // same day
    [InlineData(4, 2)] // checkout before checkin
    public async Task CreateBooking_Fails_OnInvalidDateRange(int checkInOffset, int checkOutOffset)
    {
        await using var ctx = CreateInMemoryContext();
        var (user, room) = await SeedBasicRoomAndUserAsync(ctx);
        var service = new BookingService(ctx, BuildConfig());
        var today = DateHelper.GetHotelToday("India Standard Time");

        var result = await service.CreateBookingAsync(user.Id, new BookingCreateViewModel
        {
            RoomId = room.Id,
            CheckInDate = today.AddDays(checkInOffset),
            CheckOutDate = today.AddDays(checkOutOffset),
            NumberOfGuests = 1
        });

        Assert.False(result.Succeeded);
    }

    [Fact]
    public async Task CreateBooking_Fails_OnPastCheckInDate()
    {
        await using var ctx = CreateInMemoryContext();
        var (user, room) = await SeedBasicRoomAndUserAsync(ctx);
        var service = new BookingService(ctx, BuildConfig());
        var today = DateHelper.GetHotelToday("India Standard Time");

        var result = await service.CreateBookingAsync(user.Id, new BookingCreateViewModel
        {
            RoomId = room.Id,
            CheckInDate = today.AddDays(-1),
            CheckOutDate = today.AddDays(1),
            NumberOfGuests = 1
        });

        Assert.False(result.Succeeded);
        Assert.Contains("past", result.ErrorMessage, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    public async Task CreateBooking_Fails_WhenGuestCountInvalidOrExceedsCapacity(int guests)
    {
        await using var ctx = CreateInMemoryContext();
        var (user, room) = await SeedBasicRoomAndUserAsync(ctx, maxOccupancy: 2);
        var service = new BookingService(ctx, BuildConfig());
        var today = DateHelper.GetHotelToday("India Standard Time");

        var result = await service.CreateBookingAsync(user.Id, new BookingCreateViewModel
        {
            RoomId = room.Id,
            CheckInDate = today.AddDays(1),
            CheckOutDate = today.AddDays(3),
            NumberOfGuests = guests
        });

        Assert.False(result.Succeeded);
    }

    [Fact]
    public async Task CreateBooking_Fails_OnOverlappingConfirmedBooking_AndAllowsSameDayTurnover()
    {
        await using var ctx = CreateInMemoryContext();
        var (user, room) = await SeedBasicRoomAndUserAsync(ctx);
        var service = new BookingService(ctx, BuildConfig());
        var today = DateHelper.GetHotelToday("India Standard Time");

        // Existing: Day 2 -> Day 5
        var first = await service.CreateBookingAsync(user.Id, new BookingCreateViewModel
        {
            RoomId = room.Id,
            CheckInDate = today.AddDays(2),
            CheckOutDate = today.AddDays(5),
            NumberOfGuests = 1
        });
        Assert.True(first.Succeeded);

        // Overlapping: Day 4 -> Day 6 (must fail)
        var overlap = await service.CreateBookingAsync(user.Id, new BookingCreateViewModel
        {
            RoomId = room.Id,
            CheckInDate = today.AddDays(4),
            CheckOutDate = today.AddDays(6),
            NumberOfGuests = 1
        });
        Assert.False(overlap.Succeeded);

        // Same-day turnover: Day 5 -> Day 7 (must succeed)
        var turnover = await service.CreateBookingAsync(user.Id, new BookingCreateViewModel
        {
            RoomId = room.Id,
            CheckInDate = today.AddDays(5),
            CheckOutDate = today.AddDays(7),
            NumberOfGuests = 1
        });
        Assert.True(turnover.Succeeded);
    }

    [Fact]
    public async Task CancelledBooking_DoesNotBlockAvailability()
    {
        await using var ctx = CreateInMemoryContext();
        var (user, room) = await SeedBasicRoomAndUserAsync(ctx);
        var service = new BookingService(ctx, BuildConfig());
        var today = DateHelper.GetHotelToday("India Standard Time");

        var first = await service.CreateBookingAsync(user.Id, new BookingCreateViewModel
        {
            RoomId = room.Id,
            CheckInDate = today.AddDays(3),
            CheckOutDate = today.AddDays(5),
            NumberOfGuests = 1
        });
        Assert.True(first.Succeeded);

        var cancelResult = await service.CancelBookingByGuestAsync(first.Data!.Id, user.Id);
        Assert.True(cancelResult.Succeeded);

        var rebook = await service.CreateBookingAsync(user.Id, new BookingCreateViewModel
        {
            RoomId = room.Id,
            CheckInDate = today.AddDays(3),
            CheckOutDate = today.AddDays(5),
            NumberOfGuests = 1
        });
        Assert.True(rebook.Succeeded);
    }

    [Fact]
    public async Task MaintenanceRoom_CannotBeBooked()
    {
        await using var ctx = CreateInMemoryContext();
        var (user, room) = await SeedBasicRoomAndUserAsync(ctx, status: RoomStatus.Maintenance);
        var service = new BookingService(ctx, BuildConfig());
        var today = DateHelper.GetHotelToday("India Standard Time");

        var result = await service.CreateBookingAsync(user.Id, new BookingCreateViewModel
        {
            RoomId = room.Id,
            CheckInDate = today.AddDays(1),
            CheckOutDate = today.AddDays(2),
            NumberOfGuests = 1
        });

        Assert.False(result.Succeeded);
    }

    [Fact]
    public async Task GuestCancellation_EnforcesOwnershipStatusAndDateRules()
    {
        await using var ctx = CreateInMemoryContext();
        var (user, room) = await SeedBasicRoomAndUserAsync(ctx);
        var service = new BookingService(ctx, BuildConfig());
        var today = DateHelper.GetHotelToday("India Standard Time");

        // Booking starting today cannot be cancelled by guest
        var todayBooking = new Booking
        {
            BookingReference = "BK-TODAY-1",
            UserId = user.Id,
            RoomId = room.Id,
            CheckInDate = today,
            CheckOutDate = today.AddDays(2),
            NumberOfGuests = 1,
            NumberOfNights = 2,
            PricePerNight = 5000m,
            TotalAmount = 10000m,
            BookingStatus = BookingStatus.Confirmed
        };
        ctx.Bookings.Add(todayBooking);
        await ctx.SaveChangesAsync();

        var failSameDay = await service.CancelBookingByGuestAsync(todayBooking.Id, user.Id);
        Assert.False(failSameDay.Succeeded);

        // Another user cannot cancel someone else's booking
        var futureBooking = new Booking
        {
            BookingReference = "BK-FUT-1",
            UserId = user.Id,
            RoomId = room.Id,
            CheckInDate = today.AddDays(4),
            CheckOutDate = today.AddDays(6),
            NumberOfGuests = 1,
            NumberOfNights = 2,
            PricePerNight = 5000m,
            TotalAmount = 10000m,
            BookingStatus = BookingStatus.Confirmed
        };
        ctx.Bookings.Add(futureBooking);
        await ctx.SaveChangesAsync();

        var failOtherUser = await service.CancelBookingByGuestAsync(futureBooking.Id, "other-user");
        Assert.False(failOtherUser.Succeeded);

        var okCancel = await service.CancelBookingByGuestAsync(futureBooking.Id, user.Id);
        Assert.True(okCancel.Succeeded);
    }

    [Fact]
    public async Task AdminStatusTransitions_AllowValidAndRejectInvalid()
    {
        await using var ctx = CreateInMemoryContext();
        var (user, room) = await SeedBasicRoomAndUserAsync(ctx);
        var service = new BookingService(ctx, BuildConfig());
        var today = DateHelper.GetHotelToday("India Standard Time");

        var booking = new Booking
        {
            BookingReference = "BK-TRANS-1",
            UserId = user.Id,
            RoomId = room.Id,
            CheckInDate = today,
            CheckOutDate = today.AddDays(2),
            NumberOfGuests = 1,
            NumberOfNights = 2,
            PricePerNight = 5000m,
            TotalAmount = 10000m,
            BookingStatus = BookingStatus.Confirmed
        };
        ctx.Bookings.Add(booking);
        await ctx.SaveChangesAsync();

        // Cannot jump directly from Confirmed to CheckedOut
        var invalidCheckout = await service.TransitionBookingStatusAsync(booking.Id, BookingStatus.CheckedOut);
        Assert.False(invalidCheckout.Succeeded);

        // Valid: Confirmed -> CheckedIn (today is check-in date)
        var validCheckIn = await service.TransitionBookingStatusAsync(booking.Id, BookingStatus.CheckedIn);
        Assert.True(validCheckIn.Succeeded);

        // Valid: CheckedIn -> CheckedOut
        var validCheckOut = await service.TransitionBookingStatusAsync(booking.Id, BookingStatus.CheckedOut);
        Assert.True(validCheckOut.Succeeded);

        // Invalid: CheckedOut -> Cancelled
        var invalidCancelAfterOut = await service.TransitionBookingStatusAsync(booking.Id, BookingStatus.Cancelled);
        Assert.False(invalidCancelAfterOut.Succeeded);
    }

    [Fact]
    public async Task ConcurrentDoubleBooking_WithRelationalTransaction_AllowsOnlyOneBooking()
    {
        await using var connection = new SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(connection)
            .Options;

        await using (var setupCtx = new ApplicationDbContext(options))
        {
            await setupCtx.Database.EnsureCreatedAsync();
            await SeedBasicRoomAndUserAsync(setupCtx);
        }

        var today = DateHelper.GetHotelToday("India Standard Time");
        var req = new BookingCreateViewModel
        {
            RoomId = 1,
            CheckInDate = today.AddDays(10),
            CheckOutDate = today.AddDays(12),
            NumberOfGuests = 1
        };

        // Simulate two concurrent requests using separate DbContexts against the same relational DB
        async Task<bool> AttemptBookingAsync()
        {
            await using var ctx = new ApplicationDbContext(options);
            var svc = new BookingService(ctx, BuildConfig());
            var res = await svc.CreateBookingAsync("guest-1", req);
            return res.Succeeded;
        }

        var results = await Task.WhenAll(AttemptBookingAsync(), AttemptBookingAsync());
        Assert.Equal(1, results.Count(r => r));
    }
}
