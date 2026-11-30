using System.ComponentModel.DataAnnotations;
using TaskFlow.Data.Models.Common.Constants;

namespace TaskFlow.Web.ViewModels.Tasks;

public class CommentCreateInputModel
{
    [Required]
    [StringLength(ValidationConstants.Comment.ContentMaxLength)]
    [Display(Name = "Comment")]
    public string Content { get; set; } = string.Empty;
}
