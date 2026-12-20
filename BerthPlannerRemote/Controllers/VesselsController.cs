using BerthPlannerRemote.Models;
using BerthPlannerRemote.Services;
using Microsoft.AspNetCore.Mvc;

namespace BerthPlannerRemote.Controllers;

public class VesselsController : Controller
{
    private readonly BerthApiClient _api;
    public VesselsController(BerthApiClient api) => _api = api;

    public async Task<IActionResult> Index(string? search)
    {
        ViewBag.Search = search;
        try { return View(await _api.SearchVesselsAsync(search)); }
        catch (ApiException ex)
        {
            ViewBag.Error = ex.Message;
            return View(new List<VesselDto>());
        }
    }

    [HttpGet]
    public IActionResult Create() => View("Form", new VesselDto());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(VesselDto model)
    {
        model.VesselId = 0;
        if (!ModelState.IsValid) return View("Form", model);
        try
        {
            await _api.AddVesselAsync(model);
            TempData["Success"] = "Vessel registered successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (ApiException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View("Form", model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        try { return View("Form", await _api.GetVesselAsync(id)); }
        catch (ApiException ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, VesselDto model)
    {
        model.VesselId = id;
        if (!ModelState.IsValid) return View("Form", model);
        try
        {
            await _api.UpdateVesselAsync(id, model);
            TempData["Success"] = "Vessel updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (ApiException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View("Form", model);
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _api.DeleteVesselAsync(id);
            TempData["Success"] = "Vessel deleted successfully.";
        }
        catch (ApiException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Index));
    }
}
