namespace WhiteLagoon.Application.Common.Interfaces;

/// <summary>
/// Coordinates repository persistence within a single database transaction.
/// </summary>
public interface IUnitOfWork
{
    IVillaRepository Villa { get; }
    IVillaNumberRepository VillaNumber { get; }
    IAmenityRepository Amenity { get; }
    IBookingRepository Booking { get; }

    Task SaveAsync(CancellationToken cancellationToken = default);
}
