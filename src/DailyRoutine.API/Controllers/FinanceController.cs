using DailyRoutine.API.Extensions;
using DailyRoutine.Application.DTOs.Finance;
using DailyRoutine.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DailyRoutine.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FinanceController : ControllerBase
{
    private readonly IFinanceService _financeService;

    public FinanceController(IFinanceService financeService)
    {
        _financeService = financeService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<FinanceEntryDto>>> GetAll()
    {
        var userId = User.GetUserId();
        var entries = await _financeService.GetAllByUserAsync(userId);
        return Ok(entries);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<FinanceEntryDto>> GetById(Guid id)
    {
        var userId = User.GetUserId();
        var entry = await _financeService.GetByIdAsync(id, userId);
        if (entry is null) return NotFound();
        return Ok(entry);
    }

    [HttpPost]
    public async Task<ActionResult<FinanceEntryDto>> Create([FromBody] CreateFinanceEntryRequest request)
    {
        var userId = User.GetUserId();
        var entry = await _financeService.CreateAsync(request, userId);
        return CreatedAtAction(nameof(GetById), new { id = entry.Id }, entry);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<FinanceEntryDto>> Update(Guid id, [FromBody] UpdateFinanceEntryRequest request)
    {
        var userId = User.GetUserId();
        var entry = await _financeService.UpdateAsync(id, request, userId);
        if (entry is null) return NotFound();
        return Ok(entry);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = User.GetUserId();
        var result = await _financeService.DeleteAsync(id, userId);
        if (!result) return NotFound();
        return NoContent();
    }

    [HttpGet("summary")]
    public async Task<ActionResult<FinanceSummaryDto>> GetMonthlySummary(
        [FromQuery] int year,
        [FromQuery] int month)
    {
        var userId = User.GetUserId();
        var summary = await _financeService.GetMonthlySummaryAsync(userId, year, month);
        return Ok(summary);
    }
}
