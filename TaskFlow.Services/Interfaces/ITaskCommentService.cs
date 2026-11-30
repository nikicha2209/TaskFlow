using TaskFlow.Web.ViewModels.Tasks;

namespace TaskFlow.Services.Interfaces;

public interface ITaskCommentService
{
    Task<TaskDetailsViewModel?> GetTaskDetailsAsync(int teamId, int projectId, int taskId, string userId, CancellationToken cancellationToken = default);
    Task<bool> AddCommentAsync(int teamId, int projectId, int taskId, string userId, CommentCreateInputModel inputModel, CancellationToken cancellationToken = default);
}
