using DailyRoutine.Domain.Enums;

namespace DailyRoutine.Application.DTOs.Habit;

public class UpdateHabitRequest
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public HabitFrequency? Frequency { get; set; }
    public bool? IsActive { get; set; }
}
