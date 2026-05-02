namespace DailyRoutine.Application.DTOs.Habit;

public class HabitLogDto
{
    public Guid Id { get; set; }
    public DateTime CompletedAt { get; set; }
    public string? Notes { get; set; }
}

public class CreateHabitLogRequest
{
    public string? Notes { get; set; }
}
