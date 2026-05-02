using DailyRoutine.Domain.Entities;

namespace DailyRoutine.Domain.Interfaces;

public interface IProjectRepository : IRepository<Project>
{
    Task<IEnumerable<Project>> GetByUserIdAsync(Guid userId);
    Task<Project?> GetByIdWithTasksAsync(Guid id);
}
