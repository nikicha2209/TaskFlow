using Microsoft.EntityFrameworkCore;
using TaskFlow.Data.Models;
using TaskFlow.Data.Repository.Interfaces;
using TaskFlow.Services.Interfaces;
using TaskFlow.Web.ViewModels.Projects;
using TaskFlow.Web.ViewModels.Tasks;

namespace TaskFlow.Services;

public class TaskService(
    IProjectRepository projectRepository,
    ITaskRepository taskRepository,
    IActivityLogService activityLogService) : ITaskService
{
    public Task<bool> CanAccessProjectAsync(
        int teamId,
        int projectId,
        string userId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);

        return projectRepository
            .GetAllAttached()
            .AsNoTracking()
            .AnyAsync(project => project.Id == projectId
                                 && project.TeamId == teamId
                                 && project.Team.Members.Any(member => member.UserId == userId),
                cancellationToken);
    }

    public async Task<IReadOnlyCollection<TaskAssigneeViewModel>> GetAssignableMembersAsync(
        int teamId,
        int projectId,
        string userId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);

        if (!await CanAccessProjectAsync(teamId, projectId, userId, cancellationToken))
        {
            return Array.Empty<TaskAssigneeViewModel>();
        }

        return await projectRepository
            .GetAllAttached()
            .AsNoTracking()
            .Where(project => project.Id == projectId && project.TeamId == teamId)
            .SelectMany(project => project.Team.Members)
            .OrderBy(member => member.User.FirstName)
            .ThenBy(member => member.User.LastName)
            .Select(member => new TaskAssigneeViewModel
            {
                Id = member.UserId,
                DisplayName = member.User.FirstName + " " + member.User.LastName
            })
            .ToArrayAsync(cancellationToken);
    }

    public async Task<int?> CreateTaskAsync(
        int teamId,
        int projectId,
        string creatorId,
        TaskCreateInputModel inputModel,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(creatorId);
        ArgumentNullException.ThrowIfNull(inputModel);
        ArgumentException.ThrowIfNullOrWhiteSpace(inputModel.Title);

        bool canAccessProject = await CanAccessProjectAsync(
            teamId, projectId, creatorId, cancellationToken);
        if (!canAccessProject)
        {
            return null;
        }

        if (!await IsValidAssigneeAsync(teamId, projectId, creatorId, inputModel.AssigneeId, cancellationToken))
        {
            return null;
        }

        var task = new TaskItem
        {
            Title = inputModel.Title.Trim(),
            Description = string.IsNullOrWhiteSpace(inputModel.Description)
                ? null
                : inputModel.Description.Trim(),
            Status = inputModel.Status,
            Priority = inputModel.Priority,
            DueDate = inputModel.DueDate,
            AssigneeId = inputModel.AssigneeId,
            ProjectId = projectId,
            CreatedById = creatorId
        };

        await taskRepository.AddAsync(task, cancellationToken);
        await taskRepository.SaveChangesAsync(cancellationToken);
        await activityLogService.LogAsync(projectId, creatorId, "Created task", task.Title, cancellationToken);

        return task.Id;
    }

    public async Task<TaskCreateInputModel?> GetTaskForEditAsync(int teamId, int projectId, int taskId, string userId, CancellationToken cancellationToken = default)
    {
        if (!await CanAccessProjectAsync(teamId, projectId, userId, cancellationToken)) return null;
        return await taskRepository.GetAllAttached().AsNoTracking()
            .Where(task => task.Id == taskId && task.ProjectId == projectId)
            .Select(task => new TaskCreateInputModel
            {
                Title = task.Title,
                Description = task.Description,
                Status = task.Status,
                Priority = task.Priority,
                DueDate = task.DueDate,
                AssigneeId = task.AssigneeId
            })
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> UpdateTaskAsync(int teamId, int projectId, int taskId, string userId, TaskCreateInputModel inputModel, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(inputModel);
        if (!await CanAccessProjectAsync(teamId, projectId, userId, cancellationToken)) return false;
        if (!await IsValidAssigneeAsync(teamId, projectId, userId, inputModel.AssigneeId, cancellationToken)) return false;
        TaskItem? task = await taskRepository.GetAllAttached().SingleOrDefaultAsync(t => t.Id == taskId && t.ProjectId == projectId, cancellationToken);
        if (task is null) return false;
        task.Title = inputModel.Title.Trim();
        task.Description = string.IsNullOrWhiteSpace(inputModel.Description) ? null : inputModel.Description.Trim();
        task.Status = inputModel.Status;
        task.Priority = inputModel.Priority;
        task.DueDate = inputModel.DueDate;
        task.AssigneeId = inputModel.AssigneeId;
        task.UpdatedOn = DateTime.UtcNow;
        await taskRepository.SaveChangesAsync(cancellationToken);
        await activityLogService.LogAsync(projectId, userId, "Updated task", task.Title, cancellationToken);
        return true;
    }

    private Task<bool> IsValidAssigneeAsync(
        int teamId,
        int projectId,
        string requesterId,
        string? assigneeId,
        CancellationToken cancellationToken)
    {
        if (assigneeId is null)
        {
            return Task.FromResult(true);
        }

        return projectRepository
            .GetAllAttached()
            .AsNoTracking()
            .AnyAsync(project => project.Id == projectId
                                 && project.TeamId == teamId
                                 && project.Team.Members.Any(member => member.UserId == requesterId)
                                 && project.Team.Members.Any(member => member.UserId == assigneeId),
                cancellationToken);
    }

    public async Task<bool> CanDeleteTaskAsync(int teamId, int projectId, int taskId, string userId, CancellationToken cancellationToken = default)
    {
        return await taskRepository.GetAllAttached().AsNoTracking()
            .AnyAsync(task => task.Id == taskId && task.ProjectId == projectId && task.Project.TeamId == teamId
                && (task.CreatedById == userId || task.Project.Team.Members.Any(member => member.UserId == userId && (member.Role == TaskFlow.Data.Models.Enums.TeamRole.Owner || member.Role == TaskFlow.Data.Models.Enums.TeamRole.Manager))), cancellationToken);
    }

    public async Task<bool> DeleteTaskAsync(int teamId, int projectId, int taskId, string userId, CancellationToken cancellationToken = default)
    {
        if (!await CanDeleteTaskAsync(teamId, projectId, taskId, userId, cancellationToken)) return false;
        TaskItem? task = await taskRepository.GetAllAttached().SingleOrDefaultAsync(t => t.Id == taskId && t.ProjectId == projectId, cancellationToken);
        if (task is null) return false;
        taskRepository.Remove(task);
        await taskRepository.SaveChangesAsync(cancellationToken);
        await activityLogService.LogAsync(projectId, userId, "Deleted task", task.Title, cancellationToken);
        return true;
    }
}
