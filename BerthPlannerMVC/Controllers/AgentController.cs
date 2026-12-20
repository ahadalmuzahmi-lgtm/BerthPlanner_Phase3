using BerthPlannerMVC.Models;
using BerthPlannerMVC.Services;
using BerthPlannerMVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BerthPlannerMVC.Controllers;


public class AgentController : Controller
{
    private readonly BerthPlannerService _service;

    public AgentController(BerthPlannerService service) => _service = service;

    //SEARCH: vessels 
    public async Task<IActionResult> Index(string? search)
    {
        ViewData["Search"] = search;
        var vessels = await _service.SearchVesselsAsync(search);
        return View(vessels);                       
    }

    //INSERT: vessel
    [HttpGet]
    public IActionResult CreateVessel() => View(new VesselViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateVessel(VesselViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var added = await _service.AddVesselAsync(ToEntity(vm));
        if (!added)
        {
            ModelState.AddModelError(nameof(vm.Imonumber), "A vessel with this IMO number already exists.");
            return View(vm);
        }

        TempData["Success"] = "Vessel added successfully.";
        return RedirectToAction(nameof(Index));
    }

    //UPDATE: vessel 
    [HttpGet]
    public async Task<IActionResult> EditVessel(int id)
    {
        var v = await _service.GetVesselByIdAsync(id);
        if (v == null) return NotFound();
        return View(new VesselViewModel
        {
            VesselId = v.VesselId, Imonumber = v.Imonumber, VesselName = v.VesselName,
            Length = v.Length, Draft = v.Draft, CargoType = v.CargoType,
            AgentName = v.AgentName, AgentEmail = v.AgentEmail
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditVessel(VesselViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var ok = await _service.UpdateVesselAsync(ToEntity(vm));
        if (!ok)
        {
            ModelState.AddModelError("", "Vessel not found, or the IMO number is used by another vessel.");
            return View(vm);
        }

        TempData["Success"] = "Vessel updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    //DELETE: vessel
    [HttpGet]
    public async Task<IActionResult> DeleteVessel(int id)
    {
        var v = await _service.GetVesselByIdAsync(id);
        if (v == null) return NotFound();
        return View(v);                              
    }

    [HttpPost, ActionName("DeleteVessel"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteVesselConfirmed(int id)
    {
        var ok = await _service.DeleteVesselAsync(id);
        if (ok) TempData["Success"] = "Vessel deleted.";
        else TempData["Error"] = "Cannot delete: vessel not found or it has berth requests.";
        return RedirectToAction(nameof(Index));
    }

    //SEARCH/VIEW: requests
    public async Task<IActionResult> Requests()
    {
        var requests = await _service.GetRequestsAsync();
        return View(requests.OrderByDescending(r => r.RequestDate).ToList());  
    }

    //INSERT: berth request
    [HttpGet]
    public async Task<IActionResult> CreateRequest()
    {
        var vm = new RequestViewModel();
        await FillDropdownsAsync(vm);
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateRequest(RequestViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            await FillDropdownsAsync(vm);
            return View(vm);
        }

        var request = ToEntity(vm);
        var error = await _service.AddRequestAsync(request);
        if (error != null)
        {
            ModelState.AddModelError("", error);
            await FillDropdownsAsync(vm);
            await FillSuggestionsAsync(vm, request);   
            return View(vm);
        }

        TempData["Success"] = "Berth request submitted (pending approval).";
        return RedirectToAction(nameof(Requests));
    }

    //UPDATE: pending berth request
    [HttpGet]
    public async Task<IActionResult> EditRequest(int id)
    {
        var r = await _service.GetRequestByIdAsync(id);
        if (r == null || r.Status != 0)
        {
            TempData["Error"] = "Only pending requests can be edited.";
            return RedirectToAction(nameof(Requests));
        }

        var vm = new RequestViewModel
        {
            RequestId = r.RequestId, VesselId = r.VesselId, BerthId = r.BerthId,
            ArrivalTime = r.ArrivalTime, DepartureTime = r.DepartureTime
        };
        await FillDropdownsAsync(vm);
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditRequest(RequestViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            await FillDropdownsAsync(vm);
            return View(vm);
        }

        var request = ToEntity(vm);
        var error = await _service.UpdateRequestAsync(request);
        if (error != null)
        {
            ModelState.AddModelError("", error);
            await FillDropdownsAsync(vm);
            await FillSuggestionsAsync(vm, request);
            return View(vm);
        }

        TempData["Success"] = "Request updated.";
        return RedirectToAction(nameof(Requests));
    }

    //DELETE: pending berth request
    [HttpGet]
    public async Task<IActionResult> DeleteRequest(int id)
    {
        var all = await _service.GetRequestsAsync();          
        var r = all.FirstOrDefault(x => x.RequestId == id);
        if (r == null) return NotFound();
        return View(r);                                         
    }

    [HttpPost, ActionName("DeleteRequest"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteRequestConfirmed(int id)
    {
        var ok = await _service.DeleteRequestAsync(id);
        if (ok) TempData["Success"] = "Request deleted.";
        else TempData["Error"] = "Only pending requests can be deleted.";
        return RedirectToAction(nameof(Requests));
    }

    
    private static Vessel ToEntity(VesselViewModel vm) => new()
    {
        VesselId = vm.VesselId, Imonumber = vm.Imonumber.Trim(), VesselName = vm.VesselName.Trim(),
        Length = vm.Length, Draft = vm.Draft, CargoType = vm.CargoType,
        AgentName = vm.AgentName.Trim(), AgentEmail = vm.AgentEmail.Trim()
    };

    private static BerthRequest ToEntity(RequestViewModel vm) => new()
    {
        RequestId = vm.RequestId, VesselId = vm.VesselId, BerthId = vm.BerthId,
        ArrivalTime = vm.ArrivalTime, DepartureTime = vm.DepartureTime
    };

    private async Task FillDropdownsAsync(RequestViewModel vm)
    {
        var vessels = await _service.SearchVesselsAsync(null);
        var berths = await _service.SearchBerthsAsync(null);
        vm.Vessels = vessels.Select(v => new SelectListItem($"{v.VesselName} (IMO {v.Imonumber})", v.VesselId.ToString())).ToList();
        vm.Berths = berths.Select(b => new SelectListItem(b.BerthName, b.BerthId.ToString())).ToList();
    }

    private async Task FillSuggestionsAsync(RequestViewModel vm, BerthRequest request)
    {
        vm.AlternativeBerths = await _service.GetAlternativeBerthsAsync(request);
        vm.NextAvailableTime = await _service.GetNextAvailableTimeAsync(request);
    }
}
