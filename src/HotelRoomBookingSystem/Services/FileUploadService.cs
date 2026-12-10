using HotelRoomBookingSystem.Constants;
using HotelRoomBookingSystem.Services.Interfaces;

namespace HotelRoomBookingSystem.Services;

public class FileUploadService : IFileUploadService
{
    private readonly IWebHostEnvironment _environment;
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp"
    };

    public FileUploadService(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public async Task<ServiceResult<string>> UploadRoomImageAsync(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return ServiceResult<string>.Fail("Please select a valid image file.");
        }

        if (file.Length > AppConstants.MaxImageSizeBytes)
        {
            return ServiceResult<string>.Fail("Image file size cannot exceed 5 MB.");
        }

        var extension = Path.GetExtension(file.FileName);
        if (string.IsNullOrWhiteSpace(extension) || !AllowedExtensions.Contains(extension))
        {
            return ServiceResult<string>.Fail("Only JPG, PNG, and WebP image formats are supported.");
        }

        // Validate file magic bytes to prevent spoofed extensions
        await using var stream = file.OpenReadStream();
        if (!IsValidImageSignature(stream, extension))
        {
            return ServiceResult<string>.Fail("The uploaded file content does not match a valid JPG, PNG, or WebP image.");
        }

        stream.Position = 0;

        var uploadsFolder = Path.Combine(_environment.WebRootPath, "images", "rooms");
        Directory.CreateDirectory(uploadsFolder);

        var safeFileName = $"room-{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        var fullPath = Path.GetFullPath(Path.Combine(uploadsFolder, safeFileName));

        // Guard against path traversal
        if (!fullPath.StartsWith(Path.GetFullPath(uploadsFolder), StringComparison.OrdinalIgnoreCase))
        {
            return ServiceResult<string>.Fail("Invalid file path.");
        }

        await using var output = new FileStream(fullPath, FileMode.CreateNew);
        await stream.CopyToAsync(output);

        return ServiceResult<string>.Ok($"/images/rooms/{safeFileName}");
    }

    private static bool IsValidImageSignature(Stream stream, string extension)
    {
        Span<byte> header = stackalloc byte[12];
        int bytesRead = stream.Read(header);
        if (bytesRead < 4) return false;

        return extension.ToLowerInvariant() switch
        {
            ".jpg" or ".jpeg" => header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF,
            ".png" => bytesRead >= 8 && header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47,
            ".webp" => bytesRead >= 12 && header[0] == 0x52 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x46 &&
                       header[8] == 0x57 && header[9] == 0x45 && header[10] == 0x42 && header[11] == 0x50,
            _ => false
        };
    }
}
