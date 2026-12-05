using Microsoft.EntityFrameworkCore;
using TaskFlow.Data.Models;
using TaskFlow.Data.Repository.Interfaces;
using TaskFlow.Services.Interfaces;
using TaskFlow.Web.ViewModels.Tasks;

namespace TaskFlow.Services;

public class TaskCommentService(ITaskRepository taskRepository, ICommentRepository commentRepository, IActivityLogService activityLogService) : ITaskCommentService
{
    public async Task<TaskDetailsViewModel?> GetTaskDetailsAsync(int teamId, int projectId, int taskId, string userId, CancellationToken cancellationToken = default)
    {
        return await taskRepository.GetAllAttached().AsNoTracking()
            .Where(task => task.Id == taskId && task.ProjectId == projectId && task.Project.TeamId == teamId
                && task.Project.Team.Members.Any(member => member.UserId == userId))
            .Select(task => new TaskDetailsViewModel
            {
                Id = task.Id, TeamId = teamId, ProjectId = projectId, ProjectName = task.Project.Name,
                Title = task.Title, Description = task.Description, Status = task.Status, Priority = task.Priority,
                DueDate = task.DueDate,
                AssigneeName = task.Assignee == null ? null : task.Assignee.FirstName + " " + task.Assignee.LastName,
                Comments = task.Comments.OrderBy(comment => comment.CreatedOn).Select(comment => new CommentListItemViewModel
                {
                    AuthorName = comment.Author.FirstName + " " + comment.Author.LastName,
                    Content = comment.Content, CreatedOn = comment.CreatedOn
                }).ToArray(),
                Subtasks = task.Subtasks.OrderBy(subtask => subtask.IsCompleted).ThenBy(subtask => subtask.CreatedOn)
                    .Select(subtask => new SubtaskListItemViewModel
                    {
                        Id = subtask.Id, Title = subtask.Title, Description = subtask.Description, IsCompleted = subtask.IsCompleted
                    }).ToArray()
            }).SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> AddCommentAsync(int teamId, int projectId, int taskId, string userId, CommentCreateInputModel inputModel, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(inputModel.Content)) return false;
        bool canAccess = await taskRepository.GetAllAttached().AsNoTracking()
            .AnyAsync(task => task.Id == taskId && task.ProjectId == projectId && task.Project.TeamId == teamId
                && task.Project.Team.Members.Any(member => member.UserId == userId), cancellationToken);
        if (!canAccess) return false;

        await commentRepository.AddAsync(new Comment
        {
            TaskItemId = taskId, AuthorId = userId, Content = inputModel.Content.Trim()
        }, cancellationToken);
        await commentRepository.SaveChangesAsync(cancellationToken);
        await activityLogService.LogAsync(projectId, userId, "Added a comment", "Task #" + taskId, cancellationToken);
        return true;
    }
}
