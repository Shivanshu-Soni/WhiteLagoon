namespace WhiteLagoon.Domain.Entities;

/// <summary>
/// Represents a luxury villa property available for booking.
/// </summary>
public class Villa
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public double Price { get; set; }
    public int SqFt { get; set; }
    public int Occupancy { get; set; }
    public string? ImageUrl { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public ICollection<Amenity> Amenities { get; set; } = [];
    public ICollection<VillaNumber> VillaNumbers { get; set; } = [];
    public ICollection<Booking> Bookings { get; set; } = [];
}
