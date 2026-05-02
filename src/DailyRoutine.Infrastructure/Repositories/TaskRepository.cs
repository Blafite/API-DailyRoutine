using DailyRoutine.Domain.Entities;
using DailyRoutine.Domain.Interfaces;
using DailyRoutine.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DailyRoutine.Infrastructure.Repositories;

public class TaskRepository : Repository<TaskItem>, ITaskRepository
{
    public TaskRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<TaskItem>> GetByUserIdAsync(Guid userId)
    {
        return await DbSet.Where(t => t.UserId == userId).ToListAsync();
    }

    public async Task<IEnumerable<TaskItem>> GetByProjectIdAsync(Guid projectId)
    {
        return await DbSet.Where(t => t.ProjectId == projectId).ToListAsync();
    }

    public async Task<IEnumerable<TaskItem>> GetByGoalIdAsync(Guid goalId)
    {
        return await DbSet.Where(t => t.GoalId == goalId).ToListAsync();
    }
}
