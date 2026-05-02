using DailyRoutine.Application.DTOs.Habit;
using DailyRoutine.Application.Interfaces;
using DailyRoutine.Domain.Entities;
using DailyRoutine.Domain.Interfaces;

namespace DailyRoutine.Application.Services;

public class HabitService : IHabitService
{
    private readonly IHabitRepository _habitRepository;

    public HabitService(IHabitRepository habitRepository)
    {
        _habitRepository = habitRepository;
    }

    public async Task<IEnumerable<HabitDto>> GetAllByUserAsync(Guid userId)
    {
        var habits = await _habitRepository.GetByUserIdAsync(userId);
        return habits.Select(MapToDto);
    }

    public async Task<HabitDto?> GetByIdAsync(Guid id, Guid userId)
    {
        var habit = await _habitRepository.GetByIdWithLogsAsync(id);
        if (habit is null || habit.UserId != userId) return null;
        return MapToDto(habit);
    }

    public async Task<HabitDto> CreateAsync(CreateHabitRequest request, Guid userId)
    {
        var habit = new Habit
        {
            Name = request.Name,
            Description = request.Description,
            Frequency = request.Frequency,
            UserId = userId
        };

        await _habitRepository.AddAsync(habit);
        await _habitRepository.SaveChangesAsync();
        return MapToDto(habit);
    }

    public async Task<HabitDto?> UpdateAsync(Guid id, UpdateHabitRequest request, Guid userId)
    {
        var habit = await _habitRepository.GetByIdWithLogsAsync(id);
        if (habit is null || habit.UserId != userId) return null;

        if (request.Name is not null) habit.Name = request.Name;
        if (request.Description is not null) habit.Description = request.Description;
        if (request.Frequency.HasValue) habit.Frequency = request.Frequency.Value;
        if (request.IsActive.HasValue) habit.IsActive = request.IsActive.Value;

        habit.UpdatedAt = DateTime.UtcNow;
        _habitRepository.Update(habit);
        await _habitRepository.SaveChangesAsync();
        return MapToDto(habit);
    }

    public async Task<bool> DeleteAsync(Guid id, Guid userId)
    {
        var habit = await _habitRepository.GetByIdAsync(id);
        if (habit is null || habit.UserId != userId) return false;

        _habitRepository.Remove(habit);
        await _habitRepository.SaveChangesAsync();
        return true;
    }

    public async Task<HabitLogDto?> LogCompletionAsync(Guid habitId, CreateHabitLogRequest request, Guid userId)
    {
        var habit = await _habitRepository.GetByIdWithLogsAsync(habitId);
        if (habit is null || habit.UserId != userId) return null;

        var log = new HabitLog
        {
            HabitId = habitId,
            CompletedAt = DateTime.UtcNow,
            Notes = request.Notes
        };

        habit.Logs.Add(log);
        await _habitRepository.SaveChangesAsync();

        return new HabitLogDto
        {
            Id = log.Id,
            CompletedAt = log.CompletedAt,
            Notes = log.Notes
        };
    }

    public async Task<IEnumerable<HabitLogDto>> GetLogsAsync(Guid habitId, Guid userId)
    {
        var habit = await _habitRepository.GetByIdWithLogsAsync(habitId);
        if (habit is null || habit.UserId != userId) return Enumerable.Empty<HabitLogDto>();

        return habit.Logs
            .OrderByDescending(l => l.CompletedAt)
            .Select(l => new HabitLogDto
            {
                Id = l.Id,
                CompletedAt = l.CompletedAt,
                Notes = l.Notes
            });
    }

    private static HabitDto MapToDto(Habit habit)
    {
        return new HabitDto
        {
            Id = habit.Id,
            Name = habit.Name,
            Description = habit.Description,
            Frequency = habit.Frequency,
            IsActive = habit.IsActive,
            TotalLogs = habit.Logs.Count,
            LastCompleted = habit.Logs.OrderByDescending(l => l.CompletedAt).FirstOrDefault()?.CompletedAt,
            CreatedAt = habit.CreatedAt
        };
    }
}
