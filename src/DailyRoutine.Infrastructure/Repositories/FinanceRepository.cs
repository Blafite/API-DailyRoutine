using DailyRoutine.Domain.Entities;
using DailyRoutine.Domain.Interfaces;
using DailyRoutine.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DailyRoutine.Infrastructure.Repositories;

public class FinanceRepository : Repository<FinanceEntry>, IFinanceRepository
{
    public FinanceRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<FinanceEntry>> GetByUserIdAsync(Guid userId)
    {
        return await DbSet.Where(f => f.UserId == userId).ToListAsync();
    }

    public async Task<IEnumerable<FinanceEntry>> GetByUserIdAndMonthAsync(Guid userId, int year, int month)
    {
        return await DbSet
            .Where(f => f.UserId == userId && f.Date.Year == year && f.Date.Month == month)
            .ToListAsync();
    }
}
