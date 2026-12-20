using BerthPlannerMVC.Models;
using BerthPlannerMVC.Services;
using BerthPlannerMVC.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace BerthPlannerMVC.Controllers;

// User type 2: Port Supervisor
public class SupervisorController : Controller
{
    private readonly BerthPlannerService _service;

    public SupervisorController(BerthPlannerService service) => _service = service;

    //SEARCH/VIEW: all requests (database view)
 
    public async Task<IActionResult> Index(string? search, string? status)
    {
        var details = await _service.GetRequestDetailsAsync();

        var query = details.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(d => d.VesselName.Contains(search, StringComparison.OrdinalIgnoreCase)
                                  || d.BerthName.Contains(search, StringComparison.OrdinalIgnoreCase)
                                  || d.Imonumber.Contains(search));
        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(d => string.Equals(d.RequestStatus, status, StringComparison.OrdinalIgnoreCase));

        ViewData["Search"] = search;
        ViewData["Status"] = status;
        return View(query.OrderByDescending(d => d.RequestDate).ToList());   
    }

    //UPDATE: approve/reject a pending request
    [HttpGet]
    public async Task<IActionResult> Process(int id)
    {
        var vm = await BuildProcessViewModelAsync(id, new ProcessRequestViewModel { RequestId = id });
        if (vm == null)
        {
            TempData["Error"] = "Request not found.";
            return RedirectToAction(nameof(Index));
        }
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Process(ProcessRequestViewModel input)
    {
        if (ModelState.IsValid)
        {
            var error = await _service.ChangeRequestStatusAsync(input.RequestId, input.Decision, input.Note);
            if (error == null)
            {
                TempData["Success"] = input.Decision == 1 ? "Request approved." : "Request rejected.";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", error);
        }

        var vm = await BuildProcessViewModelAsync(input.RequestId, input);
        if (vm == null) return NotFound();
        return View(vm);
    }

    //SEARCH: berths 
    public async Task<IActionResult> Berths(string? search)
    {
        ViewData["Search"] = search;
        var berths = await _service.SearchBerthsAsync(search);
        return View(berths);                          
    }

    //INSERT: berth
    [HttpGet]
    public IActionResult CreateBerth() => View(new BerthViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateBerth(BerthViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        await _service.AddBerthAsync(ToEntity(vm));
        TempData["Success"] = "Berth added successfully.";
        return RedirectToAction(nameof(Berths));
    }

    //UPDATE: berth 
    [HttpGet]
    public async Task<IActionResult> EditBerth(int id)
    {
        var b = await _service.GetBerthByIdAsync(id);
        if (b == null) return NotFound();
        return View(new BerthViewModel
        {
            BerthId = b.BerthId, BerthName = b.BerthName,
            MaxLength = b.MaxLength, MaxDepth = b.MaxDepth, Status = b.Status
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditBerth(BerthViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var ok = await _service.UpdateBerthAsync(ToEntity(vm));
        if (!ok)
        {
            ModelState.AddModelError("", "Berth not found.");
            return View(vm);
        }

        TempData["Success"] = "Berth updated successfully.";
        return RedirectToAction(nameof(Berths));
    }

    //DELETE: berth 
    [HttpGet]
    public async Task<IActionResult> DeleteBerth(int id)
    {
        var b = await _service.GetBerthByIdAsync(id);
        if (b == null) return NotFound();
        return View(b);                               
    }

    [HttpPost, ActionName("DeleteBerth"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteBerthConfirmed(int id)
    {
        var ok = await _service.DeleteBerthAsync(id);
        if (ok) TempData["Success"] = "Berth deleted.";
        else TempData["Error"] = "Cannot delete: berth not found or it has berth requests.";
        return RedirectToAction(nameof(Berths));
    }

    
    private static Berth ToEntity(BerthViewModel vm) => new()
    {
        BerthId = vm.BerthId, BerthName = vm.BerthName.Trim(),
        MaxLength = vm.MaxLength, MaxDepth = vm.MaxDepth, Status = vm.Status
    };

    private async Task<ProcessRequestViewModel?> BuildProcessViewModelAsync(int id, ProcessRequestViewModel vm)
    {
        var all = await _service.GetRequestsAsync();          
        var request = all.FirstOrDefault(r => r.RequestId == id);
        if (request == null) return null;

        vm.RequestId = id;
        vm.Request = request;
        vm.AlternativeBerths = await _service.GetAlternativeBerthsAsync(request);
        vm.NextAvailableTime = await _service.GetNextAvailableTimeAsync(request);
        return vm;
    }
}
