using TaskFlow.Data.Models;
using TaskFlow.Data.Repository.Interfaces;

namespace TaskFlow.Data.Repository;

public class SubtaskRepository(ApplicationDbContext dbContext) : ISubtaskRepository
{
    public IQueryable<Subtask> GetAllAttached() => dbContext.Subtasks;
    public async Task AddAsync(Subtask subtask, CancellationToken cancellationToken = default) => await dbContext.Subtasks.AddAsync(subtask, cancellationToken);
    public void Remove(Subtask subtask) => dbContext.Subtasks.Remove(subtask);
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) => dbContext.SaveChangesAsync(cancellationToken);
}
