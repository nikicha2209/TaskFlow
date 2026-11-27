using TaskFlow.Web.ViewModels.Tasks;

namespace TaskFlow.Services.Interfaces;

public interface ITaskService
{
    Task<bool> CanAccessProjectAsync(
        int teamId,
        int projectId,
        string userId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<TaskAssigneeViewModel>> GetAssignableMembersAsync(
        int teamId,
        int projectId,
        string userId,
        CancellationToken cancellationToken = default);

    Task<int?> CreateTaskAsync(
        int teamId,
        int projectId,
        string creatorId,
        TaskCreateInputModel inputModel,
        CancellationToken cancellationToken = default);

    Task<TaskCreateInputModel?> GetTaskForEditAsync(int teamId, int projectId, int taskId, string userId, CancellationToken cancellationToken = default);

    Task<bool> UpdateTaskAsync(int teamId, int projectId, int taskId, string userId, TaskCreateInputModel inputModel, CancellationToken cancellationToken = default);

    Task<bool> CanDeleteTaskAsync(int teamId, int projectId, int taskId, string userId, CancellationToken cancellationToken = default);

    Task<bool> DeleteTaskAsync(int teamId, int projectId, int taskId, string userId, CancellationToken cancellationToken = default);
}
