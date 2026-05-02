using DailyRoutine.Domain.Enums;

namespace DailyRoutine.Application.DTOs.Finance;

public class FinanceEntryDto
{
    public Guid Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public FinanceType Type { get; set; }
    public string Category { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public DateTime CreatedAt { get; set; }
}
