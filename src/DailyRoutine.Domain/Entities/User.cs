namespace DailyRoutine.Domain.Entities;

public class User : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;

    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
    public ICollection<Project> Projects { get; set; } = new List<Project>();
    public ICollection<Goal> Goals { get; set; } = new List<Goal>();
    public ICollection<FinanceEntry> FinanceEntries { get; set; } = new List<FinanceEntry>();
    public ICollection<Habit> Habits { get; set; } = new List<Habit>();
}
