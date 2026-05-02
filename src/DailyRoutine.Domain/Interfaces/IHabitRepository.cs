using DailyRoutine.Domain.Entities;

namespace DailyRoutine.Domain.Interfaces;

public interface IHabitRepository : IRepository<Habit>
{
    Task<IEnumerable<Habit>> GetByUserIdAsync(Guid userId);
    Task<Habit?> GetByIdWithLogsAsync(Guid id);
}
