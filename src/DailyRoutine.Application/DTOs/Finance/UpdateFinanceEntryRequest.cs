using DailyRoutine.Domain.Enums;

namespace DailyRoutine.Application.DTOs.Finance;

public class UpdateFinanceEntryRequest
{
    public string? Description { get; set; }
    public decimal? Amount { get; set; }
    public FinanceType? Type { get; set; }
    public string? Category { get; set; }
    public DateTime? Date { get; set; }
}
