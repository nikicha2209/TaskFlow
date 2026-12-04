using TaskFlow.Data.Models;
using TaskFlow.Data.Repository.Interfaces;

namespace TaskFlow.Data.Repository;

public class ActivityLogRepository(ApplicationDbContext dbContext) : IActivityLogRepository
{
    public IQueryable<ActivityLog> GetAllAttached() => dbContext.ActivityLogs;

    public Task AddAsync(ActivityLog activityLog, CancellationToken cancellationToken = default) =>
        dbContext.ActivityLogs.AddAsync(activityLog, cancellationToken).AsTask();

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        dbContext.SaveChangesAsync(cancellationToken);
}
