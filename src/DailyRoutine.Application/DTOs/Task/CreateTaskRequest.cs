using System.ComponentModel.DataAnnotations;
using DailyRoutine.Domain.Enums;

namespace DailyRoutine.Application.DTOs.Task;

public class CreateTaskRequest
{
    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public TaskImpact Impact { get; set; } = TaskImpact.Medium;
    public DateTime? DueDate { get; set; }
    public Guid? ProjectId { get; set; }
    public Guid? GoalId { get; set; }
}
