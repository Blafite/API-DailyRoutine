using DailyRoutine.Application.DTOs.Finance;
using DailyRoutine.Application.Interfaces;
using DailyRoutine.Domain.Entities;
using DailyRoutine.Domain.Enums;
using DailyRoutine.Domain.Interfaces;

namespace DailyRoutine.Application.Services;

public class FinanceService : IFinanceService
{
    private readonly IFinanceRepository _financeRepository;

    public FinanceService(IFinanceRepository financeRepository)
    {
        _financeRepository = financeRepository;
    }

    public async Task<IEnumerable<FinanceEntryDto>> GetAllByUserAsync(Guid userId)
    {
        var entries = await _financeRepository.GetByUserIdAsync(userId);
        return entries.Select(MapToDto).OrderByDescending(e => e.Date);
    }

    public async Task<FinanceEntryDto?> GetByIdAsync(Guid id, Guid userId)
    {
        var entry = await _financeRepository.GetByIdAsync(id);
        if (entry is null || entry.UserId != userId) return null;
        return MapToDto(entry);
    }

    public async Task<FinanceEntryDto> CreateAsync(CreateFinanceEntryRequest request, Guid userId)
    {
        var entry = new FinanceEntry
        {
            Description = request.Description,
            Amount = request.Amount,
            Type = request.Type,
            Category = request.Category,
            Date = request.Date,
            UserId = userId
        };

        await _financeRepository.AddAsync(entry);
        await _financeRepository.SaveChangesAsync();
        return MapToDto(entry);
    }

    public async Task<FinanceEntryDto?> UpdateAsync(Guid id, UpdateFinanceEntryRequest request, Guid userId)
    {
        var entry = await _financeRepository.GetByIdAsync(id);
        if (entry is null || entry.UserId != userId) return null;

        if (request.Description is not null) entry.Description = request.Description;
        if (request.Amount.HasValue) entry.Amount = request.Amount.Value;
        if (request.Type.HasValue) entry.Type = request.Type.Value;
        if (request.Category is not null) entry.Category = request.Category;
        if (request.Date.HasValue) entry.Date = request.Date.Value;

        entry.UpdatedAt = DateTime.UtcNow;
        _financeRepository.Update(entry);
        await _financeRepository.SaveChangesAsync();
        return MapToDto(entry);
    }

    public async Task<bool> DeleteAsync(Guid id, Guid userId)
    {
        var entry = await _financeRepository.GetByIdAsync(id);
        if (entry is null || entry.UserId != userId) return false;

        _financeRepository.Remove(entry);
        await _financeRepository.SaveChangesAsync();
        return true;
    }

    public async Task<FinanceSummaryDto> GetMonthlySummaryAsync(Guid userId, int year, int month)
    {
        var entries = await _financeRepository.GetByUserIdAndMonthAsync(userId, year, month);
        var entryList = entries.ToList();

        var totalIncome = entryList.Where(e => e.Type == FinanceType.Income).Sum(e => e.Amount);
        var totalExpenses = entryList.Where(e => e.Type == FinanceType.Expense).Sum(e => e.Amount);

        var byCategory = entryList
            .GroupBy(e => e.Category)
            .Select(g => new CategorySummary
            {
                Category = g.Key,
                TotalAmount = g.Sum(e => e.Type == FinanceType.Income ? e.Amount : -e.Amount),
                Count = g.Count()
            })
            .OrderByDescending(c => Math.Abs(c.TotalAmount))
            .ToList();

        return new FinanceSummaryDto
        {
            Year = year,
            Month = month,
            TotalIncome = totalIncome,
            TotalExpenses = totalExpenses,
            Balance = totalIncome - totalExpenses,
            ByCategory = byCategory
        };
    }

    private static FinanceEntryDto MapToDto(FinanceEntry entry)
    {
        return new FinanceEntryDto
        {
            Id = entry.Id,
            Description = entry.Description,
            Amount = entry.Amount,
            Type = entry.Type,
            Category = entry.Category,
            Date = entry.Date,
            CreatedAt = entry.CreatedAt
        };
    }
}
