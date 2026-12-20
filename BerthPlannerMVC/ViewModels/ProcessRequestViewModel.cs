using System.ComponentModel.DataAnnotations;
using BerthPlannerMVC.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace BerthPlannerMVC.ViewModels;

public class ProcessRequestViewModel : IValidatableObject
{
    public int RequestId { get; set; }

    [Required]
    [Range(1, 2, ErrorMessage = "Choose Approve or Reject.")]
    public int Decision { get; set; } = 1;   // 1 = Approve, 2 = Reject

    [StringLength(500, ErrorMessage = "Note cannot exceed 500 characters.")]
    [Display(Name = "Supervisor Note")]
    public string? Note { get; set; }

    // Display only
    [ValidateNever] public BerthRequest? Request { get; set; }
    [ValidateNever] public List<Berth> AlternativeBerths { get; set; } = new();
    [ValidateNever] public DateTime? NextAvailableTime { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext ctx)
    {
        if (Decision == 2 && (Note == null || Note.Trim().Length < 5))
            yield return new ValidationResult(
                "Please enter a rejection reason (at least 5 characters).",
                new[] { nameof(Note) });
    }
}
