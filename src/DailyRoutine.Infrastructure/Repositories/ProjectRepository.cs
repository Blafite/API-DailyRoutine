using DailyRoutine.Domain.Entities;
using DailyRoutine.Domain.Interfaces;
using DailyRoutine.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DailyRoutine.Infrastructure.Repositories;

public class ProjectRepository : Repository<Project>, IProjectRepository
{
    public ProjectRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<Project>> GetByUserIdAsync(Guid userId)
    {
        return await DbSet
            .Include(p => p.Tasks)
            .Where(p => p.UserId == userId)
            .ToListAsync();
    }

    public async Task<Project?> GetByIdWithTasksAsync(Guid id)
    {
        return await DbSet
            .Include(p => p.Tasks)
            .FirstOrDefaultAsync(p => p.Id == id);
    }
}
