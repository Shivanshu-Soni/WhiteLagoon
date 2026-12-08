using WhiteLagoon.Application.Common.Interfaces;
using WhiteLagoon.Domain.Entities;
using WhiteLagoon.Infrastructure.Data;

namespace WhiteLagoon.Infrastructure.Repository;

public sealed class VillaRepository(ApplicationDbContext dbContext)
    : Repository<Villa>(dbContext), IVillaRepository
{
    public void Update(Villa villa) => DbContext.Villas.Update(villa);
}

public sealed class VillaNumberRepository(ApplicationDbContext dbContext)
    : Repository<VillaNumber>(dbContext), IVillaNumberRepository
{
    public void Update(VillaNumber villaNumber) => DbContext.VillaNumbers.Update(villaNumber);
}

public sealed class AmenityRepository(ApplicationDbContext dbContext)
    : Repository<Amenity>(dbContext), IAmenityRepository
{
    public void Update(Amenity amenity) => DbContext.Amenities.Update(amenity);
}

public sealed class BookingRepository(ApplicationDbContext dbContext)
    : Repository<Booking>(dbContext), IBookingRepository
{
    public void Update(Booking booking) => DbContext.Bookings.Update(booking);
}
