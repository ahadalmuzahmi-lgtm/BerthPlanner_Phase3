using System.ComponentModel.DataAnnotations;

namespace BerthPlannerMVC.ViewModels;

public class VesselViewModel
{
    public int VesselId { get; set; }

    [Required(ErrorMessage = "IMO number is required.")]
    [RegularExpression(@"^\d{7}$", ErrorMessage = "IMO number must be exactly 7 digits.")]
    [Display(Name = "IMO Number")]
    public string Imonumber { get; set; } = "";

    [Required(ErrorMessage = "Vessel name is required.")]
    [StringLength(100)]
    [Display(Name = "Vessel Name")]
    public string VesselName { get; set; } = "";

    [Range(1, 500, ErrorMessage = "Length must be between 1 and 500 m.")]
    [Display(Name = "Length (m)")]
    public double Length { get; set; }

    [Range(0.1, 30, ErrorMessage = "Draft must be between 0.1 and 30 m.")]
    [Display(Name = "Draft (m)")]
    public double Draft { get; set; }

    // TODO: adjust the range to match your CargoType enum from Phase 2 (default in DB is 6)
    [Range(0, 6, ErrorMessage = "Select a valid cargo type.")]
    [Display(Name = "Cargo Type")]
    public int CargoType { get; set; } = 6;

    [Required(ErrorMessage = "Agent name is required.")]
    [StringLength(100)]
    [Display(Name = "Agent Name")]
    public string AgentName { get; set; } = "";

    [Required(ErrorMessage = "Agent email is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [StringLength(255)]
    [Display(Name = "Agent Email")]
    public string AgentEmail { get; set; } = "";
}
