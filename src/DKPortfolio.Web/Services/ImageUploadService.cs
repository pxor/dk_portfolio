using Microsoft.AspNetCore.Components.Forms;

namespace DKPortfolio.Web.Services;

public class ImageUploadService(IWebHostEnvironment env)
{
    private const long MaxFileSizeBytes = 10 * 1024 * 1024; // 10 MB
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp", ".avif"];

    public async Task<string?> UploadAsync(IBrowserFile file, string subfolder = "uploads")
    {
        var ext = Path.GetExtension(file.Name).ToLowerInvariant();
        if (!AllowedExtensions.Contains(ext))
            return null;

        var uploadsPath = Path.Combine(env.WebRootPath, subfolder);
        Directory.CreateDirectory(uploadsPath);

        var fileName = $"{Guid.NewGuid()}{ext}";
        var filePath = Path.Combine(uploadsPath, fileName);

        await using var readStream = file.OpenReadStream(MaxFileSizeBytes);
        await using var writeStream = File.Create(filePath);
        await readStream.CopyToAsync(writeStream);

        return $"/{subfolder}/{fileName}";
    }

    public void DeleteImage(string? imageUrl)
    {
        if (string.IsNullOrEmpty(imageUrl)) return;

        var relativePath = imageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        var fullPath = Path.Combine(env.WebRootPath, relativePath);
        if (File.Exists(fullPath))
            File.Delete(fullPath);
    }
}
