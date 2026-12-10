using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using SkillPledge.Models;

namespace SkillPledge.ViewModels;

// Data of the Create and Edit project forms (never bind the Project entity directly)
public class ProjectFormViewModel : IValidatableObject
{
    // 0 = new project; only used to choose the form title and action
    public int Id { get; set; }

    [Required, MaxLength(120)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    public DateOnly Deadline { get; set; }

    // Only shown on the Edit form
    public ProjectStatus Status { get; set; } = ProjectStatus.Open;

    public ProjectCategory Category { get; set; } = ProjectCategory.Other;

    [Display(Name = "Skills needed")]
    public List<int> SelectedSkillIds { get; set; } = [];

    // Checkbox list for the form, filled by the controller
    [ValidateNever]
    public List<Skill> AvailableSkills { get; set; } = [];

    public bool IsNew => Id == 0;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (SelectedSkillIds.Count == 0)
        {
            yield return new ValidationResult("Choose at least one skill.", new[] { nameof(SelectedSkillIds) });
        }
    }
}
