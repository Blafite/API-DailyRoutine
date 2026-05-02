using DailyRoutine.Domain.Enums;

namespace DailyRoutine.Domain.Entities;

public class FinanceEntry : BaseEntity
{
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public FinanceType Type { get; set; }
    public string Category { get; set; } = string.Empty;
    public DateTime Date { get; set; }

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
}
