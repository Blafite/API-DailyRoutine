using System.ComponentModel.DataAnnotations;
using DailyRoutine.Domain.Enums;

namespace DailyRoutine.Application.DTOs.Habit;

public class CreateHabitRequest
{
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }
    public HabitFrequency Frequency { get; set; } = HabitFrequency.Daily;
}
