using DailyRoutine.Domain.Enums;

namespace DailyRoutine.Domain.Entities;

public class Habit : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public HabitFrequency Frequency { get; set; } = HabitFrequency.Daily;
    public bool IsActive { get; set; } = true;

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public ICollection<HabitLog> Logs { get; set; } = new List<HabitLog>();
}
