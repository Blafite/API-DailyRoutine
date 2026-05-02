using DailyRoutine.API.Extensions;
using DailyRoutine.Application.DTOs.Habit;
using DailyRoutine.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DailyRoutine.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class HabitsController : ControllerBase
{
    private readonly IHabitService _habitService;

    public HabitsController(IHabitService habitService)
    {
        _habitService = habitService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<HabitDto>>> GetAll()
    {
        var userId = User.GetUserId();
        var habits = await _habitService.GetAllByUserAsync(userId);
        return Ok(habits);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<HabitDto>> GetById(Guid id)
    {
        var userId = User.GetUserId();
        var habit = await _habitService.GetByIdAsync(id, userId);
        if (habit is null) return NotFound();
        return Ok(habit);
    }

    [HttpPost]
    public async Task<ActionResult<HabitDto>> Create([FromBody] CreateHabitRequest request)
    {
        var userId = User.GetUserId();
        var habit = await _habitService.CreateAsync(request, userId);
        return CreatedAtAction(nameof(GetById), new { id = habit.Id }, habit);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<HabitDto>> Update(Guid id, [FromBody] UpdateHabitRequest request)
    {
        var userId = User.GetUserId();
        var habit = await _habitService.UpdateAsync(id, request, userId);
        if (habit is null) return NotFound();
        return Ok(habit);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = User.GetUserId();
        var result = await _habitService.DeleteAsync(id, userId);
        if (!result) return NotFound();
        return NoContent();
    }

    [HttpPost("{id:guid}/log")]
    public async Task<ActionResult<HabitLogDto>> LogCompletion(Guid id, [FromBody] CreateHabitLogRequest request)
    {
        var userId = User.GetUserId();
        var log = await _habitService.LogCompletionAsync(id, request, userId);
        if (log is null) return NotFound();
        return Ok(log);
    }

    [HttpGet("{id:guid}/logs")]
    public async Task<ActionResult<IEnumerable<HabitLogDto>>> GetLogs(Guid id)
    {
        var userId = User.GetUserId();
        var logs = await _habitService.GetLogsAsync(id, userId);
        return Ok(logs);
    }
}
