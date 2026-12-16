
using Microsoft.AspNetCore.Hosting;
using TimeZone.Application.Interfaces.Services;

namespace TimeZone.Infrastructure.Services;

public class LocalFileStorageService : IFileStorageService
{
    private readonly IWebHostEnvironment _environment;

    public LocalFileStorageService(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public async Task<string> SaveAsync(
        Stream content,
        string fileName,
        string folder)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();

        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

        if (!allowedExtensions.Contains(extension))
            throw new InvalidOperationException("Unsupported image format.");

        var uploadFolder = Path.Combine(
            _environment.WebRootPath,
            "uploads",
            folder);

        Directory.CreateDirectory(uploadFolder);

        var uniqueFileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadFolder, uniqueFileName);

        await using var fileStream = new FileStream(filePath, FileMode.Create);

        await content.CopyToAsync(fileStream);

        return $"/uploads/{folder}/{uniqueFileName}";
    }

    public Task DeleteAsync(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return Task.CompletedTask;

        var relativePath = url.TrimStart('/')
            .Replace('/', Path.DirectorySeparatorChar);

        var filePath = Path.Combine(
            _environment.WebRootPath,
            relativePath);

        if (File.Exists(filePath))
            File.Delete(filePath);

        return Task.CompletedTask;
    }
}
