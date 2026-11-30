using TaskFlow.Data.Models;

namespace TaskFlow.Data.Repository.Interfaces;

public interface ISubtaskRepository
{
    IQueryable<Subtask> GetAllAttached();
    Task AddAsync(Subtask subtask, CancellationToken cancellationToken = default);
    void Remove(Subtask subtask);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
