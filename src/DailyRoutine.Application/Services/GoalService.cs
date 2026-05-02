using DailyRoutine.Application.DTOs.Goal;
using DailyRoutine.Application.Interfaces;
using DailyRoutine.Domain.Entities;
using DailyRoutine.Domain.Interfaces;

namespace DailyRoutine.Application.Services;

public class GoalService : IGoalService
{
    private readonly IGoalRepository _goalRepository;

    public GoalService(IGoalRepository goalRepository)
    {
        _goalRepository = goalRepository;
    }

    public async Task<IEnumerable<GoalDto>> GetAllByUserAsync(Guid userId)
    {
        var goals = await _goalRepository.GetByUserIdAsync(userId);
        return goals.Select(MapToDto);
    }

    public async Task<GoalDto?> GetByIdAsync(Guid id, Guid userId)
    {
        var goal = await _goalRepository.GetByIdWithRelationsAsync(id);
        if (goal is null || goal.UserId != userId) return null;
        return MapToDto(goal);
    }

    public async Task<GoalDto> CreateAsync(CreateGoalRequest request, Guid userId)
    {
        var goal = new Goal
        {
            Title = request.Title,
            Description = request.Description,
            TargetDate = request.TargetDate,
            UserId = userId
        };

        await _goalRepository.AddAsync(goal);
        await _goalRepository.SaveChangesAsync();
        return MapToDto(goal);
    }

    public async Task<GoalDto?> UpdateAsync(Guid id, UpdateGoalRequest request, Guid userId)
    {
        var goal = await _goalRepository.GetByIdWithRelationsAsync(id);
        if (goal is null || goal.UserId != userId) return null;

        if (request.Title is not null) goal.Title = request.Title;
        if (request.Description is not null) goal.Description = request.Description;
        if (request.TargetDate.HasValue) goal.TargetDate = request.TargetDate.Value;
        if (request.Status.HasValue) goal.Status = request.Status.Value;

        goal.UpdatedAt = DateTime.UtcNow;
        _goalRepository.Update(goal);
        await _goalRepository.SaveChangesAsync();
        return MapToDto(goal);
    }

    public async Task<bool> DeleteAsync(Guid id, Guid userId)
    {
        var goal = await _goalRepository.GetByIdAsync(id);
        if (goal is null || goal.UserId != userId) return false;

        _goalRepository.Remove(goal);
        await _goalRepository.SaveChangesAsync();
        return true;
    }

    private static GoalDto MapToDto(Goal goal)
    {
        return new GoalDto
        {
            Id = goal.Id,
            Title = goal.Title,
            Description = goal.Description,
            TargetDate = goal.TargetDate,
            Status = goal.Status,
            Progress = goal.CalculateProgress(),
            TaskCount = goal.Tasks.Count,
            ProjectCount = goal.Projects.Count,
            CreatedAt = goal.CreatedAt
        };
    }
}
