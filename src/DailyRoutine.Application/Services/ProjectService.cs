using DailyRoutine.Application.DTOs.Project;
using DailyRoutine.Application.Interfaces;
using DailyRoutine.Domain.Entities;
using DailyRoutine.Domain.Interfaces;

namespace DailyRoutine.Application.Services;

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepository;

    public ProjectService(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task<IEnumerable<ProjectDto>> GetAllByUserAsync(Guid userId)
    {
        var projects = await _projectRepository.GetByUserIdAsync(userId);
        return projects.Select(MapToDto);
    }

    public async Task<ProjectDto?> GetByIdAsync(Guid id, Guid userId)
    {
        var project = await _projectRepository.GetByIdWithTasksAsync(id);
        if (project is null || project.UserId != userId) return null;
        return MapToDto(project);
    }

    public async Task<ProjectDto> CreateAsync(CreateProjectRequest request, Guid userId)
    {
        var project = new Project
        {
            Name = request.Name,
            Description = request.Description,
            Status = request.Status,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            GoalId = request.GoalId,
            UserId = userId
        };

        await _projectRepository.AddAsync(project);
        await _projectRepository.SaveChangesAsync();
        return MapToDto(project);
    }

    public async Task<ProjectDto?> UpdateAsync(Guid id, UpdateProjectRequest request, Guid userId)
    {
        var project = await _projectRepository.GetByIdWithTasksAsync(id);
        if (project is null || project.UserId != userId) return null;

        if (request.Name is not null) project.Name = request.Name;
        if (request.Description is not null) project.Description = request.Description;
        if (request.Status.HasValue) project.Status = request.Status.Value;
        if (request.StartDate.HasValue) project.StartDate = request.StartDate.Value;
        if (request.EndDate.HasValue) project.EndDate = request.EndDate.Value;
        if (request.GoalId.HasValue) project.GoalId = request.GoalId.Value;

        project.UpdatedAt = DateTime.UtcNow;
        _projectRepository.Update(project);
        await _projectRepository.SaveChangesAsync();
        return MapToDto(project);
    }

    public async Task<bool> DeleteAsync(Guid id, Guid userId)
    {
        var project = await _projectRepository.GetByIdAsync(id);
        if (project is null || project.UserId != userId) return false;

        _projectRepository.Remove(project);
        await _projectRepository.SaveChangesAsync();
        return true;
    }

    private static ProjectDto MapToDto(Project project)
    {
        return new ProjectDto
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            Status = project.Status,
            StartDate = project.StartDate,
            EndDate = project.EndDate,
            Progress = project.CalculateProgress(),
            GoalId = project.GoalId,
            TaskCount = project.Tasks.Count,
            CreatedAt = project.CreatedAt
        };
    }
}
