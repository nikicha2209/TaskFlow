using TaskFlow.Data.Models;
using TaskFlow.Data.Repository.Interfaces;

namespace TaskFlow.Data.Repository;

public class TaskRepository(ApplicationDbContext dbContext) : ITaskRepository
{
    public IQueryable<TaskItem> GetAllAttached() => dbContext.Tasks;

    public async Task AddAsync(TaskItem task, CancellationToken cancellationToken = default)
    {
        await dbContext.Tasks.AddAsync(task, cancellationToken);
    }

    public void Remove(TaskItem task) => dbContext.Tasks.Remove(task);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return dbContext.SaveChangesAsync(cancellationToken);
    }
}
