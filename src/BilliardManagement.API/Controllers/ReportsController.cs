using BilliardManagement.API.Filters;
using BilliardManagement.Application.Common;
using BilliardManagement.Application.DTOs.Reports;
using BilliardManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BilliardManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
[RequireManagerPin]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;
    public ReportsController(IReportService reportService) => _reportService = reportService;

    [HttpGet("daily")]
    public async Task<IActionResult> Daily([FromQuery] string? date = null)
    {
        var d = date != null ? DateOnly.Parse(date) : DateOnly.FromDateTime(DateTime.Today);
        var result = await _reportService.GetDailyReportAsync(d);
        return Ok(ApiResponse<DailyReportDto>.Ok(result));
    }

    [HttpGet("monthly")]
    public async Task<IActionResult> Monthly([FromQuery] int? year = null, [FromQuery] int? month = null)
    {
        var y = year ?? DateTime.Today.Year;
        var m = month ?? DateTime.Today.Month;
        var result = await _reportService.GetMonthlyReportAsync(y, m);
        return Ok(ApiResponse<List<DailyReportDto>>.Ok(result));
    }
}
