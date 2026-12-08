using WhiteLagoon.Application.Common.DTOs;
using WhiteLagoon.Application.Common.Helpers;
using WhiteLagoon.Application.Common.Interfaces;
using WhiteLagoon.Application.Services.Interfaces;
using WhiteLagoon.Domain.Entities;

namespace WhiteLagoon.Application.Services.Implementations;

public sealed class VillaService(
    IUnitOfWork unitOfWork,
    IFileStorageService fileStorageService) : IVillaService
{
    private const string VillaImageFolder = "images/villas";
    private const string PlaceholderImageUrl = "https://placehold.co/600x400";

    public Task<IReadOnlyList<Villa>> GetAllVillasAsync(CancellationToken cancellationToken = default)
        => unitOfWork.Villa.GetAllAsync(includeProperties: "Amenities,VillaNumbers", cancellationToken: cancellationToken);

    public Task<Villa?> GetVillaByIdAsync(int id, CancellationToken cancellationToken = default)
        => unitOfWork.Villa.GetAsync(v => v.Id == id, includeProperties: "Amenities,VillaNumbers", cancellationToken: cancellationToken);

    public async Task<ServiceResult> CreateVillaAsync(
        Villa villa,
        ImageUploadDto? image = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(villa);

        if (image is not null)
        {
            villa.ImageUrl = await fileStorageService.SaveImageAsync(
                image.Content,
                image.FileName,
                VillaImageFolder,
                cancellationToken);
        }
        else if (string.IsNullOrWhiteSpace(villa.ImageUrl))
        {
            villa.ImageUrl = PlaceholderImageUrl;
        }

        villa.CreatedAt = DateTime.UtcNow;
        villa.UpdatedAt = DateTime.UtcNow;

        await unitOfWork.Villa.AddAsync(villa, cancellationToken);
        await unitOfWork.SaveAsync(cancellationToken);
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> UpdateVillaAsync(
        Villa villa,
        ImageUploadDto? image = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(villa);

        var existing = await unitOfWork.Villa.GetAsync(v => v.Id == villa.Id, cancellationToken: cancellationToken);
        if (existing is null)
        {
            return ServiceResult.Fail("Villa was not found.");
        }

        if (image is not null)
        {
            fileStorageService.DeleteImage(existing.ImageUrl);
            villa.ImageUrl = await fileStorageService.SaveImageAsync(
                image.Content,
                image.FileName,
                VillaImageFolder,
                cancellationToken);
        }
        else if (string.IsNullOrWhiteSpace(villa.ImageUrl))
        {
            villa.ImageUrl = existing.ImageUrl;
        }

        villa.CreatedAt = existing.CreatedAt;
        villa.UpdatedAt = DateTime.UtcNow;

        unitOfWork.Villa.Update(villa);
        await unitOfWork.SaveAsync(cancellationToken);
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> DeleteVillaAsync(int id, CancellationToken cancellationToken = default)
    {
        var villa = await unitOfWork.Villa.GetAsync(v => v.Id == id, tracked: true, cancellationToken: cancellationToken);
        if (villa is null)
        {
            return ServiceResult.Fail("Villa was not found.");
        }

        fileStorageService.DeleteImage(villa.ImageUrl);
        unitOfWork.Villa.Remove(villa);
        await unitOfWork.SaveAsync(cancellationToken);
        return ServiceResult.Ok();
    }

    public async Task<IReadOnlyList<VillaAvailabilityDto>> GetVillasAvailabilityByDateAsync(
        int nights,
        DateOnly checkInDate,
        int? guests = null,
        string? searchTerm = null,
        CancellationToken cancellationToken = default)
    {
        var villas = await unitOfWork.Villa.GetAllAsync(includeProperties: "Amenities", cancellationToken: cancellationToken);
        var villaNumbers = await unitOfWork.VillaNumber.GetAllAsync(cancellationToken: cancellationToken);
        var bookings = await unitOfWork.Booking.GetAllAsync(
            AvailabilityCalculator.ActiveBookingsFilter,
            cancellationToken: cancellationToken);

        var filteredVillas = villas.AsEnumerable();
        if (guests is > 0)
        {
            filteredVillas = filteredVillas.Where(v => v.Occupancy >= guests.Value);
        }

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            filteredVillas = filteredVillas.Where(v =>
                v.Name.Contains(term, StringComparison.OrdinalIgnoreCase)
                || (v.Description?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false));
        }

        return filteredVillas
            .Select(villa =>
            {
                var available = AvailabilityCalculator.GetAvailableRoomsCount(
                    villa.Id,
                    villaNumbers,
                    checkInDate,
                    nights,
                    bookings);
                return new VillaAvailabilityDto(villa, available, available > 0);
            })
            .ToList();
    }

    public async Task<int> GetAvailableRoomsAsync(
        int villaId,
        int nights,
        DateOnly checkInDate,
        CancellationToken cancellationToken = default)
    {
        var villaNumbers = await unitOfWork.VillaNumber.GetAllAsync(
            vn => vn.VillaId == villaId,
            cancellationToken: cancellationToken);
        var bookings = await unitOfWork.Booking.GetAllAsync(
            AvailabilityCalculator.ActiveVillaBookingsFilter(villaId),
            cancellationToken: cancellationToken);

        return AvailabilityCalculator.GetAvailableRoomsCount(
            villaId,
            villaNumbers,
            checkInDate,
            nights,
            bookings);
    }
}
