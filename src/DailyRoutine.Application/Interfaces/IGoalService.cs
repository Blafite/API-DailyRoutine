using DailyRoutine.Application.DTOs.Goal;

namespace DailyRoutine.Application.Interfaces;

public interface IGoalService
{
    Task<IEnumerable<GoalDto>> GetAllByUserAsync(Guid userId);
    Task<GoalDto?> GetByIdAsync(Guid id, Guid userId);
    Task<GoalDto> CreateAsync(CreateGoalRequest request, Guid userId);
    Task<GoalDto?> UpdateAsync(Guid id, UpdateGoalRequest request, Guid userId);
    Task<bool> DeleteAsync(Guid id, Guid userId);
}
