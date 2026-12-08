namespace WhiteLagoon.Domain.Entities;

/// <summary>
/// Represents an amenity provided by a villa.
/// </summary>
public class Amenity
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public int VillaId { get; set; }
    public Villa? Villa { get; set; }
}
