using System.ComponentModel.DataAnnotations;
using TaskFlow.Data.Models.Common.Constants;

namespace TaskFlow.Web.ViewModels.Teams;

public class AddTeamMemberInputModel
{
    [Required]
    [StringLength(ValidationConstants.Identity.EmailMaxLength)]
    [EmailAddress]
    [Display(Name = "Email address")]
    public string Email { get; set; } = string.Empty;
}
