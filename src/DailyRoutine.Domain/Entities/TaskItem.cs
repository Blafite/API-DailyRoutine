using DailyRoutine.Domain.Enums;

namespace DailyRoutine.Domain.Entities;

public class TaskItem : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public TaskImpact Impact { get; set; } = TaskImpact.Medium;
    public TaskItemStatus Status { get; set; } = TaskItemStatus.Todo;
    public DateTime? DueDate { get; set; }
    public DateTime? CompletedAt { get; set; }

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public Guid? ProjectId { get; set; }
    public Project? Project { get; set; }

    public Guid? GoalId { get; set; }
    public Goal? Goal { get; set; }

    public double CalculatePriorityScore()
    {
        double impactScore = (int)Impact * 3.0;
        double priorityScore = (int)Priority * 2.0;
        double deadlineScore = CalculateDeadlineScore();
        return impactScore + priorityScore + deadlineScore;
    }

    private double CalculateDeadlineScore()
    {
        if (DueDate is null) return 0;

        var daysUntilDue = (DueDate.Value.Date - DateTime.UtcNow.Date).TotalDays;

        return daysUntilDue switch
        {
            < 0 => 5,   // overdue
            0 => 4,     // today
            <= 7 => 3,  // this week
            <= 30 => 2, // this month
            _ => 1      // later
        };
    }
}
