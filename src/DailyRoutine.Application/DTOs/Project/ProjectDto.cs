using DailyRoutine.Domain.Enums;

namespace DailyRoutine.Application.DTOs.Project;

public class ProjectDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public ProjectStatus Status { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal Progress { get; set; }
    public Guid? GoalId { get; set; }
    public int TaskCount { get; set; }
    public DateTime CreatedAt { get; set; }
}
