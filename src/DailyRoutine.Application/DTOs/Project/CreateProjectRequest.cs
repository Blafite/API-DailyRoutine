using System.ComponentModel.DataAnnotations;
using DailyRoutine.Domain.Enums;

namespace DailyRoutine.Application.DTOs.Project;

public class CreateProjectRequest
{
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }
    public ProjectStatus Status { get; set; } = ProjectStatus.NotStarted;
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public Guid? GoalId { get; set; }
}
