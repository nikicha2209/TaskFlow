using TaskFlow.Web.ViewModels.Tasks;

namespace TaskFlow.Services.Interfaces;

public interface ISubtaskService
{
    Task<bool> AddAsync(int teamId, int projectId, int taskId, string userId, SubtaskCreateInputModel input, CancellationToken cancellationToken = default);
    Task<bool> SetCompletionAsync(int teamId, int projectId, int taskId, int subtaskId, string userId, bool isCompleted, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int teamId, int projectId, int taskId, int subtaskId, string userId, CancellationToken cancellationToken = default);
}
