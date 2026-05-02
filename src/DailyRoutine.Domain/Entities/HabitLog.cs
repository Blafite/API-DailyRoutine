namespace DailyRoutine.Domain.Entities;

public class HabitLog : BaseEntity
{
    public DateTime CompletedAt { get; set; } = DateTime.UtcNow;
    public string? Notes { get; set; }

    public Guid HabitId { get; set; }
    public Habit Habit { get; set; } = null!;
}
