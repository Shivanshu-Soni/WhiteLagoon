namespace WhiteLagoon.Application.Common.Interfaces;

/// <summary>
/// Abstracts image storage operations away from web host specifics.
/// </summary>
public interface IFileStorageService
{
    Task<string> SaveImageAsync(Stream fileStream, string fileName, string folderName, CancellationToken cancellationToken = default);
    void DeleteImage(string? imageUrl);
}
