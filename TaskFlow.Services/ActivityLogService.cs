using TaskFlow.Data.Models;
using TaskFlow.Data.Repository.Interfaces;
using TaskFlow.Services.Interfaces;

namespace TaskFlow.Services;

public class ActivityLogService(IActivityLogRepository activityLogRepository) : IActivityLogService
{
    public async Task LogAsync(int projectId, string userId, string action, string? details = null, CancellationToken cancellationToken = default)
    {
        await activityLogRepository.AddAsync(new ActivityLog
        {
            ProjectId = projectId,
            UserId = userId,
            Action = action,
            Details = details
        }, cancellationToken);
        await activityLogRepository.SaveChangesAsync(cancellationToken);
    }
}
