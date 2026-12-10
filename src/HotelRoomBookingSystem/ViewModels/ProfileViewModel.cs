using System.ComponentModel.DataAnnotations;

namespace HotelRoomBookingSystem.ViewModels;

public class ProfileViewModel
{
    [Required(ErrorMessage = "Full name is required.")]
    [MaxLength(100)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Display(Name = "Email Address")]
    public string Email { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Please enter a valid phone number.")]
    [MaxLength(20)]
    [Display(Name = "Phone Number")]
    public string? PhoneNumber { get; set; }

    public DateTime CreatedAt { get; set; }
}
