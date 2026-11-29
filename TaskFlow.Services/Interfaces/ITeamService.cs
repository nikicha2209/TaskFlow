using TaskFlow.Web.ViewModels.Teams;

namespace TaskFlow.Services.Interfaces;

public interface ITeamService
{
    Task<TeamIndexViewModel> GetMyTeamsAsync(
        string userId,
        CancellationToken cancellationToken = default);

    Task<int> CreateTeamAsync(
        TeamCreateInputModel inputModel,
        string ownerId,
        CancellationToken cancellationToken = default);

    Task<TeamMembersViewModel?> GetMembersAsync(
        int teamId,
        string userId,
        CancellationToken cancellationToken = default);

    Task<AddTeamMemberResult> AddMemberAsync(
        int teamId,
        string requesterId,
        AddTeamMemberInputModel inputModel,
        CancellationToken cancellationToken = default);
}

public enum AddTeamMemberResult
{
    Added,
    TeamNotFoundOrForbidden,
    UserNotFound,
    AlreadyMember
}
