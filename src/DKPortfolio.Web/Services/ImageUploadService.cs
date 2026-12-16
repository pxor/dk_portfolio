using Microsoft.AspNetCore.Components.Forms;

namespace DKPortfolio.Web.Services;

public sealed class ImageUploadException(string message) : Exception(message);

public class ImageUploadService(IWebHostEnvironment env)
{
    private const long MaxFileSizeBytes = 10 * 1024 * 1024; // 10 MB
    private const string UploadsFolder = "uploads";

    /// <summary>
    /// Saves an uploaded image under wwwroot/uploads and returns its relative URL.
    /// The file type is decided by the file's actual bytes, never by its name or
    /// the browser-supplied content type, so a renamed script/HTML/SVG is rejected.
    /// </summary>
    public async Task<string> UploadAsync(IBrowserFile file)
    {
        if (file.Size > MaxFileSizeBytes)
            throw new ImageUploadException("That image is larger than 10 MB.");

        await using var input = file.OpenReadStream(MaxFileSizeBytes);

        var header = new byte[16];
        var read = 0;
        while (read < header.Length)
        {
            var n = await input.ReadAsync(header.AsMemory(read));
            if (n == 0) break;
            read += n;
        }

        var ext = DetectExtension(header.AsSpan(0, read))
            ?? throw new ImageUploadException("Unsupported file. Please upload a JPG, PNG, WebP or AVIF image.");

        var uploadsPath = Path.Combine(env.WebRootPath, UploadsFolder);
        Directory.CreateDirectory(uploadsPath);

        var fileName = $"{Guid.NewGuid():N}{ext}";
        var filePath = Path.Combine(uploadsPath, fileName);

        try
        {
            await using var output = new FileStream(filePath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            await output.WriteAsync(header.AsMemory(0, read));
            await input.CopyToAsync(output);
        }
        catch
        {
            if (File.Exists(filePath)) File.Delete(filePath);
            throw;
        }

        return $"/{UploadsFolder}/{fileName}";
    }

    /// <summary>Deletes a previously uploaded file. External URLs and anything outside uploads/ are ignored.</summary>
    public void DeleteImage(string? imageUrl)
    {
        if (string.IsNullOrEmpty(imageUrl) || !imageUrl.StartsWith($"/{UploadsFolder}/", StringComparison.Ordinal))
            return;

        var root = Path.GetFullPath(Path.Combine(env.WebRootPath, UploadsFolder)) + Path.DirectorySeparatorChar;
        var full = Path.GetFullPath(Path.Combine(env.WebRootPath, imageUrl.TrimStart('/')));
        if (!full.StartsWith(root, StringComparison.Ordinal)) return;

        if (File.Exists(full))
            File.Delete(full);
    }

    private static string? DetectExtension(ReadOnlySpan<byte> b)
    {
        if (b.Length >= 3 && b[0] == 0xFF && b[1] == 0xD8 && b[2] == 0xFF) return ".jpg";
        if (b.Length >= 8 && b[..8].SequenceEqual("\x89PNG\r\n\x1a\n"u8.ToArray())) return ".png";
        if (b.Length >= 12 && b[..4].SequenceEqual("RIFF"u8) && b[8..12].SequenceEqual("WEBP"u8)) return ".webp";
        if (b.Length >= 12 && b[4..8].SequenceEqual("ftyp"u8)
            && (b[8..12].SequenceEqual("avif"u8) || b[8..12].SequenceEqual("avis"u8))) return ".avif";
        return null;
    }
}
