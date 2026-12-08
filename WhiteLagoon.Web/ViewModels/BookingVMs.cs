using System.ComponentModel.DataAnnotations;
using WhiteLagoon.Domain.Entities;

namespace WhiteLagoon.Web.ViewModels;

public sealed class FinalizeBookingVM
{
    public int VillaId { get; set; }
    public Villa? Villa { get; set; }

    [DataType(DataType.Date)]
    public DateOnly CheckInDate { get; set; }

    [DataType(DataType.Date)]
    public DateOnly CheckOutDate { get; set; }

    [Range(1, 30)]
    public int Nights { get; set; }

    public double TotalCost { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Phone]
    [MaxLength(30)]
    public string? Phone { get; set; }
}

public sealed class BookingDetailsVM
{
    public required Booking Booking { get; set; }
    public IReadOnlyList<int> AvailableVillaNumbers { get; set; } = [];
    public int SelectedVillaNumber { get; set; }
}
