using WhiteLagoon.Application.Common.DTOs;
using WhiteLagoon.Domain.Entities;

namespace WhiteLagoon.Application.Services.Interfaces;

public interface IVillaNumberService
{
    Task<IReadOnlyList<VillaNumber>> GetAllVillaNumbersAsync(CancellationToken cancellationToken = default);
    Task<VillaNumber?> GetVillaNumberByIdAsync(int villaNumberId, CancellationToken cancellationToken = default);
    Task<ServiceResult> CreateVillaNumberAsync(VillaNumber villaNumber, CancellationToken cancellationToken = default);
    Task<ServiceResult> UpdateVillaNumberAsync(VillaNumber villaNumber, CancellationToken cancellationToken = default);
    Task<ServiceResult> DeleteVillaNumberAsync(int villaNumberId, CancellationToken cancellationToken = default);
}

public interface IAmenityService
{
    Task<IReadOnlyList<Amenity>> GetAllAmenitiesAsync(CancellationToken cancellationToken = default);
    Task<Amenity?> GetAmenityByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ServiceResult> CreateAmenityAsync(Amenity amenity, CancellationToken cancellationToken = default);
    Task<ServiceResult> UpdateAmenityAsync(Amenity amenity, CancellationToken cancellationToken = default);
    Task<ServiceResult> DeleteAmenityAsync(int id, CancellationToken cancellationToken = default);
}
