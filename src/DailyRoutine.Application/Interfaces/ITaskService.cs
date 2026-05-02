using DailyRoutine.Application.DTOs.Task;

namespace DailyRoutine.Application.Interfaces;

public interface ITaskService
{
    Task<IEnumerable<TaskItemDto>> GetAllByUserAsync(Guid userId);
    Task<TaskItemDto?> GetByIdAsync(Guid id, Guid userId);
    Task<TaskItemDto> CreateAsync(CreateTaskRequest request, Guid userId);
    Task<TaskItemDto?> UpdateAsync(Guid id, UpdateTaskRequest request, Guid userId);
    Task<bool> DeleteAsync(Guid id, Guid userId);
}
