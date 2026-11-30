using System.ComponentModel.DataAnnotations;
using TaskFlow.Data.Models.Common.Constants;

namespace TaskFlow.Web.ViewModels.Tasks;

public class SubtaskCreateInputModel
{
    [Required]
    [StringLength(ValidationConstants.Subtask.TitleMaxLength, MinimumLength = ValidationConstants.Subtask.TitleMinLength)]
    [Display(Name = "Subtask title")]
    public string Title { get; set; } = string.Empty;

    [StringLength(ValidationConstants.Subtask.DescriptionMaxLength)]
    [Display(Name = "Description (optional)")]
    public string? Description { get; set; }
}
