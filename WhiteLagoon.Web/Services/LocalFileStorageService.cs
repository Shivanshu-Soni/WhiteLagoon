using Microsoft.AspNetCore.Hosting;
using WhiteLagoon.Application.Common.Interfaces;

namespace WhiteLagoon.Web.Services;

public sealed class LocalFileStorageService(IWebHostEnvironment webHostEnvironment) : IFileStorageService
{
    public async Task<string> SaveImageAsync(
        Stream fileStream,
        string fileName,
        string folderName,
        CancellationToken cancellationToken = default)
    {
        var safeFileName = $"{Guid.NewGuid():N}{Path.GetExtension(fileName)}";
        var normalizedFolder = folderName.Trim('/', '\\').Replace('/', Path.DirectorySeparatorChar);
        var uploadRoot = Path.Combine(webHostEnvironment.WebRootPath, normalizedFolder);

        Directory.CreateDirectory(uploadRoot);
        var fullPath = Path.Combine(uploadRoot, safeFileName);

        await using var output = new FileStream(fullPath, FileMode.Create);
        await fileStream.CopyToAsync(output, cancellationToken);

        return $"/{folderName.Trim('/')}/{safeFileName}";
    }

    public void DeleteImage(string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl) || !imageUrl.StartsWith('/'))
        {
            return;
        }

        var relativePath = imageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        var fullPath = Path.Combine(webHostEnvironment.WebRootPath, relativePath);
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }
    }
}
