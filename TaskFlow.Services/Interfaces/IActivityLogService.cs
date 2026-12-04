namespace TaskFlow.Services.Interfaces;

public interface IActivityLogService
{
    Task LogAsync(int projectId, string userId, string action, string? details = null, CancellationToken cancellationToken = default);
}
