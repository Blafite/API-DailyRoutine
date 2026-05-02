using DailyRoutine.Application.DTOs.Habit;

namespace DailyRoutine.Application.Interfaces;

public interface IHabitService
{
    Task<IEnumerable<HabitDto>> GetAllByUserAsync(Guid userId);
    Task<HabitDto?> GetByIdAsync(Guid id, Guid userId);
    Task<HabitDto> CreateAsync(CreateHabitRequest request, Guid userId);
    Task<HabitDto?> UpdateAsync(Guid id, UpdateHabitRequest request, Guid userId);
    Task<bool> DeleteAsync(Guid id, Guid userId);
    Task<HabitLogDto?> LogCompletionAsync(Guid habitId, CreateHabitLogRequest request, Guid userId);
    Task<IEnumerable<HabitLogDto>> GetLogsAsync(Guid habitId, Guid userId);
}
