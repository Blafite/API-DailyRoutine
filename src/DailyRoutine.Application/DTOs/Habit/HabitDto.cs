using DailyRoutine.Domain.Enums;

namespace DailyRoutine.Application.DTOs.Habit;

public class HabitDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public HabitFrequency Frequency { get; set; }
    public bool IsActive { get; set; }
    public int TotalLogs { get; set; }
    public DateTime? LastCompleted { get; set; }
    public DateTime CreatedAt { get; set; }
}
