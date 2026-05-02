using DailyRoutine.Domain.Enums;

namespace DailyRoutine.Application.DTOs.Task;

public class UpdateTaskRequest
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public TaskPriority? Priority { get; set; }
    public TaskImpact? Impact { get; set; }
    public TaskItemStatus? Status { get; set; }
    public DateTime? DueDate { get; set; }
    public Guid? ProjectId { get; set; }
    public Guid? GoalId { get; set; }
}
