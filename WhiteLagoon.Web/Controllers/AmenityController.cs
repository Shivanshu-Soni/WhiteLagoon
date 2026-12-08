using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WhiteLagoon.Application.Services.Interfaces;
using WhiteLagoon.Domain.Constants;
using WhiteLagoon.Domain.Entities;
using WhiteLagoon.Web.ViewModels;

namespace WhiteLagoon.Web.Controllers;

[Authorize(Roles = AppRoles.Admin)]
public sealed class AmenityController(
    IAmenityService amenityService,
    IVillaService villaService) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var items = await amenityService.GetAllAmenitiesAsync(cancellationToken);
        return View(items);
    }

    public async Task<IActionResult> Create(CancellationToken cancellationToken)
        => View(new AmenityVM { VillaList = await GetVillaSelectListAsync(cancellationToken) });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AmenityVM model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            model.VillaList = await GetVillaSelectListAsync(cancellationToken);
            return View(model);
        }

        var result = await amenityService.CreateAmenityAsync(new Amenity
        {
            Name = model.Name,
            Description = model.Description,
            VillaId = model.VillaId
        }, cancellationToken);

        if (!result.Success)
        {
            TempData["error"] = result.ErrorMessage ?? "Could not create amenity.";
            model.VillaList = await GetVillaSelectListAsync(cancellationToken);
            return View(model);
        }

        TempData["success"] = "Amenity created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Update(int amenityId, CancellationToken cancellationToken)
    {
        var entity = await amenityService.GetAmenityByIdAsync(amenityId, cancellationToken);
        if (entity is null)
        {
            return NotFound();
        }

        return View(new AmenityVM
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
            VillaId = entity.VillaId,
            VillaList = await GetVillaSelectListAsync(cancellationToken)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(AmenityVM model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            model.VillaList = await GetVillaSelectListAsync(cancellationToken);
            return View(model);
        }

        var result = await amenityService.UpdateAmenityAsync(new Amenity
        {
            Id = model.Id,
            Name = model.Name,
            Description = model.Description,
            VillaId = model.VillaId
        }, cancellationToken);

        if (!result.Success)
        {
            TempData["error"] = result.ErrorMessage ?? "Could not update amenity.";
            model.VillaList = await GetVillaSelectListAsync(cancellationToken);
            return View(model);
        }

        TempData["success"] = "Amenity updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int amenityId, CancellationToken cancellationToken)
    {
        var entity = await amenityService.GetAmenityByIdAsync(amenityId, cancellationToken);
        if (entity is null)
        {
            return NotFound();
        }

        return View(new AmenityVM
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
            VillaId = entity.VillaId,
            VillaList = await GetVillaSelectListAsync(cancellationToken)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(AmenityVM model, CancellationToken cancellationToken)
    {
        var result = await amenityService.DeleteAmenityAsync(model.Id, cancellationToken);
        TempData[result.Success ? "success" : "error"] = result.Success
            ? "Amenity deleted successfully."
            : (result.ErrorMessage ?? "Could not delete amenity.");

        return RedirectToAction(nameof(Index));
    }

    private async Task<IEnumerable<SelectListItem>> GetVillaSelectListAsync(CancellationToken cancellationToken)
        => (await villaService.GetAllVillasAsync(cancellationToken))
            .Select(v => new SelectListItem(v.Name, v.Id.ToString()));
}
