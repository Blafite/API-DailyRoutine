using DailyRoutine.Domain.Enums;

namespace DailyRoutine.Application.DTOs.Project;

public class UpdateProjectRequest
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public ProjectStatus? Status { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public Guid? GoalId { get; set; }
}
