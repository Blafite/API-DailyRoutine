using DailyRoutine.Domain.Enums;

namespace DailyRoutine.Application.DTOs.Goal;

public class UpdateGoalRequest
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public DateTime? TargetDate { get; set; }
    public GoalStatus? Status { get; set; }
}
