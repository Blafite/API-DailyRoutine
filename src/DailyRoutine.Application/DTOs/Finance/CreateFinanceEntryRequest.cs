using System.ComponentModel.DataAnnotations;
using DailyRoutine.Domain.Enums;

namespace DailyRoutine.Application.DTOs.Finance;

public class CreateFinanceEntryRequest
{
    [Required]
    [StringLength(200)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [Range(0.01, double.MaxValue)]
    public decimal Amount { get; set; }

    [Required]
    public FinanceType Type { get; set; }

    [Required]
    [StringLength(100)]
    public string Category { get; set; } = string.Empty;

    [Required]
    public DateTime Date { get; set; }
}
