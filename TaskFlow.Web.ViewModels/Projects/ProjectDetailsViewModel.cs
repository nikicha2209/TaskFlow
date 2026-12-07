using TaskFlow.Data.Models.Enums;
using TaskFlow.Web.ViewModels.Common;

namespace TaskFlow.Web.ViewModels.Projects;

public class ProjectDetailsViewModel
{
    public int Id { get; set; }

    public int TeamId { get; set; }

    public string TeamName { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string OwnerName { get; set; } = string.Empty;

    public DateTime? Deadline { get; set; }

    public DateTime CreatedOn { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public bool CanCreateTasks { get; set; }

    public TaskItemStatus? StatusFilter { get; set; }

    public TaskPriority? PriorityFilter { get; set; }

    public IReadOnlyCollection<ProjectTaskItemViewModel> Tasks { get; set; }
        = Array.Empty<ProjectTaskItemViewModel>();

    public IReadOnlyCollection<ProjectActivityViewModel> Activity { get; set; }
        = Array.Empty<ProjectActivityViewModel>();

    public PaginationViewModel Pagination { get; set; } = new();
}

public class ProjectTaskItemViewModel
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public TaskItemStatus Status { get; set; }

    public TaskPriority Priority { get; set; }

    public DateTime? DueDate { get; set; }

    public string? AssigneeName { get; set; }

    public bool CanDelete { get; set; }
}
