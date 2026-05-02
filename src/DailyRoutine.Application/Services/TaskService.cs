using DailyRoutine.Application.DTOs.Task;
using DailyRoutine.Application.Interfaces;
using DailyRoutine.Domain.Entities;
using DailyRoutine.Domain.Enums;
using DailyRoutine.Domain.Interfaces;

namespace DailyRoutine.Application.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;

    public TaskService(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task<IEnumerable<TaskItemDto>> GetAllByUserAsync(Guid userId)
    {
        var tasks = await _taskRepository.GetByUserIdAsync(userId);
        return tasks.Select(MapToDto).OrderByDescending(t => t.PriorityScore);
    }

    public async Task<TaskItemDto?> GetByIdAsync(Guid id, Guid userId)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        if (task is null || task.UserId != userId) return null;
        return MapToDto(task);
    }

    public async Task<TaskItemDto> CreateAsync(CreateTaskRequest request, Guid userId)
    {
        var task = new TaskItem
        {
            Title = request.Title,
            Description = request.Description,
            Priority = request.Priority,
            Impact = request.Impact,
            DueDate = request.DueDate,
            ProjectId = request.ProjectId,
            GoalId = request.GoalId,
            UserId = userId
        };

        await _taskRepository.AddAsync(task);
        await _taskRepository.SaveChangesAsync();
        return MapToDto(task);
    }

    public async Task<TaskItemDto?> UpdateAsync(Guid id, UpdateTaskRequest request, Guid userId)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        if (task is null || task.UserId != userId) return null;

        if (request.Title is not null) task.Title = request.Title;
        if (request.Description is not null) task.Description = request.Description;
        if (request.Priority.HasValue) task.Priority = request.Priority.Value;
        if (request.Impact.HasValue) task.Impact = request.Impact.Value;
        if (request.DueDate.HasValue) task.DueDate = request.DueDate.Value;
        if (request.ProjectId.HasValue) task.ProjectId = request.ProjectId.Value;
        if (request.GoalId.HasValue) task.GoalId = request.GoalId.Value;

        if (request.Status.HasValue)
        {
            task.Status = request.Status.Value;
            if (request.Status.Value == TaskItemStatus.Done)
                task.CompletedAt = DateTime.UtcNow;
        }

        task.UpdatedAt = DateTime.UtcNow;
        _taskRepository.Update(task);
        await _taskRepository.SaveChangesAsync();
        return MapToDto(task);
    }

    public async Task<bool> DeleteAsync(Guid id, Guid userId)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        if (task is null || task.UserId != userId) return false;

        _taskRepository.Remove(task);
        await _taskRepository.SaveChangesAsync();
        return true;
    }

    private static TaskItemDto MapToDto(TaskItem task)
    {
        return new TaskItemDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Priority = task.Priority,
            Impact = task.Impact,
            Status = task.Status,
            DueDate = task.DueDate,
            CompletedAt = task.CompletedAt,
            PriorityScore = task.CalculatePriorityScore(),
            ProjectId = task.ProjectId,
            GoalId = task.GoalId,
            CreatedAt = task.CreatedAt
        };
    }
}
