using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WhiteLagoon.Application.Common.DTOs;
using WhiteLagoon.Application.Services.Interfaces;
using WhiteLagoon.Domain.Constants;
using WhiteLagoon.Domain.Entities;
using WhiteLagoon.Web.ViewModels;

namespace WhiteLagoon.Web.Controllers;

[Authorize(Roles = AppRoles.Admin)]
public sealed class VillaController(IVillaService villaService) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var villas = await villaService.GetAllVillasAsync(cancellationToken);
        return View(villas);
    }

    public IActionResult Create() => View(new VillaFormVM());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(VillaFormVM model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var villa = new Villa
        {
            Name = model.Name,
            Description = model.Description,
            Price = model.Price,
            SqFt = model.SqFt,
            Occupancy = model.Occupancy,
            ImageUrl = model.ImageUrl
        };

        var result = await ExecuteWithImageAsync(
            model.Image,
            image => villaService.CreateVillaAsync(villa, image, cancellationToken));

        if (!result.Success)
        {
            TempData["error"] = result.ErrorMessage ?? "Could not create villa.";
            return View(model);
        }

        TempData["success"] = "Villa created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Update(int id, CancellationToken cancellationToken)
    {
        var villa = await villaService.GetVillaByIdAsync(id, cancellationToken);
        if (villa is null)
        {
            return NotFound();
        }

        return View(MapToForm(villa));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(VillaFormVM model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var villa = new Villa
        {
            Id = model.Id,
            Name = model.Name,
            Description = model.Description,
            Price = model.Price,
            SqFt = model.SqFt,
            Occupancy = model.Occupancy,
            ImageUrl = model.ImageUrl
        };

        var result = await ExecuteWithImageAsync(
            model.Image,
            image => villaService.UpdateVillaAsync(villa, image, cancellationToken));

        if (!result.Success)
        {
            TempData["error"] = result.ErrorMessage ?? "Could not update villa.";
            return View(model);
        }

        TempData["success"] = "Villa updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var villa = await villaService.GetVillaByIdAsync(id, cancellationToken);
        if (villa is null)
        {
            return NotFound();
        }

        return View(MapToForm(villa));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(VillaFormVM model, CancellationToken cancellationToken)
    {
        var result = await villaService.DeleteVillaAsync(model.Id, cancellationToken);
        if (!result.Success)
        {
            TempData["error"] = result.ErrorMessage ?? "Could not delete villa.";
            return RedirectToAction(nameof(Index));
        }

        TempData["success"] = "Villa deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    private static async Task<ServiceResult> ExecuteWithImageAsync(
        IFormFile? imageFile,
        Func<ImageUploadDto?, Task<ServiceResult>> action)
    {
        if (imageFile is { Length: > 0 })
        {
            await using var stream = imageFile.OpenReadStream();
            return await action(new ImageUploadDto(stream, imageFile.FileName));
        }

        return await action(null);
    }

    private static VillaFormVM MapToForm(Villa villa) => new()
    {
        Id = villa.Id,
        Name = villa.Name,
        Description = villa.Description,
        Price = villa.Price,
        SqFt = villa.SqFt,
        Occupancy = villa.Occupancy,
        ImageUrl = villa.ImageUrl
    };
}
