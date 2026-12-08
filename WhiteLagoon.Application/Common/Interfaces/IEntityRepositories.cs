using WhiteLagoon.Domain.Entities;

namespace WhiteLagoon.Application.Common.Interfaces;

public interface IVillaRepository : IRepository<Villa>
{
    void Update(Villa villa);
}

public interface IVillaNumberRepository : IRepository<VillaNumber>
{
    void Update(VillaNumber villaNumber);
}

public interface IAmenityRepository : IRepository<Amenity>
{
    void Update(Amenity amenity);
}

public interface IBookingRepository : IRepository<Booking>
{
    void Update(Booking booking);
}
