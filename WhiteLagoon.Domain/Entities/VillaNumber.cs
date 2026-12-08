namespace WhiteLagoon.Domain.Entities;

/// <summary>
/// Represents an individual numbered unit belonging to a villa.
/// </summary>
public class VillaNumber
{
    public int Villa_Number { get; set; }
    public int VillaId { get; set; }
    public Villa? Villa { get; set; }
    public string? SpecialDetails { get; set; }
}
