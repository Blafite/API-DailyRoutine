using DailyRoutine.Domain.Enums;

namespace DailyRoutine.Domain.Entities;

public class Goal : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime? TargetDate { get; set; }
    public GoalStatus Status { get; set; } = GoalStatus.NotStarted;

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
    public ICollection<Project> Projects { get; set; } = new List<Project>();

    public decimal CalculateProgress()
    {
        var scores = new List<decimal>();

        if (Tasks.Count > 0)
        {
            var completedTasks = Tasks.Count(t => t.Status == TaskItemStatus.Done);
            scores.Add((decimal)completedTasks / Tasks.Count * 100);
        }

        if (Projects.Count > 0)
        {
            var avgProjectProgress = Projects.Average(p => p.CalculateProgress());
            scores.Add(avgProjectProgress);
        }

        if (scores.Count == 0) return 0;
        return Math.Round(scores.Average(), 2);
    }
}
