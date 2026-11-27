using TaskFlow.Data.Models;

namespace TaskFlow.Data.Repository.Interfaces;

public interface ITaskRepository
{
    IQueryable<TaskItem> GetAllAttached();

    Task AddAsync(TaskItem task, CancellationToken cancellationToken = default);

    void Remove(TaskItem task);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
