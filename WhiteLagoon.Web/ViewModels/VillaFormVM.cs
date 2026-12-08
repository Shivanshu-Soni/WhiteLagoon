using System.ComponentModel.DataAnnotations;

namespace WhiteLagoon.Web.ViewModels;

public sealed class VillaFormVM
{
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Display(Name = "Price per Night")]
    [Range(100, 50000)]
    public double Price { get; set; }

    [Range(100, 100000)]
    public int SqFt { get; set; }

    [Range(1, 20)]
    public int Occupancy { get; set; }

    [Display(Name = "Image URL")]
    public string? ImageUrl { get; set; }

    [Display(Name = "Upload Image")]
    public IFormFile? Image { get; set; }
}
