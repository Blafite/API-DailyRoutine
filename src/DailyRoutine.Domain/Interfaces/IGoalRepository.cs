using DailyRoutine.Domain.Entities;

namespace DailyRoutine.Domain.Interfaces;

public interface IGoalRepository : IRepository<Goal>
{
    Task<IEnumerable<Goal>> GetByUserIdAsync(Guid userId);
    Task<Goal?> GetByIdWithRelationsAsync(Guid id);
}
