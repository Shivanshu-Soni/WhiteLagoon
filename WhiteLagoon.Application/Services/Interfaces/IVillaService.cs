using WhiteLagoon.Application.Common.DTOs;
using WhiteLagoon.Domain.Entities;

namespace WhiteLagoon.Application.Services.Interfaces;

public interface IVillaService
{
    Task<IReadOnlyList<Villa>> GetAllVillasAsync(CancellationToken cancellationToken = default);
    Task<Villa?> GetVillaByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ServiceResult> CreateVillaAsync(Villa villa, ImageUploadDto? image = null, CancellationToken cancellationToken = default);
    Task<ServiceResult> UpdateVillaAsync(Villa villa, ImageUploadDto? image = null, CancellationToken cancellationToken = default);
    Task<ServiceResult> DeleteVillaAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<VillaAvailabilityDto>> GetVillasAvailabilityByDateAsync(
        int nights,
        DateOnly checkInDate,
        int? guests = null,
        string? searchTerm = null,
        CancellationToken cancellationToken = default);
    Task<int> GetAvailableRoomsAsync(int villaId, int nights, DateOnly checkInDate, CancellationToken cancellationToken = default);
}
