using BerthPlannerRemote.Models;
using BerthPlannerRemote.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BerthPlannerRemote.Controllers;

public class RequestsController : Controller
{
    private readonly BerthApiClient _api;
    public RequestsController(BerthApiClient api) => _api = api;

    public async Task<IActionResult> Index(string? search)
    {
        ViewBag.Search = search;
        try { return View(await _api.SearchRequestsAsync(search)); }
        catch (ApiException ex)
        {
            ViewBag.Error = ex.Message;
            return View(new List<RequestDto>());
        }
    }

    private async Task LoadChoices(RequestForm form)
    {
        try
        {
            var vessels = await _api.SearchVesselsAsync();
            var berths = await _api.GetBerthsAsync();
            ViewBag.Vessels = new SelectList(vessels, "VesselId", "VesselName", form.VesselId);
            ViewBag.Berths = new SelectList(
                berths.Where(b => b.Status == 0 || b.BerthId == form.BerthId),
                "BerthId", "BerthName", form.BerthId);
        }
        catch (ApiException ex)
        {
            ModelState.AddModelError("", ex.Message);
            ViewBag.Vessels = new List<SelectListItem>();
            ViewBag.Berths = new List<SelectListItem>();
        }
    }

    [HttpGet]
    public async Task<IActionResult> Create(int? vesselId)
    {
        var form = new RequestForm { VesselId = vesselId ?? 0 };
        await LoadChoices(form);
        return View("Form", form);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RequestForm form)
    {
        form.RequestId = 0;
        if (ModelState.IsValid)
        {
            try
            {
                await _api.AddRequestAsync(form);
                TempData["Success"] = "Booking request submitted.";
                return RedirectToAction(nameof(Index));
            }
            catch (ApiException ex) { ModelState.AddModelError("", ex.Message); }
        }
        await LoadChoices(form);
        return View("Form", form);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            var request = await _api.GetRequestAsync(id);
            if (request.Status != 0)
            {
                TempData["Error"] = "Only pending requests can be edited.";
                return RedirectToAction(nameof(Index));
            }
            var form = new RequestForm
            {
                RequestId = id,
                VesselId = request.VesselId,
                BerthId = request.BerthId,
                ArrivalTime = request.ArrivalTime,
                DepartureTime = request.DepartureTime
            };
            await LoadChoices(form);
            return View("Form", form);
        }
        catch (ApiException ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, RequestForm form)
    {
        form.RequestId = id;
        if (ModelState.IsValid)
        {
            try
            {
                await _api.UpdateRequestAsync(id, form);
                TempData["Success"] = "Booking request updated.";
                return RedirectToAction(nameof(Index));
            }
            catch (ApiException ex) { ModelState.AddModelError("", ex.Message); }
        }
        await LoadChoices(form);
        return View("Form", form);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _api.DeleteRequestAsync(id);
            TempData["Success"] = "Booking request cancelled.";
        }
        catch (ApiException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Index));
    }
}
