using DailyRoutine.Domain.Entities;
using DailyRoutine.Domain.Interfaces;
using DailyRoutine.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DailyRoutine.Infrastructure.Repositories;

public class GoalRepository : Repository<Goal>, IGoalRepository
{
    public GoalRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<Goal>> GetByUserIdAsync(Guid userId)
    {
        return await DbSet
            .Include(g => g.Tasks)
            .Include(g => g.Projects)
                .ThenInclude(p => p.Tasks)
            .Where(g => g.UserId == userId)
            .ToListAsync();
    }

    public async Task<Goal?> GetByIdWithRelationsAsync(Guid id)
    {
        return await DbSet
            .Include(g => g.Tasks)
            .Include(g => g.Projects)
                .ThenInclude(p => p.Tasks)
            .FirstOrDefaultAsync(g => g.Id == id);
    }
}
