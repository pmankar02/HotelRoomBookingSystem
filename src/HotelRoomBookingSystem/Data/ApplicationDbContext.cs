using HotelRoomBookingSystem.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HotelRoomBookingSystem.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<RoomType> RoomTypes => Set<RoomType>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Booking> Bookings => Set<Booking>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(u => u.FullName).IsRequired().HasMaxLength(100);
            entity.Property(u => u.PhoneNumber).HasMaxLength(20);
        });

        builder.Entity<RoomType>(entity =>
        {
            entity.HasKey(rt => rt.Id);
            entity.Property(rt => rt.Name).IsRequired().HasMaxLength(50);
            entity.Property(rt => rt.Description).HasMaxLength(500);
            entity.HasIndex(rt => rt.Name).IsUnique();
        });

        builder.Entity<Room>(entity =>
        {
            entity.HasKey(r => r.Id);
            entity.Property(r => r.RoomNumber).IsRequired().HasMaxLength(20);
            entity.Property(r => r.Name).IsRequired().HasMaxLength(120);
            entity.Property(r => r.Description).IsRequired().HasMaxLength(1000);
            entity.Property(r => r.PricePerNight).HasPrecision(18, 2);
            entity.Property(r => r.ImageUrl).HasMaxLength(300);
            entity.Property(r => r.Amenities).HasMaxLength(500);

            entity.HasIndex(r => r.RoomNumber).IsUnique();
            entity.HasIndex(r => new { r.Status, r.IsActive });

            entity.HasOne(r => r.RoomType)
                .WithMany(rt => rt.Rooms)
                .HasForeignKey(r => r.RoomTypeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Booking>(entity =>
        {
            entity.HasKey(b => b.Id);
            entity.Property(b => b.BookingReference).IsRequired().HasMaxLength(30);
            entity.Property(b => b.PricePerNight).HasPrecision(18, 2);
            entity.Property(b => b.TotalAmount).HasPrecision(18, 2);
            entity.Property(b => b.SpecialRequests).HasMaxLength(500);
            entity.Property(b => b.CheckInDate).HasColumnType("date");
            entity.Property(b => b.CheckOutDate).HasColumnType("date");

            entity.HasIndex(b => b.BookingReference).IsUnique();
            entity.HasIndex(b => new { b.RoomId, b.CheckInDate, b.CheckOutDate, b.BookingStatus });
            entity.HasIndex(b => new { b.UserId, b.CreatedAt });

            entity.HasOne(b => b.User)
                .WithMany(u => u.Bookings)
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(b => b.Room)
                .WithMany(r => r.Bookings)
                .HasForeignKey(b => b.RoomId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
