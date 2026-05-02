using DailyRoutine.Application.DTOs.Project;

namespace DailyRoutine.Application.Interfaces;

public interface IProjectService
{
    Task<IEnumerable<ProjectDto>> GetAllByUserAsync(Guid userId);
    Task<ProjectDto?> GetByIdAsync(Guid id, Guid userId);
    Task<ProjectDto> CreateAsync(CreateProjectRequest request, Guid userId);
    Task<ProjectDto?> UpdateAsync(Guid id, UpdateProjectRequest request, Guid userId);
    Task<bool> DeleteAsync(Guid id, Guid userId);
}
