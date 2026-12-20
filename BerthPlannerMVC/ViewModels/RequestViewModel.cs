using System.ComponentModel.DataAnnotations;
using BerthPlannerMVC.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BerthPlannerMVC.ViewModels;

public class RequestViewModel : IValidatableObject
{
    public int RequestId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Select a vessel.")]
    [Display(Name = "Vessel")]
    public int VesselId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Select a berth.")]
    [Display(Name = "Berth")]
    public int BerthId { get; set; }

    [Required(ErrorMessage = "Arrival time is required.")]
    [DataType(DataType.DateTime)]
    [Display(Name = "Arrival Time")]
    public DateTime ArrivalTime { get; set; } = DateTime.Now.AddDays(1);

    [Required(ErrorMessage = "Departure time is required.")]
    [DataType(DataType.DateTime)]
    [Display(Name = "Departure Time")]
    public DateTime DepartureTime { get; set; } = DateTime.Now.AddDays(2);

    // Dropdown data + suggestions (filled by the controller, not posted by the form)
    [ValidateNever] public List<SelectListItem> Vessels { get; set; } = new();
    [ValidateNever] public List<SelectListItem> Berths { get; set; } = new();
    [ValidateNever] public List<Berth> AlternativeBerths { get; set; } = new();
    [ValidateNever] public DateTime? NextAvailableTime { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext ctx)
    {
        if (DepartureTime <= ArrivalTime)
            yield return new ValidationResult(
                "Departure must be after arrival.", new[] { nameof(DepartureTime) });
        if (ArrivalTime <= DateTime.Now)
            yield return new ValidationResult(
                "Arrival must be in the future.", new[] { nameof(ArrivalTime) });
    }
}
