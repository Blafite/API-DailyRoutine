using DailyRoutine.Domain.Entities;
using DailyRoutine.Domain.Interfaces;
using DailyRoutine.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DailyRoutine.Infrastructure.Repositories;

public class HabitRepository : Repository<Habit>, IHabitRepository
{
    public HabitRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<Habit>> GetByUserIdAsync(Guid userId)
    {
        return await DbSet
            .Include(h => h.Logs)
            .Where(h => h.UserId == userId)
            .ToListAsync();
    }

    public async Task<Habit?> GetByIdWithLogsAsync(Guid id)
    {
        return await DbSet
            .Include(h => h.Logs)
            .FirstOrDefaultAsync(h => h.Id == id);
    }
}
