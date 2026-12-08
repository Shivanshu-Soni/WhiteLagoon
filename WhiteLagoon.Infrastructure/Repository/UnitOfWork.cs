using WhiteLagoon.Application.Common.Interfaces;
using WhiteLagoon.Infrastructure.Data;

namespace WhiteLagoon.Infrastructure.Repository;

public sealed class UnitOfWork(ApplicationDbContext dbContext) : IUnitOfWork
{
    public IVillaRepository Villa { get; } = new VillaRepository(dbContext);
    public IVillaNumberRepository VillaNumber { get; } = new VillaNumberRepository(dbContext);
    public IAmenityRepository Amenity { get; } = new AmenityRepository(dbContext);
    public IBookingRepository Booking { get; } = new BookingRepository(dbContext);

    public Task SaveAsync(CancellationToken cancellationToken = default)
        => dbContext.SaveChangesAsync(cancellationToken);
}
