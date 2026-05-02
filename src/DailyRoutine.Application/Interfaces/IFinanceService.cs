using DailyRoutine.Application.DTOs.Finance;

namespace DailyRoutine.Application.Interfaces;

public interface IFinanceService
{
    Task<IEnumerable<FinanceEntryDto>> GetAllByUserAsync(Guid userId);
    Task<FinanceEntryDto?> GetByIdAsync(Guid id, Guid userId);
    Task<FinanceEntryDto> CreateAsync(CreateFinanceEntryRequest request, Guid userId);
    Task<FinanceEntryDto?> UpdateAsync(Guid id, UpdateFinanceEntryRequest request, Guid userId);
    Task<bool> DeleteAsync(Guid id, Guid userId);
    Task<FinanceSummaryDto> GetMonthlySummaryAsync(Guid userId, int year, int month);
}
