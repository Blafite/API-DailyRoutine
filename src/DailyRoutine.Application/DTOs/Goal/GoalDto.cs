using DailyRoutine.Domain.Enums;

namespace DailyRoutine.Application.DTOs.Goal;

public class GoalDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime? TargetDate { get; set; }
    public GoalStatus Status { get; set; }
    public decimal Progress { get; set; }
    public int TaskCount { get; set; }
    public int ProjectCount { get; set; }
    public DateTime CreatedAt { get; set; }
}
