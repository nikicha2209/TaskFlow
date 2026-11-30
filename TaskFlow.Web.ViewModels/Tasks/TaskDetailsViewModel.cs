using TaskFlow.Data.Models.Enums;

namespace TaskFlow.Web.ViewModels.Tasks;

public class TaskDetailsViewModel
{
    public int Id { get; set; }
    public int TeamId { get; set; }
    public int ProjectId { get; set; }
    public string ProjectName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TaskItemStatus Status { get; set; }
    public TaskPriority Priority { get; set; }
    public DateTime? DueDate { get; set; }
    public string? AssigneeName { get; set; }
    public CommentCreateInputModel NewComment { get; set; } = new();
    public IReadOnlyCollection<CommentListItemViewModel> Comments { get; set; } = Array.Empty<CommentListItemViewModel>();
    public SubtaskCreateInputModel NewSubtask { get; set; } = new();
    public IReadOnlyCollection<SubtaskListItemViewModel> Subtasks { get; set; } = Array.Empty<SubtaskListItemViewModel>();
}

public class SubtaskListItemViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsCompleted { get; set; }
}

public class CommentListItemViewModel
{
    public string AuthorName { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedOn { get; set; }
}
