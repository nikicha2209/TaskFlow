namespace TaskFlow.Web.ViewModels.Teams;

public class TeamMembersViewModel
{
    public int TeamId { get; set; }

    public string TeamName { get; set; } = string.Empty;

    public bool CanManageMembers { get; set; }

    public AddTeamMemberInputModel AddMember { get; set; } = new();

    public IReadOnlyCollection<TeamMemberViewModel> Members { get; set; }
        = Array.Empty<TeamMemberViewModel>();
}
