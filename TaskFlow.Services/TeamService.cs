using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using TaskFlow.Data.Models;
using TaskFlow.Data.Models.Enums;
using TaskFlow.Data.Repository.Interfaces;
using TaskFlow.Services.Interfaces;
using TaskFlow.Web.ViewModels.Teams;

namespace TaskFlow.Services;

public class TeamService(
    ITeamRepository teamRepository,
    UserManager<ApplicationUser> userManager) : ITeamService
{
    public async Task<TeamIndexViewModel> GetMyTeamsAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);

        TeamListItemViewModel[] teams = await teamRepository
            .GetAllAttached()
            .AsNoTracking()
            .Where(team => team.Members.Any(member => member.UserId == userId))
            .OrderBy(team => team.Name)
            .Select(team => new TeamListItemViewModel
            {
                Id = team.Id,
                Name = team.Name,
                Description = team.Description,
                Role = team.Members
                    .Where(member => member.UserId == userId)
                    .Select(member => member.Role)
                    .FirstOrDefault(),
                MemberCount = team.Members.Count,
                CreatedOn = team.CreatedOn
            })
            .ToArrayAsync(cancellationToken);

        return new TeamIndexViewModel { Teams = teams };
    }

    public async Task<int> CreateTeamAsync(
        TeamCreateInputModel inputModel,
        string ownerId,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(inputModel);
        ArgumentException.ThrowIfNullOrWhiteSpace(ownerId);
        ArgumentException.ThrowIfNullOrWhiteSpace(inputModel.Name);

        string? description = string.IsNullOrWhiteSpace(inputModel.Description)
            ? null
            : inputModel.Description.Trim();

        var team = new Team
        {
            Name = inputModel.Name.Trim(),
            Description = description,
            OwnerId = ownerId,
            Members =
            [
                new TeamMember
                {
                    UserId = ownerId,
                    Role = TeamRole.Owner
                }
            ]
        };

        await teamRepository.AddAsync(team, cancellationToken);
        await teamRepository.SaveChangesAsync(cancellationToken);

        return team.Id;
    }

    public async Task<TeamMembersViewModel?> GetMembersAsync(
        int teamId,
        string userId,
        CancellationToken cancellationToken = default)
    {
        var team = await teamRepository.GetAllAttached()
            .AsNoTracking()
            .Where(candidate => candidate.Id == teamId
                && candidate.Members.Any(member => member.UserId == userId))
            .Select(candidate => new TeamMembersViewModel
            {
                TeamId = candidate.Id,
                TeamName = candidate.Name,
                CanManageMembers = candidate.Members.Any(member => member.UserId == userId
                    && (member.Role == TeamRole.Owner || member.Role == TeamRole.Manager)),
                Members = candidate.Members
                    .OrderBy(member => member.Role)
                    .ThenBy(member => member.User.FirstName)
                    .Select(member => new TeamMemberViewModel
                    {
                        Name = member.User.FirstName + " " + member.User.LastName,
                        Email = member.User.Email ?? string.Empty,
                        Role = member.Role,
                        JoinedOn = member.JoinedOn
                    }).ToArray()
            })
            .SingleOrDefaultAsync(cancellationToken);

        return team;
    }

    public async Task<AddTeamMemberResult> AddMemberAsync(
        int teamId,
        string requesterId,
        AddTeamMemberInputModel inputModel,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(requesterId);
        ArgumentNullException.ThrowIfNull(inputModel);

        Team? team = await teamRepository.GetAllAttached()
            .Include(candidate => candidate.Members)
            .SingleOrDefaultAsync(candidate => candidate.Id == teamId
                && candidate.Members.Any(member => member.UserId == requesterId
                    && (member.Role == TeamRole.Owner || member.Role == TeamRole.Manager)),
                cancellationToken);

        if (team is null)
        {
            return AddTeamMemberResult.TeamNotFoundOrForbidden;
        }

        ApplicationUser? user = await userManager.FindByEmailAsync(inputModel.Email.Trim());
        if (user is null)
        {
            return AddTeamMemberResult.UserNotFound;
        }

        if (team.Members.Any(member => member.UserId == user.Id))
        {
            return AddTeamMemberResult.AlreadyMember;
        }

        team.Members.Add(new TeamMember { UserId = user.Id, Role = TeamRole.Member });
        await teamRepository.SaveChangesAsync(cancellationToken);
        return AddTeamMemberResult.Added;
    }
}
