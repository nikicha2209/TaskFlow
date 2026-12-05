using Microsoft.EntityFrameworkCore;
using TaskFlow.Data.Models;
using TaskFlow.Data.Repository.Interfaces;
using TaskFlow.Services.Interfaces;
using TaskFlow.Web.ViewModels.Tasks;

namespace TaskFlow.Services;

public class SubtaskService(ITaskRepository taskRepository, ISubtaskRepository subtaskRepository, IActivityLogService activityLogService) : ISubtaskService
{
    public async Task<bool> AddAsync(int teamId, int projectId, int taskId, string userId, SubtaskCreateInputModel input, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(input.Title) || !await CanAccessAsync(teamId, projectId, taskId, userId, cancellationToken)) return false;
        await subtaskRepository.AddAsync(new Subtask
        {
            TaskItemId = taskId,
            Title = input.Title.Trim(),
            Description = string.IsNullOrWhiteSpace(input.Description) ? null : input.Description.Trim()
        }, cancellationToken);
        await subtaskRepository.SaveChangesAsync(cancellationToken);
        await activityLogService.LogAsync(projectId, userId, "Added a subtask", input.Title.Trim(), cancellationToken);
        return true;
    }

    public async Task<bool> SetCompletionAsync(int teamId, int projectId, int taskId, int subtaskId, string userId, bool isCompleted, CancellationToken cancellationToken = default)
    {
        if (!await CanAccessAsync(teamId, projectId, taskId, userId, cancellationToken)) return false;
        Subtask? subtask = await subtaskRepository.GetAllAttached()
            .SingleOrDefaultAsync(item => item.Id == subtaskId && item.TaskItemId == taskId, cancellationToken);
        if (subtask is null) return false;
        subtask.IsCompleted = isCompleted;
        await subtaskRepository.SaveChangesAsync(cancellationToken);
        await activityLogService.LogAsync(projectId, userId, isCompleted ? "Completed a subtask" : "Reopened a subtask", subtask.Title, cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int teamId, int projectId, int taskId, int subtaskId, string userId, CancellationToken cancellationToken = default)
    {
        if (!await CanAccessAsync(teamId, projectId, taskId, userId, cancellationToken)) return false;
        Subtask? subtask = await subtaskRepository.GetAllAttached()
            .SingleOrDefaultAsync(item => item.Id == subtaskId && item.TaskItemId == taskId, cancellationToken);
        if (subtask is null) return false;
        subtaskRepository.Remove(subtask);
        await subtaskRepository.SaveChangesAsync(cancellationToken);
        return true;
    }

    private Task<bool> CanAccessAsync(int teamId, int projectId, int taskId, string userId, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        return taskRepository.GetAllAttached().AsNoTracking()
            .AnyAsync(task => task.Id == taskId && task.ProjectId == projectId && task.Project.TeamId == teamId
                && task.Project.Team.Members.Any(member => member.UserId == userId), cancellationToken);
    }
}
