using DailyRoutine.API.Extensions;
using DailyRoutine.Application.DTOs.Goal;
using DailyRoutine.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DailyRoutine.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class GoalsController : ControllerBase
{
    private readonly IGoalService _goalService;

    public GoalsController(IGoalService goalService)
    {
        _goalService = goalService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<GoalDto>>> GetAll()
    {
        var userId = User.GetUserId();
        var goals = await _goalService.GetAllByUserAsync(userId);
        return Ok(goals);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GoalDto>> GetById(Guid id)
    {
        var userId = User.GetUserId();
        var goal = await _goalService.GetByIdAsync(id, userId);
        if (goal is null) return NotFound();
        return Ok(goal);
    }

    [HttpPost]
    public async Task<ActionResult<GoalDto>> Create([FromBody] CreateGoalRequest request)
    {
        var userId = User.GetUserId();
        var goal = await _goalService.CreateAsync(request, userId);
        return CreatedAtAction(nameof(GetById), new { id = goal.Id }, goal);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<GoalDto>> Update(Guid id, [FromBody] UpdateGoalRequest request)
    {
        var userId = User.GetUserId();
        var goal = await _goalService.UpdateAsync(id, request, userId);
        if (goal is null) return NotFound();
        return Ok(goal);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = User.GetUserId();
        var result = await _goalService.DeleteAsync(id, userId);
        if (!result) return NotFound();
        return NoContent();
    }
}
