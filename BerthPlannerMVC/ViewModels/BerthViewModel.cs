using System.ComponentModel.DataAnnotations;

namespace BerthPlannerMVC.ViewModels;

public class BerthViewModel
{
    public int BerthId { get; set; }

    [Required(ErrorMessage = "Berth name is required.")]
    [StringLength(100)]
    [Display(Name = "Berth Name")]
    public string BerthName { get; set; } = "";

    [Range(1, 1000, ErrorMessage = "Max length must be between 1 and 1000 m.")]
    [Display(Name = "Max Length (m)")]
    public double MaxLength { get; set; }

    [Range(0.1, 40, ErrorMessage = "Max depth must be between 0.1 and 40 m.")]
    [Display(Name = "Max Depth (m)")]
    public double MaxDepth { get; set; }

    // 0 = Available (the service checks Status == 0). TODO: match your BerthStatus enum.
    [Range(0, 2, ErrorMessage = "Select a valid status.")]
    public int Status { get; set; }
}
