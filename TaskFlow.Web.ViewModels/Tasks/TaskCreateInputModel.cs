using System.ComponentModel.DataAnnotations;
using TaskFlow.Data.Models.Common.Constants;
using TaskFlow.Data.Models.Enums;

namespace TaskFlow.Web.ViewModels.Tasks;

public class TaskCreateInputModel
{
    [Required]
    [StringLength(ValidationConstants.TaskItem.TitleMaxLength, MinimumLength = ValidationConstants.TaskItem.TitleMinLength)]
    public string Title { get; set; } = string.Empty;

    [StringLength(ValidationConstants.TaskItem.DescriptionMaxLength)]
    public string? Description { get; set; }

    [EnumDataType(typeof(TaskItemStatus))]
    [Display(Name = "Status")]
    public TaskItemStatus Status { get; set; } = TaskItemStatus.ToDo;

    [EnumDataType(typeof(TaskPriority))]
    [Display(Name = "Priority")]
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;

    [DataType(DataType.Date)]
    [Display(Name = "Due date")]
    public DateTime? DueDate { get; set; }

    [Display(Name = "Assign to")]
    public string? AssigneeId { get; set; }
}
