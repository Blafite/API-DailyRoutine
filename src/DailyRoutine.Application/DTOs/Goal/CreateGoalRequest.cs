using System.ComponentModel.DataAnnotations;

namespace DailyRoutine.Application.DTOs.Goal;

public class CreateGoalRequest
{
    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }
    public DateTime? TargetDate { get; set; }
}
