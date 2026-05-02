using DailyRoutine.Domain.Entities;

namespace DailyRoutine.Domain.Interfaces;

public interface IFinanceRepository : IRepository<FinanceEntry>
{
    Task<IEnumerable<FinanceEntry>> GetByUserIdAsync(Guid userId);
    Task<IEnumerable<FinanceEntry>> GetByUserIdAndMonthAsync(Guid userId, int year, int month);
}
