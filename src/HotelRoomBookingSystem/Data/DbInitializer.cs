using HotelRoomBookingSystem.Constants;
using HotelRoomBookingSystem.Enums;
using HotelRoomBookingSystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HotelRoomBookingSystem.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<ApplicationDbContext>>();

        await context.Database.MigrateAsync();

        // 1. Seed Roles (Idempotent)
        string[] roles = { RoleConstants.Admin, RoleConstants.Guest };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        // 2. Seed Development Admin Account from User Secrets / Environment Variables
        var adminEmail = configuration["AdminSeed:Email"];
        var adminPassword = configuration["AdminSeed:Password"];
        var adminName = configuration["AdminSeed:FullName"] ?? "Hotel Administrator";

        if (!string.IsNullOrWhiteSpace(adminEmail) && !string.IsNullOrWhiteSpace(adminPassword))
        {
            var existingAdmin = await userManager.FindByEmailAsync(adminEmail);
            if (existingAdmin == null)
            {
                var adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = adminName,
                    EmailConfirmed = true,
                    CreatedAt = DateTime.UtcNow
                };

                var result = await userManager.CreateAsync(adminUser, adminPassword);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, RoleConstants.Admin);
                }
                else
                {
                    logger.LogWarning("Failed to seed admin user: {Errors}",
                        string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }
            else if (!await userManager.IsInRoleAsync(existingAdmin, RoleConstants.Admin))
            {
                await userManager.AddToRoleAsync(existingAdmin, RoleConstants.Admin);
            }
        }
        else
        {
            logger.LogInformation("AdminSeed credentials not configured. Set AdminSeed:Email and AdminSeed:Password via User Secrets or environment variables to seed the admin account.");
        }

        // 3. Seed Room Types (Idempotent)
        if (!await context.RoomTypes.AnyAsync())
        {
            var roomTypes = new List<RoomType>
            {
                new() { Name = "Standard", Description = "Thoughtfully appointed rooms ideal for solo travelers and couples seeking comfort and value." },
                new() { Name = "Deluxe", Description = "Spacious rooms featuring upgraded furnishings, city or garden views, and premium bath amenities." },
                new() { Name = "Executive", Description = "Business-ready accommodations with dedicated workspace, lounge access, and panoramic views." },
                new() { Name = "Suite", Description = "Expansive luxury suites with separate living areas, curated decor, and bespoke hospitality." }
            };
            await context.RoomTypes.AddRangeAsync(roomTypes);
            await context.SaveChangesAsync();
        }

        // 4. Seed 12 Sample Hotel Rooms (Idempotent)
        if (!await context.Rooms.AnyAsync())
        {
            var typeMap = await context.RoomTypes.ToDictionaryAsync(rt => rt.Name, rt => rt.Id);
            var now = DateTime.UtcNow;

            var rooms = new List<Room>
            {
                new()
                {
                    RoomNumber = "101", Name = "Classic Courtyard Standard", RoomTypeId = typeMap["Standard"],
                    Description = "A serene queen-bedded room overlooking the landscaped courtyard with warm lighting and crisp cotton linens.",
                    PricePerNight = 3500m, MaxOccupancy = 2, ImageUrl = "/images/rooms/standard-room.svg",
                    Amenities = "Free Wi-Fi, Air Conditioning, 43-inch Smart TV, Tea/Coffee Maker, Rain Shower, Work Desk",
                    Status = RoomStatus.Active, IsActive = true, CreatedAt = now, UpdatedAt = now
                },
                new()
                {
                    RoomNumber = "102", Name = "Cozy Twin Standard", RoomTypeId = typeMap["Standard"],
                    Description = "Comfortable twin-bedded accommodation tailored for friends or colleagues traveling together.",
                    PricePerNight = 3800m, MaxOccupancy = 2, ImageUrl = "/images/rooms/standard-room.svg",
                    Amenities = "Free Wi-Fi, Air Conditioning, Twin Beds, 43-inch Smart TV, In-Room Safe, Daily Housekeeping",
                    Status = RoomStatus.Active, IsActive = true, CreatedAt = now, UpdatedAt = now
                },
                new()
                {
                    RoomNumber = "103", Name = "Garden Breeze Standard", RoomTypeId = typeMap["Standard"],
                    Description = "Ground-floor retreat with direct access to the tranquil herb garden terrace and natural daylight.",
                    PricePerNight = 4200m, MaxOccupancy = 2, ImageUrl = "/images/rooms/standard-room.svg",
                    Amenities = "Free Wi-Fi, Air Conditioning, Patio Access, Smart TV, Espresso Machine, Hair Dryer",
                    Status = RoomStatus.Active, IsActive = true, CreatedAt = now, UpdatedAt = now
                },
                new()
                {
                    RoomNumber = "201", Name = "Aurelia Deluxe King", RoomTypeId = typeMap["Deluxe"],
                    Description = "Elegantly styled king room with plush seating alcove, marble bathroom, and skyline views.",
                    PricePerNight = 5500m, MaxOccupancy = 3, ImageUrl = "/images/rooms/deluxe-room.svg",
                    Amenities = "Free Wi-Fi, King Bed, Balcony, Mini Bar, 50-inch Smart TV, Bathtub & Rain Shower, Breakfast Included",
                    Status = RoomStatus.Active, IsActive = true, CreatedAt = now, UpdatedAt = now
                },
                new()
                {
                    RoomNumber = "202", Name = "Horizon Deluxe Twin", RoomTypeId = typeMap["Deluxe"],
                    Description = "Generous deluxe room with two plush queen beds, ideal for small families or extended stays.",
                    PricePerNight = 6000m, MaxOccupancy = 4, ImageUrl = "/images/rooms/deluxe-room.svg",
                    Amenities = "Free Wi-Fi, Two Queen Beds, City View, Mini Fridge, Smart TV, Sofa Lounge, Room Service",
                    Status = RoomStatus.Active, IsActive = true, CreatedAt = now, UpdatedAt = now
                },
                new()
                {
                    RoomNumber = "203", Name = "Heritage Deluxe Veranda", RoomTypeId = typeMap["Deluxe"],
                    Description = "Warm teak accents and a private furnished veranda overlooking the pool deck.",
                    PricePerNight = 6400m, MaxOccupancy = 3, ImageUrl = "/images/rooms/deluxe-room.svg",
                    Amenities = "Free Wi-Fi, Private Veranda, King Bed, Pool View, Mini Bar, Bathrobes & Slippers, Breakfast Included",
                    Status = RoomStatus.Active, IsActive = true, CreatedAt = now, UpdatedAt = now
                },
                new()
                {
                    RoomNumber = "301", Name = "Executive Club King", RoomTypeId = typeMap["Executive"],
                    Description = "Designed for discerning business travelers with ergonomic workstation and evening club lounge privileges.",
                    PricePerNight = 8200m, MaxOccupancy = 2, ImageUrl = "/images/rooms/executive-room.svg",
                    Amenities = "High-Speed Wi-Fi, Executive Lounge Access, Ergonomic Desk, Nespresso Machine, Ironing Press, Airport Transfer Discount",
                    Status = RoomStatus.Active, IsActive = true, CreatedAt = now, UpdatedAt = now
                },
                new()
                {
                    RoomNumber = "302", Name = "Skyline Executive Corner", RoomTypeId = typeMap["Executive"],
                    Description = "Dual-aspect corner room flooded with natural light and sweeping panoramic city vistas.",
                    PricePerNight = 8900m, MaxOccupancy = 3, ImageUrl = "/images/rooms/executive-room.svg",
                    Amenities = "High-Speed Wi-Fi, Panoramic Windows, Lounge Access, 55-inch OLED TV, Soaking Tub, Late Checkout Priority",
                    Status = RoomStatus.Active, IsActive = true, CreatedAt = now, UpdatedAt = now
                },
                new()
                {
                    RoomNumber = "303", Name = "Diplomat Executive Room", RoomTypeId = typeMap["Executive"],
                    Description = "Quiet upper-floor sanctuary featuring soundproof glazing, private dining nook, and premium linens.",
                    PricePerNight = 9500m, MaxOccupancy = 3, ImageUrl = "/images/rooms/executive-room.svg",
                    Amenities = "High-Speed Wi-Fi, Soundproofing, Lounge Access, Private Dining Nook, Smart Controls, Complimentary Pressing",
                    Status = RoomStatus.Active, IsActive = true, CreatedAt = now, UpdatedAt = now
                },
                new()
                {
                    RoomNumber = "401", Name = "Aurelia Junior Suite", RoomTypeId = typeMap["Suite"],
                    Description = "Open-plan luxury suite with sunken living area, bespoke artwork, and spa-inspired bathroom.",
                    PricePerNight = 12500m, MaxOccupancy = 4, ImageUrl = "/images/rooms/suite-room.svg",
                    Amenities = "Free Wi-Fi, Separate Living Area, King Bed, Jacuzzi Tub, Butler Service, Complimentary Breakfast & High Tea",
                    Status = RoomStatus.Active, IsActive = true, CreatedAt = now, UpdatedAt = now
                },
                new()
                {
                    RoomNumber = "402", Name = "Royal Family Suite", RoomTypeId = typeMap["Suite"],
                    Description = "Two-zone family suite offering privacy for parents and a cozy lounge for children.",
                    PricePerNight = 15000m, MaxOccupancy = 5, ImageUrl = "/images/rooms/suite-room.svg",
                    Amenities = "Free Wi-Fi, Two Sleeping Zones, Dining Table, Dual Smart TVs, Mini Kitchenette, Priority Concierge",
                    Status = RoomStatus.Active, IsActive = true, CreatedAt = now, UpdatedAt = now
                },
                new()
                {
                    RoomNumber = "501", Name = "Presidential Penthouse Suite", RoomTypeId = typeMap["Suite"],
                    Description = "Our flagship top-floor residence with private terrace, formal dining room, and dedicated concierge.",
                    PricePerNight = 22000m, MaxOccupancy = 6, ImageUrl = "/images/rooms/suite-room.svg",
                    Amenities = "Private Terrace, Formal Dining, Master King Bedroom, Spa Bath, 24/7 Butler, Complimentary Chauffeur Transfer",
                    Status = RoomStatus.Active, IsActive = true, CreatedAt = now, UpdatedAt = now
                }
            };

            await context.Rooms.AddRangeAsync(rooms);
            await context.SaveChangesAsync();
        }
    }
}
