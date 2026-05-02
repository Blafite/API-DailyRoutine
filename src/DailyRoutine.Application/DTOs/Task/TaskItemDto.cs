using DailyRoutine.Domain.Enums;

namespace DailyRoutine.Application.DTOs.Task;

public class TaskItemDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TaskPriority Priority { get; set; }
    public TaskImpact Impact { get; set; }
    public TaskItemStatus Status { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime? CompletedAt { get; set; }
    public double PriorityScore { get; set; }
    public Guid? ProjectId { get; set; }
    public Guid? GoalId { get; set; }
    public DateTime CreatedAt { get; set; }
}
