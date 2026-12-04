namespace TaskFlow.Web.ViewModels.Projects;

public class ProjectActivityViewModel
{
    public string UserName { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string? Details { get; set; }
    public DateTime CreatedOn { get; set; }
}
