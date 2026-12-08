using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WhiteLagoon.Web.ViewModels;

public sealed class VillaNumberVM
{
    [Display(Name = "Villa Number")]
    [Range(1, 99999)]
    public int Villa_Number { get; set; }

    [Display(Name = "Villa")]
    [Required]
    public int VillaId { get; set; }

    [Display(Name = "Special Details")]
    [MaxLength(500)]
    public string? SpecialDetails { get; set; }

    [ValidateNever]
    public IEnumerable<SelectListItem> VillaList { get; set; } = [];
}

public sealed class AmenityVM
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    [Display(Name = "Villa")]
    [Required]
    public int VillaId { get; set; }

    [ValidateNever]
    public IEnumerable<SelectListItem> VillaList { get; set; } = [];
}
