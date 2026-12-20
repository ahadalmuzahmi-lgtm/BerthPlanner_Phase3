using System.ComponentModel.DataAnnotations;

namespace BerthPlannerRemote.Models;

public class RequestForm : IValidatableObject
{
    public int RequestId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Select a vessel.")]
    [Display(Name = "Vessel")]
    public int VesselId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Select a berth.")]
    [Display(Name = "Berth")]
    public int BerthId { get; set; }

    [DataType(DataType.DateTime)]
    [Display(Name = "Arrival time")]
    public DateTime ArrivalTime { get; set; } = DateTime.Now.AddDays(1);

    [DataType(DataType.DateTime)]
    [Display(Name = "Departure time")]
    public DateTime DepartureTime { get; set; } = DateTime.Now.AddDays(1).AddHours(6);

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ArrivalTime <= DateTime.Now)
            yield return new ValidationResult("Arrival must be in the future.", new[] { nameof(ArrivalTime) });

        if (DepartureTime <= ArrivalTime)
            yield return new ValidationResult("Departure must be after arrival.", new[] { nameof(DepartureTime) });
    }
}

public class RequestDto
{
    public int RequestId { get; set; }
    public int VesselId { get; set; }
    public int BerthId { get; set; }
    public DateTime ArrivalTime { get; set; }
    public DateTime DepartureTime { get; set; }
    public DateTime RequestDate { get; set; }
    public int Status { get; set; }
    public string? SupervisorNote { get; set; }
    public string? VesselName { get; set; }
    public string? BerthName { get; set; }
    public VesselDto? Vessel { get; set; }
    public BerthDto? Berth { get; set; }
}
