using TaskFlow.Data.Models;

namespace TaskFlow.Data.Repository.Interfaces;

public interface IActivityLogRepository
{
    IQueryable<ActivityLog> GetAllAttached();
    Task AddAsync(ActivityLog activityLog, CancellationToken cancellationToken = default);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
