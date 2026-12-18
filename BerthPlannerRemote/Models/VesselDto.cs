using System.ComponentModel.DataAnnotations;

namespace BerthPlannerRemote.Models;

public class VesselDto
{
    public int VesselId { get; set; }

    [Required, RegularExpression(@"^\d{7}$", ErrorMessage = "Enter a seven-digit IMO number.")]
    [Display(Name = "IMO number")]
    public string Imonumber { get; set; } = "";

    [Required, StringLength(100)]
    [Display(Name = "Vessel name")]
    public string VesselName { get; set; } = "";

    [Range(0.01, double.MaxValue)]
    [Display(Name = "Length (m)")]
    public double Length { get; set; }

    [Range(0.01, double.MaxValue)]
    [Display(Name = "Draft (m)")]
    public double Draft { get; set; }

    [Range(1, 6)]
    [Display(Name = "Cargo type")]
    public int CargoType { get; set; } = 6;

    [Required, StringLength(100)]
    [Display(Name = "Agent name")]
    public string AgentName { get; set; } = "";

    [Required, EmailAddress, StringLength(255)]
    [Display(Name = "Agent email")]
    public string AgentEmail { get; set; } = "";
}
