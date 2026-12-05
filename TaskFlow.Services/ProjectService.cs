using Microsoft.EntityFrameworkCore;
using TaskFlow.Data.Models;
using TaskFlow.Data.Models.Enums;
using TaskFlow.Data.Repository.Interfaces;
using TaskFlow.Services.Interfaces;
using TaskFlow.Web.ViewModels.Projects;

namespace TaskFlow.Services;

public class ProjectService(
    IProjectRepository projectRepository,
    ITeamRepository teamRepository,
    IActivityLogRepository activityLogRepository,
    IActivityLogService activityLogService) : IProjectService
{
    public async Task<ProjectIndexViewModel?> GetTeamProjectsAsync(
        int teamId,
        string userId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);

        var teamAccess = await teamRepository
            .GetAllAttached()
            .AsNoTracking()
            .Where(team => team.Id == teamId
                           && team.Members.Any(member => member.UserId == userId))
            .Select(team => new
            {
                team.Name,
                CanCreateProjects = team.Members
                    .Where(member => member.UserId == userId)
                    .Select(member => member.Role)
                    .Any(role => role == TeamRole.Owner || role == TeamRole.Manager)
            })
            .SingleOrDefaultAsync(cancellationToken);

        if (teamAccess is null)
        {
            return null;
        }

        ProjectListItemViewModel[] projects = await projectRepository
            .GetAllAttached()
            .AsNoTracking()
            .Where(project => project.TeamId == teamId)
            .OrderBy(project => project.Name)
            .Select(project => new ProjectListItemViewModel
            {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description,
                Deadline = project.Deadline,
                OwnerName = project.Owner.FirstName + " " + project.Owner.LastName,
                TaskCount = project.Tasks.Count
            })
            .ToArrayAsync(cancellationToken);

        return new ProjectIndexViewModel
        {
            TeamId = teamId,
            TeamName = teamAccess.Name,
            CanCreateProjects = teamAccess.CanCreateProjects,
            Projects = projects
        };
    }

    public async Task<bool> CanManageProjectsAsync(
        int teamId,
        string userId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);

        return await teamRepository
            .GetAllAttached()
            .AsNoTracking()
            .AnyAsync(team => team.Id == teamId
                              && team.Members.Any(member => member.UserId == userId
                                                            && (member.Role == TeamRole.Owner
                                                                || member.Role == TeamRole.Manager)),
                cancellationToken);
    }

    public async Task<ProjectDetailsViewModel?> GetProjectDetailsAsync(
        int teamId,
        int projectId,
        string userId,
        TaskItemStatus? status = null,
        TaskPriority? priority = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);

        ProjectDetailsViewModel? details = await projectRepository
            .GetAllAttached()
            .AsNoTracking()
            .Where(project => project.Id == projectId
                              && project.TeamId == teamId
                              && project.Team.Members.Any(member => member.UserId == userId))
            .Select(project => new ProjectDetailsViewModel
            {
                Id = project.Id,
                TeamId = project.TeamId,
                TeamName = project.Team.Name,
                Name = project.Name,
                Description = project.Description,
                OwnerName = project.Owner.FirstName + " " + project.Owner.LastName,
                Deadline = project.Deadline,
                CreatedOn = project.CreatedOn,
                UpdatedOn = project.UpdatedOn,
                CanCreateTasks = true,
                StatusFilter = status,
                PriorityFilter = priority,
                Tasks = project.Tasks
                    .Where(task => (!status.HasValue || task.Status == status.Value)
                        && (!priority.HasValue || task.Priority == priority.Value))
                    .OrderBy(task => task.DueDate)
                    .ThenBy(task => task.Title)
                    .Select(task => new ProjectTaskItemViewModel
                    {
                        Id = task.Id,
                        Title = task.Title,
                        Status = task.Status,
                        Priority = task.Priority,
                        DueDate = task.DueDate,
                        AssigneeName = task.Assignee == null
                            ? null
                            : task.Assignee.FirstName + " " + task.Assignee.LastName,
                        CanDelete = task.CreatedById == userId || project.Team.Members.Any(member => member.UserId == userId && (member.Role == TeamRole.Owner || member.Role == TeamRole.Manager))
                    })
                    .ToArray()
            })
            .SingleOrDefaultAsync(cancellationToken);

        if (details is not null)
        {
            details.Activity = await activityLogRepository.GetAllAttached()
                .AsNoTracking()
                .Where(entry => entry.ProjectId == projectId)
                .OrderByDescending(entry => entry.CreatedOn)
                .Take(15)
                .Select(entry => new ProjectActivityViewModel
                {
                    UserName = entry.User.FirstName + " " + entry.User.LastName,
                    Action = entry.Action,
                    Details = entry.Details,
                    CreatedOn = entry.CreatedOn
                })
                .ToArrayAsync(cancellationToken);
        }

        return details;
    }

    public async Task<int?> CreateProjectAsync(
        int teamId,
        string ownerId,
        ProjectCreateInputModel inputModel,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(ownerId);
        ArgumentNullException.ThrowIfNull(inputModel);
        ArgumentException.ThrowIfNullOrWhiteSpace(inputModel.Name);

        Team? team = await teamRepository
            .GetAllAttached()
            .Include(candidate => candidate.Members)
            .SingleOrDefaultAsync(candidate => candidate.Id == teamId
                && candidate.Members.Any(member => member.UserId == ownerId
                    && (member.Role == TeamRole.Owner || member.Role == TeamRole.Manager)),
                cancellationToken);

        if (team is null)
        {
            return null;
        }

        var project = new Project
        {
            Name = inputModel.Name.Trim(),
            Description = string.IsNullOrWhiteSpace(inputModel.Description)
                ? null
                : inputModel.Description.Trim(),
            Deadline = inputModel.Deadline,
            TeamId = team.Id,
            OwnerId = ownerId,
            Members = team.Members
                .Select(member => new ProjectMember { UserId = member.UserId })
                .ToArray()
        };

        await projectRepository.AddAsync(project, cancellationToken);
        await projectRepository.SaveChangesAsync(cancellationToken);
        await activityLogService.LogAsync(project.Id, ownerId, "Created project", project.Name, cancellationToken);

        return project.Id;
    }
}
