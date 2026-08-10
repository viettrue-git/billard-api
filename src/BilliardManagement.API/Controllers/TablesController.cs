using System.Security.Claims;
using BilliardManagement.Application.Common;
using BilliardManagement.Application.DTOs.Tables;
using BilliardManagement.Application.Interfaces;
using BilliardManagement.API.Hubs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace BilliardManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TablesController : ControllerBase
{
    private readonly ITableService _tableService;
    private readonly IHubContext<TableHub> _hub;

    public TablesController(ITableService tableService, IHubContext<TableHub> hub)
    {
        _tableService = tableService;
        _hub = hub;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var tables = await _tableService.GetAllTablesAsync();
        return Ok(ApiResponse<List<Application.DTOs.Tables.TableDto>>.Ok(tables));
    }

    [HttpGet("{id}/session")]
    public async Task<IActionResult> GetCurrentSession(Guid id)
    {
        var session = await _tableService.GetCurrentSessionAsync(id);
        if (session == null) return NotFound(ApiResponse<string>.Fail("Không có session đang hoạt động"));
        return Ok(ApiResponse<Application.DTOs.Sessions.SessionDto>.Ok(session));
    }

    [HttpPost("{id}/open")]
    public async Task<IActionResult> Open(Guid id, [FromBody] OpenTableRequest request)
    {
        try
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var session = await _tableService.OpenTableAsync(id, userId, request.Notes, request.OpenedAt);
            await _hub.Clients.All.SendAsync("TableStatusChanged", id, "Occupied");
            return Ok(ApiResponse<Application.DTOs.Sessions.SessionDto>.Ok(session, "Mở bàn thành công"));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<string>.Fail(ex.Message));
        }
    }

    [HttpPost("{id}/close")]
    public async Task<IActionResult> Close(Guid id, [FromBody] CloseTableRequest request)
    {
        try
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var session = await _tableService.CloseTableAsync(id, userId, request.DiscountAmount, request.PaymentMethod);
            await _hub.Clients.All.SendAsync("TableStatusChanged", id, "Available");
            return Ok(ApiResponse<Application.DTOs.Sessions.SessionDto>.Ok(session, "Đóng bàn và thanh toán thành công"));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<string>.Fail(ex.Message));
        }
    }

    [HttpPut("{id}/price")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdatePrice(Guid id, [FromBody] UpdateTablePriceRequest request)
    {
        try
        {
            var table = await _tableService.UpdateHourlyRateAsync(id, request.HourlyRate);
            return Ok(ApiResponse<Application.DTOs.Tables.TableDto>.Ok(table, "Cập nhật giá bàn thành công"));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<string>.Fail(ex.Message));
        }
    }
}
