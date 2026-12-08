using WhiteLagoon.Application.Common.DTOs;
using WhiteLagoon.Application.Common.Interfaces;
using WhiteLagoon.Application.Services.Interfaces;
using WhiteLagoon.Domain.Entities;

namespace WhiteLagoon.Application.Services.Implementations;

public sealed class VillaNumberService(IUnitOfWork unitOfWork) : IVillaNumberService
{
    public Task<IReadOnlyList<VillaNumber>> GetAllVillaNumbersAsync(CancellationToken cancellationToken = default)
        => unitOfWork.VillaNumber.GetAllAsync(includeProperties: "Villa", cancellationToken: cancellationToken);

    public Task<VillaNumber?> GetVillaNumberByIdAsync(int villaNumberId, CancellationToken cancellationToken = default)
        => unitOfWork.VillaNumber.GetAsync(vn => vn.Villa_Number == villaNumberId, includeProperties: "Villa", cancellationToken: cancellationToken);

    public async Task<ServiceResult> CreateVillaNumberAsync(VillaNumber villaNumber, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(villaNumber);

        var exists = await unitOfWork.VillaNumber.AnyAsync(
            vn => vn.Villa_Number == villaNumber.Villa_Number,
            cancellationToken);
        if (exists)
        {
            return ServiceResult.Fail($"Villa number {villaNumber.Villa_Number} already exists.");
        }

        await unitOfWork.VillaNumber.AddAsync(villaNumber, cancellationToken);
        await unitOfWork.SaveAsync(cancellationToken);
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> UpdateVillaNumberAsync(VillaNumber villaNumber, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(villaNumber);

        var exists = await unitOfWork.VillaNumber.AnyAsync(
            vn => vn.Villa_Number == villaNumber.Villa_Number,
            cancellationToken);
        if (!exists)
        {
            return ServiceResult.Fail("Villa number was not found.");
        }

        unitOfWork.VillaNumber.Update(villaNumber);
        await unitOfWork.SaveAsync(cancellationToken);
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> DeleteVillaNumberAsync(int villaNumberId, CancellationToken cancellationToken = default)
    {
        var entity = await unitOfWork.VillaNumber.GetAsync(
            vn => vn.Villa_Number == villaNumberId,
            tracked: true,
            cancellationToken: cancellationToken);
        if (entity is null)
        {
            return ServiceResult.Fail("Villa number was not found.");
        }

        unitOfWork.VillaNumber.Remove(entity);
        await unitOfWork.SaveAsync(cancellationToken);
        return ServiceResult.Ok();
    }
}

public sealed class AmenityService(IUnitOfWork unitOfWork) : IAmenityService
{
    public Task<IReadOnlyList<Amenity>> GetAllAmenitiesAsync(CancellationToken cancellationToken = default)
        => unitOfWork.Amenity.GetAllAsync(includeProperties: "Villa", cancellationToken: cancellationToken);

    public Task<Amenity?> GetAmenityByIdAsync(int id, CancellationToken cancellationToken = default)
        => unitOfWork.Amenity.GetAsync(a => a.Id == id, includeProperties: "Villa", cancellationToken: cancellationToken);

    public async Task<ServiceResult> CreateAmenityAsync(Amenity amenity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(amenity);

        await unitOfWork.Amenity.AddAsync(amenity, cancellationToken);
        await unitOfWork.SaveAsync(cancellationToken);
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> UpdateAmenityAsync(Amenity amenity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(amenity);

        var exists = await unitOfWork.Amenity.AnyAsync(a => a.Id == amenity.Id, cancellationToken);
        if (!exists)
        {
            return ServiceResult.Fail("Amenity was not found.");
        }

        unitOfWork.Amenity.Update(amenity);
        await unitOfWork.SaveAsync(cancellationToken);
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> DeleteAmenityAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await unitOfWork.Amenity.GetAsync(
            a => a.Id == id,
            tracked: true,
            cancellationToken: cancellationToken);
        if (entity is null)
        {
            return ServiceResult.Fail("Amenity was not found.");
        }

        unitOfWork.Amenity.Remove(entity);
        await unitOfWork.SaveAsync(cancellationToken);
        return ServiceResult.Ok();
    }
}
