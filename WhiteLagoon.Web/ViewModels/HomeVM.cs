using System.ComponentModel.DataAnnotations;
using WhiteLagoon.Application.Common.DTOs;

namespace WhiteLagoon.Web.ViewModels;

public sealed class HomeVM
{
    [Display(Name = "Check-in Date")]
    [DataType(DataType.Date)]
    public DateOnly CheckInDate { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddDays(1));

    [Range(1, 30)]
    public int Nights { get; set; } = 2;

    [Range(1, 20)]
    public int Guests { get; set; } = 2;

    public string? SearchTerm { get; set; }

    public IReadOnlyList<VillaAvailabilityDto> Villas { get; set; } = [];
}
