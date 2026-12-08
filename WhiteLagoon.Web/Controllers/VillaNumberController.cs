using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WhiteLagoon.Application.Services.Interfaces;
using WhiteLagoon.Domain.Constants;
using WhiteLagoon.Domain.Entities;
using WhiteLagoon.Web.ViewModels;

namespace WhiteLagoon.Web.Controllers;

[Authorize(Roles = AppRoles.Admin)]
public sealed class VillaNumberController(
    IVillaNumberService villaNumberService,
    IVillaService villaService) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var items = await villaNumberService.GetAllVillaNumbersAsync(cancellationToken);
        return View(items);
    }

    public async Task<IActionResult> Create(CancellationToken cancellationToken)
        => View(new VillaNumberVM { VillaList = await GetVillaSelectListAsync(cancellationToken) });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(VillaNumberVM model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            model.VillaList = await GetVillaSelectListAsync(cancellationToken);
            return View(model);
        }

        var result = await villaNumberService.CreateVillaNumberAsync(new VillaNumber
        {
            Villa_Number = model.Villa_Number,
            VillaId = model.VillaId,
            SpecialDetails = model.SpecialDetails
        }, cancellationToken);

        if (!result.Success)
        {
            TempData["error"] = result.ErrorMessage ?? "Could not create villa number.";
            model.VillaList = await GetVillaSelectListAsync(cancellationToken);
            return View(model);
        }

        TempData["success"] = "Villa number created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Update(int villaNumberId, CancellationToken cancellationToken)
    {
        var entity = await villaNumberService.GetVillaNumberByIdAsync(villaNumberId, cancellationToken);
        if (entity is null)
        {
            return NotFound();
        }

        return View(new VillaNumberVM
        {
            Villa_Number = entity.Villa_Number,
            VillaId = entity.VillaId,
            SpecialDetails = entity.SpecialDetails,
            VillaList = await GetVillaSelectListAsync(cancellationToken)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(VillaNumberVM model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            model.VillaList = await GetVillaSelectListAsync(cancellationToken);
            return View(model);
        }

        var result = await villaNumberService.UpdateVillaNumberAsync(new VillaNumber
        {
            Villa_Number = model.Villa_Number,
            VillaId = model.VillaId,
            SpecialDetails = model.SpecialDetails
        }, cancellationToken);

        if (!result.Success)
        {
            TempData["error"] = result.ErrorMessage ?? "Could not update villa number.";
            model.VillaList = await GetVillaSelectListAsync(cancellationToken);
            return View(model);
        }

        TempData["success"] = "Villa number updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int villaNumberId, CancellationToken cancellationToken)
    {
        var entity = await villaNumberService.GetVillaNumberByIdAsync(villaNumberId, cancellationToken);
        if (entity is null)
        {
            return NotFound();
        }

        return View(new VillaNumberVM
        {
            Villa_Number = entity.Villa_Number,
            VillaId = entity.VillaId,
            SpecialDetails = entity.SpecialDetails,
            VillaList = await GetVillaSelectListAsync(cancellationToken)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(VillaNumberVM model, CancellationToken cancellationToken)
    {
        var result = await villaNumberService.DeleteVillaNumberAsync(model.Villa_Number, cancellationToken);
        TempData[result.Success ? "success" : "error"] = result.Success
            ? "Villa number deleted successfully."
            : (result.ErrorMessage ?? "Could not delete villa number.");

        return RedirectToAction(nameof(Index));
    }

    private async Task<IEnumerable<SelectListItem>> GetVillaSelectListAsync(CancellationToken cancellationToken)
        => (await villaService.GetAllVillasAsync(cancellationToken))
            .Select(v => new SelectListItem(v.Name, v.Id.ToString()));
}
