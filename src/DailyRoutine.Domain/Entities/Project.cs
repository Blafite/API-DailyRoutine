using DailyRoutine.Domain.Enums;

namespace DailyRoutine.Domain.Entities;

public class Project : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public ProjectStatus Status { get; set; } = ProjectStatus.NotStarted;
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public Guid? GoalId { get; set; }
    public Goal? Goal { get; set; }

    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();

    public decimal CalculateProgress()
    {
        if (Tasks.Count == 0) return 0;
        var completedTasks = Tasks.Count(t => t.Status == TaskItemStatus.Done);
        return Math.Round((decimal)completedTasks / Tasks.Count * 100, 2);
    }
}
