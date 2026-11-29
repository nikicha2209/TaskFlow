using TaskFlow.Data.Models.Enums;

namespace TaskFlow.Web.ViewModels.Teams;

public class TeamMemberViewModel
{
    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public TeamRole Role { get; set; }

    public DateTime JoinedOn { get; set; }
}
