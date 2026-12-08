using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WhiteLagoon.Application.Services.Interfaces;
using WhiteLagoon.Web.Models;
using WhiteLagoon.Web.ViewModels;

namespace WhiteLagoon.Web.Controllers;

public sealed class HomeController(IVillaService villaService) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var model = new HomeVM();
        model.Villas = await villaService.GetVillasAvailabilityByDateAsync(
            model.Nights,
            model.CheckInDate,
            model.Guests,
            model.SearchTerm,
            cancellationToken);

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> GetVillasByDate(HomeVM model, CancellationToken cancellationToken)
    {
        if (model.Nights < 1)
        {
            model.Nights = 1;
        }

        model.Villas = await villaService.GetVillasAvailabilityByDateAsync(
            model.Nights,
            model.CheckInDate,
            model.Guests,
            model.SearchTerm,
            cancellationToken);

        return PartialView("_VillaList", model);
    }

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
        => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
