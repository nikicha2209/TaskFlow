namespace TaskFlow.Web.ViewModels.Admin;

public class AdminProjectListViewModel
{
    public int Id { get; set; }
    public int TeamId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string TeamName { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public DateTime? Deadline { get; set; }
    public int TaskCount { get; set; }
}
